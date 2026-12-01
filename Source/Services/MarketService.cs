using System.Linq;
using KSE.Data;

namespace KSE.Services
{
    public static class MarketService
    {
        private const double KerbinDaySeconds = 21600d;
        private const int BillingPeriodDays = 30;

        public static void EnsureInitialOffers(KSESaveData data)
        {
            if (data == null || data.MarketContracts.Count > 0) return;

            CompanyRecord communications = data.Companies.FirstOrDefault(c => c.Sector == "Telecommunications");
            CompanyRecord research = data.Companies.FirstOrDefault(c => c.Sector == "Research");
            CompanyRecord freight = data.Companies.FirstOrDefault(c => c.Sector == "Orbital transport");
            CompanyRecord mapping = data.Companies.FirstOrDefault(c => c.Sector == "Earth observation");

            if (communications != null)
                data.MarketContracts.Add(new MarketContractRecord(
                    communications.Id,
                    "Initial communications payload",
                    "Place a communications payload into orbit. The required orbit and hardware checks will be added in a later milestone.",
                    "Telecommunications", 85000d, 15000d));

            if (research != null)
                data.MarketContracts.Add(new MarketContractRecord(
                    research.Id,
                    "Low-orbit research platform",
                    "Deliver a small research platform to a stable orbit around Kerbin.",
                    "Research", 62000d, 10000d));

            if (freight != null)
                data.MarketContracts.Add(new MarketContractRecord(
                    freight.Id,
                    "Orbital cargo demonstration",
                    "Demonstrate the delivery of cargo to orbit. Payload verification is not implemented yet.",
                    "Orbital transport", 74000d, 12000d));

            if (mapping != null)
                data.MarketContracts.Add(new MarketContractRecord(
                    mapping.Id,
                    "Surface imaging demonstrator",
                    "Deploy a spacecraft intended for surface observation from orbit.",
                    "Earth observation", 68000d, 9000d));

            CompanyRecord navigation = data.Companies.FirstOrDefault(c => c.Sector == "Navigation");
            CompanyRecord lunar = data.Companies.FirstOrDefault(c => c.Sector == "Lunar infrastructure");

            if (navigation != null)
                data.MarketContracts.Add(new MarketContractRecord(
                    navigation.Id,
                    "Navigation relay demonstrator",
                    "Deploy a relay-capable spacecraft and establish an operational orbital service.",
                    "Navigation", 92000d, 18000d));

            if (lunar != null)
                data.MarketContracts.Add(new MarketContractRecord(
                    lunar.Id,
                    "Munar infrastructure survey",
                    "Deliver a spacecraft to the Mun and establish an orbit for infrastructure planning.",
                    "Lunar infrastructure", 145000d, 30000d));
        }

        public static void EnsureDefaultServices(KSESaveData data)
        {
            if (data == null || data.Services.Count > 0) return;

            data.Services.Add(new CommercialServiceRecord(
                "Communications relay", "Telecommunications",
                "Sell recurring communications capacity through operational relay spacecraft.", 12000d));

            data.Services.Add(new CommercialServiceRecord(
                "Earth observation", "Earth observation",
                "Sell recurring imaging and mapping access from observation spacecraft.", 16000d));

            data.Services.Add(new CommercialServiceRecord(
                "Weather data", "Meteorology",
                "Sell atmospheric and weather observations from dedicated platforms.", 10000d));

            data.Services.Add(new CommercialServiceRecord(
                "Navigation support", "Navigation",
                "Sell navigation and timing support through an orbital relay network.", 18000d));

            data.Services.Add(new CommercialServiceRecord(
                "Scientific data", "Research",
                "Offer recurring access to measurements produced by commercial research platforms.", 14000d));

            data.Services.Add(new CommercialServiceRecord(
                "Orbital logistics", "Transport",
                "Market orbital delivery and logistics capacity to institutional customers.", 22000d));
        }

        public static bool SetMarketing(KSESaveData data, string serviceId, bool marketed, double pricePerMonth)
        {
            CommercialServiceRecord service = data == null ? null : data.FindService(serviceId);
            if (service == null || pricePerMonth < 0d) return false;

            service.Marketed = marketed;
            service.PricePerMonth = pricePerMonth;
            return true;
        }

        public static void TickServices(KSESaveData data, double universalTime)
        {
            if (data == null) return;

            int currentDay = System.Math.Max(0, (int)(universalTime / KerbinDaySeconds));
            if (data.LastServiceBillingDay < 0)
            {
                data.LastServiceBillingDay = currentDay;
                return;
            }

            int elapsedPeriods = (currentDay - data.LastServiceBillingDay) / BillingPeriodDays;
            if (elapsedPeriods <= 0) return;

            int periodsToProcess = System.Math.Min(elapsedPeriods, 12);
            for (int i = 0; i < periodsToProcess; i++)
            {
                foreach (CommercialServiceRecord service in data.Services.Where(s => s.Marketed && s.PricePerMonth > 0d))
                {
                    int activeCapacity = CountActiveServiceSpacecraft(data, service.Category);
                    if (activeCapacity <= 0) continue;

                    double revenue = service.PricePerMonth * activeCapacity;
                    data.Transactions.Add(new FinancialTransactionRecord(
                        "Monthly service revenue: " + service.Name,
                        service.Id,
                        TransactionType.ServiceRevenue,
                        revenue,
                        universalTime));
                }

                data.LastServiceBillingDay += BillingPeriodDays;
            }

            if (elapsedPeriods > periodsToProcess)
                data.LastServiceBillingDay = currentDay - currentDay % BillingPeriodDays;
        }

        public static bool Accept(KSESaveData data, string contractId, double universalTime)
        {
            if (data == null) return false;
            MarketContractRecord contract = data.MarketContracts.FirstOrDefault(c =>
                c.Id == contractId && c.Status == MarketContractStatus.Offered);
            if (contract == null) return false;

            contract.Status = MarketContractStatus.Accepted;
            if (contract.Advance > 0d)
            {
                data.Transactions.Add(new FinancialTransactionRecord(
                    "Advance: " + contract.Title, contract.Id,
                    TransactionType.ContractAdvance, contract.Advance, universalTime));
            }
            return true;
        }

        public static double GetLedgerBalance(KSESaveData data)
        {
            if (data == null) return 0d;
            return data.Transactions.Sum(t => t.Amount);
        }

        private static int CountActiveServiceSpacecraft(KSESaveData data, string category)
        {
            return data.Satellites.Count(s =>
                s.Operational &&
                RoleMatchesCategory(s.Role, category));
        }

        private static bool RoleMatchesCategory(SatelliteRole role, string category)
        {
            switch (category)
            {
                case "Telecommunications": return role == SatelliteRole.Communications || role == SatelliteRole.Relay;
                case "Earth observation": return role == SatelliteRole.EarthObservation;
                case "Meteorology": return role == SatelliteRole.Weather;
                case "Navigation": return role == SatelliteRole.Navigation || role == SatelliteRole.Relay;
                case "Research": return role == SatelliteRole.Science;
                case "Transport": return false;
                default: return false;
            }
        }
    }
}
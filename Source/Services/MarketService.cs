using System.Linq;
using KSE.Data;

namespace KSE.Services
{
    public static class MarketService
    {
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
    }
}

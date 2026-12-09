using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using KSE.Services;

namespace KSE.Data
{
    public sealed class KSESaveData
    {
        public const int CurrentSchema = 7;

        public readonly List<CompanyRecord> Companies = new List<CompanyRecord>();
        public readonly List<SatelliteRecord> Satellites = new List<SatelliteRecord>();
        public readonly List<MarketContractRecord> MarketContracts = new List<MarketContractRecord>();
        public readonly List<FinancialTransactionRecord> Transactions = new List<FinancialTransactionRecord>();
        public readonly List<CommercialServiceRecord> Services = new List<CommercialServiceRecord>();
        public readonly List<CraftAssignmentRecord> CraftAssignments = new List<CraftAssignmentRecord>();

        public string AllianceName = string.Empty;
        public string AllianceOwner = string.Empty;
        public readonly List<string> AllianceMembers = new List<string>();
        public double AllianceFunds;
        public double AllianceScience;
        public string PendingAllianceName = string.Empty;
        public string PendingAllianceOwner = string.Empty;
        public string PendingAllianceFrom = string.Empty;
        public string LocalAllianceMember = string.Empty;

        public double PlayerReputation = 50d;
        public int LastCompetitionDay = -1;
        public int LastServiceBillingDay = -1;
        public bool StartupChoiceCompleted;
        public bool StarterPackageAccepted;
        public bool StarterTechnologyUnlocked;

        public void EnsureInitialized()
        {
            EnsureDefaultCompanies();
            MarketService.EnsureInitialOffers(this);
            MarketService.EnsureDefaultServices(this);
        }

        public void EnsureDefaultCompanies()
        {
            if (Companies.Count != 0) return;

            Companies.Add(new CompanyRecord("Kerbin Communications", "Telecommunications", 2500000d));
            Companies.Add(new CompanyRecord("Kerbin Research Bureau", "Research", 1800000d));
            Companies.Add(new CompanyRecord("Orbital Freight Group", "Orbital transport", 3200000d));
            Companies.Add(new CompanyRecord("Kerbin Mapping Office", "Earth observation", 1200000d));
            Companies.Add(new CompanyRecord("Kerbin Navigation Authority", "Navigation", 2100000d));
            Companies.Add(new CompanyRecord("Munar Development Consortium", "Lunar infrastructure", 1600000d));
        }

        public SatelliteRecord FindSatellite(string vesselId)
        {
            return Satellites.FirstOrDefault(s => s.VesselId == vesselId);
        }

        public CommercialServiceRecord FindService(string id)
        {
            return Services.FirstOrDefault(s => s.Id == id);
        }

        public void Load(ConfigNode node)
        {
            Companies.Clear();
            Satellites.Clear();
            MarketContracts.Clear();
            Transactions.Clear();
            Services.Clear();
            CraftAssignments.Clear();
            AllianceMembers.Clear();
            AllianceFunds = 0d;
            AllianceScience = 0d;
            AllianceName = string.Empty;
            AllianceOwner = string.Empty;
            PendingAllianceName = string.Empty;
            PendingAllianceOwner = string.Empty;
            PendingAllianceFrom = string.Empty;

            if (node != null)
            {
                PlayerReputation = ReadDouble(node, "playerReputation", PlayerReputation);
                LastCompetitionDay = ReadInt(node, "lastCompetitionDay", LastCompetitionDay);
                LastServiceBillingDay = ReadInt(node, "lastServiceBillingDay", LastServiceBillingDay);
                StartupChoiceCompleted = ReadBool(node, "startupChoiceCompleted", false);
                StarterPackageAccepted = ReadBool(node, "starterPackageAccepted", false);
                StarterTechnologyUnlocked = ReadBool(node, "starterTechnologyUnlocked", false);
                AllianceName = Read(node, "allianceName", string.Empty);
                AllianceOwner = Read(node, "allianceOwner", string.Empty);
                AllianceFunds = ReadDouble(node, "allianceFunds", 0d);
                AllianceScience = ReadDouble(node, "allianceScience", 0d);
                foreach (ConfigNode member in node.GetNodes("ALLIANCE_MEMBER"))
                {
                    string player = Read(member, "player", string.Empty);
                    if (!string.IsNullOrEmpty(player) && !AllianceMembers.Contains(player) && AllianceMembers.Count < 5)
                        AllianceMembers.Add(player);
                }

                foreach (ConfigNode item in node.GetNodes("COMPANY"))
                {
                    CompanyRecord company = new CompanyRecord();
                    company.Id = Read(item, "id", company.Id);
                    company.Name = Read(item, "name", company.Name);
                    company.Sector = Read(item, "sector", company.Sector);
                    company.Budget = ReadDouble(item, "budget", company.Budget);
                    company.Reputation = ReadDouble(item, "reputation", company.Reputation);
                    Companies.Add(company);
                }

                foreach (ConfigNode item in node.GetNodes("SATELLITE"))
                {
                    SatelliteRecord satellite = new SatelliteRecord();
                    satellite.Id = Read(item, "id", satellite.Id);
                    satellite.VesselId = Read(item, "vesselId", satellite.VesselId);
                    satellite.VesselName = Read(item, "vesselName", satellite.VesselName);
                    satellite.CompanyId = Read(item, "companyId", satellite.CompanyId);
                    satellite.RegisteredAt = Read(item, "registeredAt", satellite.RegisteredAt);
                    satellite.Operational = ReadBool(item, "operational", true);
                    satellite.Capacity = ReadDouble(item, "capacity", 0d);
                    satellite.MonthlyOperatingCost = ReadDouble(item, "monthlyCost", 0d);
                    satellite.Role = ReadEnum(item, "role", SatelliteRole.Unknown);
                    satellite.LastKnownBody = Read(item, "lastBody", satellite.LastKnownBody);
                    satellite.LastKnownSituation = Read(item, "lastSituation", satellite.LastKnownSituation);
                    satellite.LastKnownAltitude = ReadDouble(item, "lastAltitude", 0d);
                    satellite.LastKnownApoapsis = ReadDouble(item, "lastApoapsis", 0d);
                    satellite.LastKnownPeriapsis = ReadDouble(item, "lastPeriapsis", 0d);
                    satellite.LastUpdateUniversalTime = ReadDouble(item, "lastUpdateUT", 0d);
                    Satellites.Add(satellite);
                }

                foreach (ConfigNode item in node.GetNodes("MARKET_CONTRACT"))
                {
                    MarketContractRecord contract = new MarketContractRecord();
                    contract.Id = Read(item, "id", contract.Id);
                    contract.CompanyId = Read(item, "companyId", contract.CompanyId);
                    contract.Title = Read(item, "title", contract.Title);
                    contract.Description = Read(item, "description", contract.Description);
                    contract.Category = Read(item, "category", contract.Category);
                    contract.Reward = ReadDouble(item, "reward", contract.Reward);
                    contract.Advance = ReadDouble(item, "advance", contract.Advance);
                    contract.DeadlineUniversalTime = ReadDouble(item, "deadline", contract.DeadlineUniversalTime);
                    contract.Status = ReadEnum(item, "status", MarketContractStatus.Offered);
                    MarketContracts.Add(contract);
                }

                foreach (ConfigNode item in node.GetNodes("TRANSACTION"))
                {
                    FinancialTransactionRecord transaction = new FinancialTransactionRecord();
                    transaction.Id = Read(item, "id", transaction.Id);
                    transaction.Description = Read(item, "description", transaction.Description);
                    transaction.RelatedObjectId = Read(item, "relatedObjectId", transaction.RelatedObjectId);
                    transaction.Type = ReadEnum(item, "type", TransactionType.Other);
                    transaction.Amount = ReadDouble(item, "amount", 0d);
                    transaction.UniversalTime = ReadDouble(item, "universalTime", 0d);
                    Transactions.Add(transaction);
                }

                foreach (ConfigNode item in node.GetNodes("SERVICE"))
                {
                    CommercialServiceRecord service = new CommercialServiceRecord();
                    service.Id = Read(item, "id", service.Id);
                    service.Name = Read(item, "name", service.Name);
                    service.Category = Read(item, "category", service.Category);
                    service.Description = Read(item, "description", service.Description);
                    service.PricePerMonth = ReadDouble(item, "pricePerMonth", service.PricePerMonth);
                    service.Marketed = ReadBool(item, "marketed", false);
                    Services.Add(service);
                }

                foreach (ConfigNode item in node.GetNodes("CRAFT_ASSIGNMENT"))
                {
                    CraftAssignmentRecord assignment = new CraftAssignmentRecord();
                    assignment.ContractGuid = Read(item, "contractGuid", assignment.ContractGuid);
                    assignment.ContractTitle = Read(item, "contractTitle", assignment.ContractTitle);
                    assignment.CraftName = Read(item, "craftName", assignment.CraftName);
                    assignment.CraftFile = Read(item, "craftFile", assignment.CraftFile);
                    assignment.AssignedAtUniversalTime = ReadDouble(item, "assignedAt", 0d);
                    if (!string.IsNullOrEmpty(assignment.ContractGuid))
                        CraftAssignments.Add(assignment);
                }
            }

            EnsureInitialized();
        }

        public void Save(ConfigNode node)
        {
            node.AddValue("schema", CurrentSchema);
            node.AddValue("playerReputation", PlayerReputation.ToString("R", CultureInfo.InvariantCulture));
            node.AddValue("lastCompetitionDay", LastCompetitionDay);
            node.AddValue("lastServiceBillingDay", LastServiceBillingDay);
            node.AddValue("startupChoiceCompleted", StartupChoiceCompleted);
            node.AddValue("starterPackageAccepted", StarterPackageAccepted);
            node.AddValue("starterTechnologyUnlocked", StarterTechnologyUnlocked);
            node.AddValue("allianceName", AllianceName);
            node.AddValue("allianceOwner", AllianceOwner);
            node.AddValue("allianceFunds", AllianceFunds.ToString("R", CultureInfo.InvariantCulture));
            node.AddValue("allianceScience", AllianceScience.ToString("R", CultureInfo.InvariantCulture));
            foreach (string player in AllianceMembers)
            {
                ConfigNode member = node.AddNode("ALLIANCE_MEMBER");
                member.AddValue("player", player);
            }

            foreach (CompanyRecord company in Companies)
            {
                ConfigNode item = node.AddNode("COMPANY");
                item.AddValue("id", company.Id);
                item.AddValue("name", company.Name);
                item.AddValue("sector", company.Sector);
                item.AddValue("budget", company.Budget.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("reputation", company.Reputation.ToString("R", CultureInfo.InvariantCulture));
            }

            foreach (SatelliteRecord satellite in Satellites)
            {
                ConfigNode item = node.AddNode("SATELLITE");
                item.AddValue("id", satellite.Id);
                item.AddValue("vesselId", satellite.VesselId);
                item.AddValue("vesselName", satellite.VesselName);
                item.AddValue("companyId", satellite.CompanyId);
                item.AddValue("role", satellite.Role.ToString());
                item.AddValue("registeredAt", satellite.RegisteredAt);
                item.AddValue("operational", satellite.Operational);
                item.AddValue("capacity", satellite.Capacity.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("monthlyCost", satellite.MonthlyOperatingCost.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("lastBody", satellite.LastKnownBody);
                item.AddValue("lastSituation", satellite.LastKnownSituation);
                item.AddValue("lastAltitude", satellite.LastKnownAltitude.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("lastApoapsis", satellite.LastKnownApoapsis.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("lastPeriapsis", satellite.LastKnownPeriapsis.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("lastUpdateUT", satellite.LastUpdateUniversalTime.ToString("R", CultureInfo.InvariantCulture));
            }

            foreach (MarketContractRecord contract in MarketContracts)
            {
                ConfigNode item = node.AddNode("MARKET_CONTRACT");
                item.AddValue("id", contract.Id);
                item.AddValue("companyId", contract.CompanyId);
                item.AddValue("title", contract.Title);
                item.AddValue("description", contract.Description);
                item.AddValue("category", contract.Category);
                item.AddValue("reward", contract.Reward.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("advance", contract.Advance.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("deadline", contract.DeadlineUniversalTime.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("status", contract.Status.ToString());
            }

            foreach (FinancialTransactionRecord transaction in Transactions)
            {
                ConfigNode item = node.AddNode("TRANSACTION");
                item.AddValue("id", transaction.Id);
                item.AddValue("description", transaction.Description);
                item.AddValue("relatedObjectId", transaction.RelatedObjectId);
                item.AddValue("type", transaction.Type.ToString());
                item.AddValue("amount", transaction.Amount.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("universalTime", transaction.UniversalTime.ToString("R", CultureInfo.InvariantCulture));
            }

            foreach (CommercialServiceRecord service in Services)
            {
                ConfigNode item = node.AddNode("SERVICE");
                item.AddValue("id", service.Id);
                item.AddValue("name", service.Name);
                item.AddValue("category", service.Category);
                item.AddValue("description", service.Description);
                item.AddValue("pricePerMonth", service.PricePerMonth.ToString("R", CultureInfo.InvariantCulture));
                item.AddValue("marketed", service.Marketed);
            }

            foreach (CraftAssignmentRecord assignment in CraftAssignments)
            {
                ConfigNode item = node.AddNode("CRAFT_ASSIGNMENT");
                item.AddValue("contractGuid", assignment.ContractGuid);
                item.AddValue("contractTitle", assignment.ContractTitle);
                item.AddValue("craftName", assignment.CraftName);
                item.AddValue("craftFile", assignment.CraftFile);
                item.AddValue("assignedAt", assignment.AssignedAtUniversalTime.ToString("R", CultureInfo.InvariantCulture));
            }
        }

        private static string Read(ConfigNode node, string key, string fallback)
        {
            return node.HasValue(key) ? node.GetValue(key) : fallback;
        }

        private static double ReadDouble(ConfigNode node, string key, double fallback)
        {
            double value;
            return node.HasValue(key) && double.TryParse(node.GetValue(key), NumberStyles.Any,
                CultureInfo.InvariantCulture, out value) ? value : fallback;
        }

        private static int ReadInt(ConfigNode node, string key, int fallback)
        {
            int value;
            return node.HasValue(key) && int.TryParse(node.GetValue(key), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out value) ? value : fallback;
        }

        private static bool ReadBool(ConfigNode node, string key, bool fallback)
        {
            bool value;
            return node.HasValue(key) && bool.TryParse(node.GetValue(key), out value) ? value : fallback;
        }

        private static T ReadEnum<T>(ConfigNode node, string key, T fallback) where T : struct
        {
            T value;
            return node.HasValue(key) && System.Enum.TryParse<T>(node.GetValue(key), true, out value)
                ? value : fallback;
        }
    }
}
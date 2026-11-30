using System;
using System.Collections.Generic;
using System.Linq;
using KSP;

namespace KSE.Data
{
    public sealed class KSESaveData
    {
        public const int CurrentSchema = 1;

        public readonly List<CompanyRecord> Companies = new List<CompanyRecord>();
        public readonly List<SatelliteRecord> Satellites = new List<SatelliteRecord>();

        public void EnsureDefaultCompanies()
        {
            if (Companies.Count != 0) return;

            Companies.Add(new CompanyRecord("Kerbin Communications", "Telecommunications", 2500000d));
            Companies.Add(new CompanyRecord("Kerbin Research Bureau", "Research", 1800000d));
            Companies.Add(new CompanyRecord("Orbital Freight Group", "Orbital transport", 3200000d));
            Companies.Add(new CompanyRecord("Kerbin Mapping Office", "Earth observation", 1200000d));
        }

        public SatelliteRecord FindSatellite(string vesselId)
        {
            return Satellites.FirstOrDefault(s => s.VesselId == vesselId);
        }

        public void Load(ConfigNode node)
        {
            Companies.Clear();
            Satellites.Clear();

            if (node == null) return;

            ConfigNode[] companyNodes = node.GetNodes("COMPANY");
            foreach (ConfigNode item in companyNodes)
            {
                CompanyRecord company = new CompanyRecord();
                company.Id = Read(item, "id", company.Id);
                company.Name = Read(item, "name", company.Name);
                company.Sector = Read(item, "sector", company.Sector);
                company.Budget = ReadDouble(item, "budget", company.Budget);
                company.Reputation = ReadDouble(item, "reputation", company.Reputation);
                Companies.Add(company);
            }

            ConfigNode[] satelliteNodes = node.GetNodes("SATELLITE");
            foreach (ConfigNode item in satelliteNodes)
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

                string role = Read(item, "role", SatelliteRole.Unknown.ToString());
                SatelliteRole parsed;
                satellite.Role = Enum.TryParse(role, true, out parsed) ? parsed : SatelliteRole.Unknown;
                Satellites.Add(satellite);
            }

            EnsureDefaultCompanies();
        }

        public void Save(ConfigNode node)
        {
            node.AddValue("schema", CurrentSchema);

            foreach (CompanyRecord company in Companies)
            {
                ConfigNode item = node.AddNode("COMPANY");
                item.AddValue("id", company.Id);
                item.AddValue("name", company.Name);
                item.AddValue("sector", company.Sector);
                item.AddValue("budget", company.Budget);
                item.AddValue("reputation", company.Reputation);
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
                item.AddValue("capacity", satellite.Capacity);
                item.AddValue("monthlyCost", satellite.MonthlyOperatingCost);
            }
        }

        private static string Read(ConfigNode node, string key, string fallback)
        {
            return node.HasValue(key) ? node.GetValue(key) : fallback;
        }

        private static double ReadDouble(ConfigNode node, string key, double fallback)
        {
            double value;
            return node.HasValue(key) && double.TryParse(node.GetValue(key), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out value) ? value : fallback;
        }

        private static bool ReadBool(ConfigNode node, string key, bool fallback)
        {
            bool value;
            return node.HasValue(key) && bool.TryParse(node.GetValue(key), out value) ? value : fallback;
        }
    }
}

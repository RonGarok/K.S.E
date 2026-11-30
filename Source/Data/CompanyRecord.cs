using System;

namespace KSE.Data
{
    [Serializable]
    public sealed class CompanyRecord
    {
        public string Id;
        public string Name;
        public string Sector;
        public double Budget;
        public double Reputation;

        public CompanyRecord()
        {
            Id = Guid.NewGuid().ToString("N");
            Name = "New company";
            Sector = "General";
            Budget = 1000000d;
            Reputation = 0d;
        }

        public CompanyRecord(string name, string sector, double budget)
            : this()
        {
            Name = name;
            Sector = sector;
            Budget = budget;
        }
    }
}

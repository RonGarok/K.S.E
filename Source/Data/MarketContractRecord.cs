using System;

namespace KSE.Data
{
    public enum MarketContractStatus
    {
        Offered,
        Accepted,
        Completed,
        Failed,
        Expired
    }

    [Serializable]
    public sealed class MarketContractRecord
    {
        public string Id;
        public string CompanyId;
        public string Title;
        public string Description;
        public string Category;
        public double Reward;
        public double Advance;
        public double DeadlineUniversalTime;
        public MarketContractStatus Status;

        public MarketContractRecord()
        {
            Id = Guid.NewGuid().ToString("N");
            CompanyId = string.Empty;
            Title = "Untitled contract";
            Description = string.Empty;
            Category = "General";
            Reward = 0d;
            Advance = 0d;
            DeadlineUniversalTime = 0d;
            Status = MarketContractStatus.Offered;
        }

        public MarketContractRecord(string companyId, string title, string description,
            string category, double reward, double advance)
            : this()
        {
            CompanyId = companyId;
            Title = title;
            Description = description;
            Category = category;
            Reward = reward;
            Advance = advance;
        }
    }
}

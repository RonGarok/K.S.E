using System;

namespace KSE.Data
{
    [Serializable]
    public sealed class CommercialServiceRecord
    {
        public string Id;
        public string Name;
        public string Category;
        public string Description;
        public double PricePerMonth;
        public bool Marketed;

        public CommercialServiceRecord()
        {
            Id = Guid.NewGuid().ToString("N");
            Name = "Unnamed service";
            Category = "General";
            Description = string.Empty;
            PricePerMonth = 0d;
            Marketed = false;
        }

        public CommercialServiceRecord(string name, string category, string description, double pricePerMonth)
            : this()
        {
            Name = name;
            Category = category;
            Description = description;
            PricePerMonth = pricePerMonth;
            Marketed = false;
        }
    }
}
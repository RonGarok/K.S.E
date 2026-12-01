using System;

namespace KSE.Data
{
    public enum TransactionType
    {
        ContractAdvance,
        ContractPayment,
        OperatingCost,
        Maintenance,
        Penalty,
        ServiceRevenue,
        RecoveryRefund,
        Other
    }

    [Serializable]
    public sealed class FinancialTransactionRecord
    {
        public string Id;
        public string Description;
        public string RelatedObjectId;
        public TransactionType Type;
        public double Amount;
        public double UniversalTime;

        public FinancialTransactionRecord()
        {
            Id = Guid.NewGuid().ToString("N");
            Description = string.Empty;
            RelatedObjectId = string.Empty;
            Type = TransactionType.Other;
            Amount = 0d;
            UniversalTime = 0d;
        }

        public FinancialTransactionRecord(string description, string relatedObjectId,
            TransactionType type, double amount, double universalTime)
            : this()
        {
            Description = description;
            RelatedObjectId = relatedObjectId;
            Type = type;
            Amount = amount;
            UniversalTime = universalTime;
        }
    }
}

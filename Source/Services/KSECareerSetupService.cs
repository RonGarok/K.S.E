using System;
using KSE.Data;

namespace KSE.Services
{
    public static class KSECareerSetupService
    {
        public const double StarterFunds = 50000d;
        public const double StarterReputation = -50d;

        private static readonly string[] StarterTechIds =
        {
            "basicRocketry",
            "engineering101",
            "stability"
        };

        public static bool ApplyStarterPackage(KSESaveData data)
        {
            if (data == null || data.StartupChoiceCompleted)
                return false;

            data.StartupChoiceCompleted = true;
            data.StarterPackageAccepted = true;
            data.PlayerReputation = StarterReputation;

            if (Funding.Instance != null)
                Funding.Instance.AddFunds(StarterFunds, TransactionReasons.None);

            if (Reputation.Instance != null)
                Reputation.Instance.AddReputation((float)(StarterReputation - Reputation.CurrentAmount), TransactionReasons.None);

            UnlockStarterTechnology();

            data.Transactions.Add(new FinancialTransactionRecord(
                "K.S.E. starter package: initial programme funding",
                "starter-package",
                TransactionType.Other,
                StarterFunds,
                Planetarium.GetUniversalTime()));

            return true;
        }

        public static void DeclineStarterPackage(KSESaveData data)
        {
            if (data == null || data.StartupChoiceCompleted)
                return;

            data.StartupChoiceCompleted = true;
            data.StarterPackageAccepted = false;
        }

        private static void UnlockStarterTechnology()
        {
            if (ResearchAndDevelopment.Instance == null)
                return;

            foreach (string techId in StarterTechIds)
            {
                if (ResearchAndDevelopment.GetTechnologyState(techId) == RDTech.State.Available)
                {
                    ProtoTechNode node = ResearchAndDevelopment.Instance.GetTechState(techId);
                    if (node != null)
                        ResearchAndDevelopment.Instance.UnlockProtoTechNode(node);
                }
            }

            ResearchAndDevelopment.RefreshTechTreeUI();
        }
    }
}
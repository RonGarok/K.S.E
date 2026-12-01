using KSE.Data;

namespace KSE.Services
{
    public static class KSECareerSetupService
    {
        public const double StarterFunds = 50000d;
        public const double StarterReputation = -50d;

        // Exact stock KSP tech nodes included in the starter offer.
        private static readonly string[] StarterTechIds =
        {
            "advRocketry",
            "generalConstruction",
            "flightControl",
            "basicScience"
        };

        public static bool ApplyStarterPackage(KSESaveData data)
        {
            if (data == null || data.StartupChoiceCompleted)
                return false;

            data.StartupChoiceCompleted = true;
            data.StarterPackageAccepted = true;
            data.PlayerReputation = StarterReputation;

            if (Funding.Instance != null)
            {
                double currentFunds = Funding.Instance.Funds;
                Funding.Instance.AddFunds((float)(StarterFunds - currentFunds), TransactionReasons.None);
            }

            if (Reputation.Instance != null)
                Reputation.Instance.SetReputation((float)StarterReputation, TransactionReasons.None);

            TryUnlockStarterTechnology(data);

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

        // Retried by KSEScenario.Update until KSP has initialized its live tech tree.
        // RDTech.UnlockTech bypasses the science-cost check used by ResearchTech().
        public static bool TryUnlockStarterTechnology(KSESaveData data)
        {
            if (data == null || !data.StarterPackageAccepted)
                return false;

            if (data.StarterTechnologyUnlocked)
                return true;

            if (ResearchAndDevelopment.Instance == null || AssetBase.RnDTechTree == null)
                return false;

            var techs = AssetBase.RnDTechTree.GetTreeTechs();
            if (techs == null || techs.Count == 0)
                return false;

            bool allUnlocked = true;

            foreach (string techId in StarterTechIds)
            {
                RDTech target = null;

                foreach (RDTech tech in techs)
                {
                    if (tech != null && tech.techID == techId)
                    {
                        target = tech;
                        break;
                    }
                }

                if (target == null)
                {
                    allUnlocked = false;
                    continue;
                }

                // Force the node to the unlocked state, then ask KSP to update
                // its saved R&D state and the parts associated with that node.
                target.state = RDTech.State.Available;
                target.UnlockTech(true);

                if (target.state != RDTech.State.Available ||
                    ResearchAndDevelopment.GetTechnologyState(techId) != RDTech.State.Available)
                    allUnlocked = false;
            }

            ResearchAndDevelopment.RefreshTechTreeUI();

            if (allUnlocked)
                data.StarterTechnologyUnlocked = true;

            return data.StarterTechnologyUnlocked;
        }
    }
}
using System.Collections.Generic;
using KSE.Data;

namespace KSE.Services
{
    public static class KSECareerSetupService
    {
        public const double StarterFunds = 50000d;
        public const double StarterReputation = -50d;

        // These are the four final nodes requested for the starter package.
        // Their parent nodes are resolved from the active KSP tech tree at runtime.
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

        // Retried by KSEScenario.Update until R&D and the tech tree are ready.
        public static bool TryUnlockStarterTechnology(KSESaveData data)
        {
            if (data == null || !data.StarterPackageAccepted)
                return false;

            if (data.StarterTechnologyUnlocked)
                return true;

            if (ResearchAndDevelopment.Instance == null || GameDatabase.Instance == null)
                return false;

            ConfigNode[] techNodes = GameDatabase.Instance.GetConfigNodes("RDNode");
            if (techNodes == null || techNodes.Length == 0)
                return false;

            bool allTargetsProcessed = true;
            foreach (string techId in StarterTechIds)
            {
                if (!UnlockTechAndParents(techId, techNodes, new HashSet<string>()))
                    allTargetsProcessed = false;
            }

            ResearchAndDevelopment.RefreshTechTreeUI();

            if (allTargetsProcessed)
                data.StarterTechnologyUnlocked = true;

            return data.StarterTechnologyUnlocked;
        }

        private static bool UnlockTechAndParents(string techId, ConfigNode[] techNodes, HashSet<string> visiting)
        {
            if (string.IsNullOrEmpty(techId) || !visiting.Add(techId))
                return false;

            try
            {
                ConfigNode definition = null;
                foreach (ConfigNode candidate in techNodes)
                {
                    if (candidate != null && candidate.GetValue("id") == techId)
                    {
                        definition = candidate;
                        break;
                    }
                }

                if (definition == null)
                    return false;

                ConfigNode[] parents = definition.GetNodes("Parent");
                if (parents != null && parents.Length > 0)
                {
                    bool anyToUnlock = false;
                    bool.TryParse(definition.GetValue("anyToUnlock"), out anyToUnlock);

                    if (anyToUnlock)
                    {
                        bool parentUnlocked = false;
                        foreach (ConfigNode parent in parents)
                        {
                            if (UnlockTechAndParents(parent.GetValue("parentID"), techNodes, visiting))
                            {
                                parentUnlocked = true;
                                break;
                            }
                        }

                        if (!parentUnlocked)
                            return false;
                    }
                    else
                    {
                        foreach (ConfigNode parent in parents)
                        {
                            if (!UnlockTechAndParents(parent.GetValue("parentID"), techNodes, visiting))
                                return false;
                        }
                    }
                }

                if (ResearchAndDevelopment.GetTechnologyState(techId) == RDTech.State.Available)
                {
                    ProtoTechNode protoNode = ResearchAndDevelopment.Instance.GetTechState(techId);
                    if (protoNode != null)
                        ResearchAndDevelopment.Instance.UnlockProtoTechNode(protoNode);
                }

                return ResearchAndDevelopment.GetTechnologyState(techId) == RDTech.State.Available;
            }
            finally
            {
                // This is a recursion stack, not a global visited set:
                // shared prerequisites must be evaluated for each branch.
                visiting.Remove(techId);
            }
        }
    }
}
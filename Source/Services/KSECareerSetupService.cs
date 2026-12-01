using System.Collections.Generic;
using KSE.Data;

namespace KSE.Services
{
    public static class KSECareerSetupService
    {
        public const double StarterFunds = 50000d;
        public const double StarterReputation = -50d;

        // Final nodes requested for the starter package.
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
        // The ProtoTechNode API updates the R&D save state without spending science.
        public static bool TryUnlockStarterTechnology(KSESaveData data)
        {
            if (data == null || !data.StarterPackageAccepted)
                return false;

            if (data.StarterTechnologyUnlocked)
                return true;

            if (ResearchAndDevelopment.Instance == null ||
                AssetBase.RnDTechTree == null ||
                GameDatabase.Instance == null)
                return false;

            var techs = AssetBase.RnDTechTree.GetTreeTechs();
            ConfigNode[] definitions = GameDatabase.Instance.GetConfigNodes("RDNode");

            if (techs == null || techs.Length == 0 || definitions == null || definitions.Length == 0)
                return false;

            bool allUnlocked = true;

            foreach (string techId in StarterTechIds)
            {
                if (!UnlockTechAndParents(techId, definitions, techs, new HashSet<string>()))
                    allUnlocked = false;
            }

            ResearchAndDevelopment.RefreshTechTreeUI();

            if (allUnlocked)
                data.StarterTechnologyUnlocked = true;

            return data.StarterTechnologyUnlocked;
        }

        private static bool UnlockTechAndParents(
            string techId,
            ConfigNode[] definitions,
            ProtoTechNode[] techs,
            HashSet<string> visiting)
        {
            if (string.IsNullOrEmpty(techId))
                return false;

            // The root node ("start") and previously researched nodes are not
            // necessarily present in the RDNode definitions. Treat them as
            // satisfied before trying to resolve their configuration.
            if (ResearchAndDevelopment.GetTechnologyState(techId) == RDTech.State.Available)
                return true;

            if (!visiting.Add(techId))
                return false;

            try
            {
                ConfigNode definition = null;
                foreach (ConfigNode candidate in definitions)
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
                            if (UnlockTechAndParents(parent.GetValue("parentID"), definitions, techs, visiting))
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
                            if (!UnlockTechAndParents(parent.GetValue("parentID"), definitions, techs, visiting))
                                return false;
                        }
                    }
                }

                ProtoTechNode target = null;
                foreach (ProtoTechNode tech in techs)
                {
                    if (tech != null && tech.techID == techId)
                    {
                        target = tech;
                        break;
                    }
                }

                if (target == null)
                    return false;

                // UnlockProtoTechNode writes the node into R&D's internal
                // protoTechNodes dictionary and populates partsPurchased when
                // the difficulty settings require it. SetTechState alone only
                // replaces nodes that already exist in that dictionary.
                ResearchAndDevelopment.Instance.UnlockProtoTechNode(target);

                // Career settings may require individual part entry purchases.
                // The starter package promises these technologies and their
                // parts as a complete unlock, so mark every part in this node
                // as purchased as well.
                ProtoTechNode unlockedNode = ResearchAndDevelopment.Instance.GetTechState(techId);
                if (unlockedNode != null)
                {
                    if (unlockedNode.partsPurchased == null)
                        unlockedNode.partsPurchased = new List<AvailablePart>();

                    foreach (AvailablePart part in PartLoader.LoadedPartsList)
                    {
                        if (part != null && part.TechRequired == techId &&
                            !unlockedNode.partsPurchased.Contains(part))
                            unlockedNode.partsPurchased.Add(part);
                    }

                    ResearchAndDevelopment.Instance.SetTechState(techId, unlockedNode);
                }

                bool unlocked = ResearchAndDevelopment.GetTechnologyState(techId) == RDTech.State.Available;
                if (!unlocked)
                    Debug.LogWarning("[KSE] Starter package could not confirm technology unlock: " + techId);

                return unlocked;
            }
            finally
            {
                visiting.Remove(techId);
            }
        }
    }
}
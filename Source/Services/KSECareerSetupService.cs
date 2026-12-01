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
            if (string.IsNullOrEmpty(techId) || !visiting.Add(techId))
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

                // Update the persistent R&D state directly. This bypasses the
                // science-cost path used by RDTech.ResearchTech().
                target.state = RDTech.State.Available;
                ResearchAndDevelopment.Instance.SetTechState(techId, target);
                ResearchAndDevelopment.Instance.UnlockProtoTechNode(target);

                return ResearchAndDevelopment.GetTechnologyState(techId) == RDTech.State.Available;
            }
            finally
            {
                visiting.Remove(techId);
            }
        }
    }
}
using System.Collections.Generic;
using KSE.Data;
using UnityEngine;

namespace KSE.Services
{
    public static class KSECareerSetupService
    {
        public const double StarterFunds = 50000d;
        public const double StarterReputation = -50d;

        private static readonly string[] StarterTechIds =
        {
            "start",
            "basicRocketry",
            "engineering101",
            "generalRocketry",
            "stability",
            "survivability",
            "advRocketry",
            "generalConstruction",
            "flightControl",
            "basicScience",
            "aerodynamicSystems"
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

        // The starter package is an explicit grant: unlock the selected nodes directly,
        // without relying on the RDNode prerequisite graph.
        public static bool TryUnlockStarterTechnology(KSESaveData data)
        {
            if (data == null || !data.StarterPackageAccepted)
                return false;

            if (ResearchAndDevelopment.Instance == null || AssetBase.RnDTechTree == null)
                return false;

            ProtoTechNode[] treeTechs = AssetBase.RnDTechTree.GetTreeTechs();
            if (treeTechs == null || treeTechs.Length == 0)
                return false;

            bool allUnlocked = true;
            foreach (string techId in StarterTechIds)
            {
                if (!UnlockTechnology(techId, treeTechs))
                {
                    allUnlocked = false;
                    Debug.LogWarning("[KSE] Starter technology is not ready yet: " + techId);
                }
            }

            ResearchAndDevelopment.RefreshTechTreeUI();
            data.StarterTechnologyUnlocked = allUnlocked;
            return allUnlocked;
        }

        private static bool UnlockTechnology(string techId, ProtoTechNode[] treeTechs)
        {
            ProtoTechNode treeNode = null;
            foreach (ProtoTechNode candidate in treeTechs)
            {
                if (candidate != null && candidate.techID == techId)
                {
                    treeNode = candidate;
                    break;
                }
            }

            if (treeNode == null)
            {
                Debug.LogError("[KSE] Technology ID not found in loaded tech tree: " + techId);
                return false;
            }

            ProtoTechNode savedNode = ResearchAndDevelopment.Instance.GetTechState(techId);
            if (savedNode == null)
            {
                ResearchAndDevelopment.Instance.UnlockProtoTechNode(treeNode);
                savedNode = ResearchAndDevelopment.Instance.GetTechState(techId);
            }

            if (savedNode == null)
            {
                Debug.LogError("[KSE] R&D did not create a saved technology node: " + techId);
                return false;
            }

            savedNode.state = RDTech.State.Available;
            if (savedNode.partsPurchased == null)
                savedNode.partsPurchased = new List<AvailablePart>();

            // The VAB/SPH also checks partsPurchased. Wait until PartLoader is ready
            // so the grant is not marked complete before all matching parts are added.
            if (PartLoader.LoadedPartsList == null)
                return false;

            foreach (AvailablePart part in PartLoader.LoadedPartsList)
            {
                if (part != null && part.TechRequired == techId && !savedNode.partsPurchased.Contains(part))
                    savedNode.partsPurchased.Add(part);
            }

            ResearchAndDevelopment.Instance.SetTechState(techId, savedNode);
            bool unlocked = ResearchAndDevelopment.GetTechnologyState(techId) == RDTech.State.Available;
            if (!unlocked)
                Debug.LogError("[KSE] R&D rejected Available state for technology: " + techId);

            return unlocked;
        }
    }
}
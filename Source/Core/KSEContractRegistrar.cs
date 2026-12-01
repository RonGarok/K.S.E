using System;
using Contracts;
using UnityEngine;

namespace KSE
{
    /// <summary>
    /// Explicitly registers K.S.E. contract classes with the live stock ContractSystem.
    /// KSP's contract list can be initialized before a mod's scene add-on runs, so
    /// registration is deferred until the career ContractSystem is ready.
    /// </summary>
    internal static class KSEContractRegistrar
    {
        private static ContractSystem registeredSystem;

        public static void TryRegister()
        {
            ContractSystem system = ContractSystem.Instance;
            if (system == null || ContractSystem.ContractTypes == null)
                return;

            if (registeredSystem == system &&
                ContractSystem.ContractTypes.Contains(typeof(Contracts.CommercialLaunchContract)) &&
                ContractSystem.ContractTypes.Contains(typeof(Contracts.CommercialObservationContract)) &&
                ContractSystem.ContractTypes.Contains(typeof(Contracts.CommercialResearchContract)) &&
                ContractSystem.ContractTypes.Contains(typeof(Contracts.CommercialExplorationContract)) &&
                ContractSystem.ContractTypes.Contains(typeof(Contracts.CommercialLandingContract)) &&
                ContractSystem.ContractTypes.Contains(typeof(Contracts.CommercialRelayContract)))
                return;

            Register(typeof(Contracts.CommercialLaunchContract));
            Register(typeof(Contracts.CommercialObservationContract));
            Register(typeof(Contracts.CommercialResearchContract));
            Register(typeof(Contracts.CommercialExplorationContract));
            Register(typeof(Contracts.CommercialLandingContract));
            Register(typeof(Contracts.CommercialRelayContract));

            registeredSystem = system;
            Debug.Log("[KSE] Native contracts registered. Contract type count: " +
                ContractSystem.ContractTypes.Count);
        }

        private static void Register(Type contractType)
        {
            if (ContractSystem.ContractTypes.Contains(contractType))
            {
                Debug.Log("[KSE] Contract type already registered: " + contractType.FullName);
                return;
            }

            ContractSystem.ContractTypes.Add(contractType);
            Debug.Log("[KSE] Registered native contract type: " + contractType.FullName);
        }
    }
}
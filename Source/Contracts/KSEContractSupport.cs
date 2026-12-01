using System;
using Contracts;
using Contracts.Agents;
using Contracts.Parameters;
using KSE.Services;

namespace KSE.Contracts
{
    internal static class KSEContractSupport
    {
        public static Agent FindAgent(string name)
        {
            if (AgentList.Instance == null) return null;
            return AgentList.Instance.GetAgent(name);
        }

        public static void RecordOutcome(string companyName, bool completed)
        {
            KSEScenario scenario = KSEScenario.Instance;
            if (scenario == null || scenario.Data == null) return;
            KSEReputationService.RecordContractResult(
                scenario.Data, companyName, completed, Planetarium.GetUniversalTime());
        }

        /// <summary>
        /// Adds a real orbital situation requirement and, for most missions,
        /// a randomized altitude envelope so K.S.E. contracts are not all identical.
        /// </summary>
        public static void AddOrbitRequirements(
            Contract contract,
            CelestialBody body,
            int missionSeed,
            string orbitTitle)
        {
            contract.AddParameter(new ReachSituation(
                Vessel.Situations.ORBITING,
                orbitTitle));

            // Keep some contracts as simple orbital deployments while making
            // most generated contracts specify an operational altitude band.
            int profile = Math.Abs(missionSeed == int.MinValue ? 0 : missionSeed) % 3;
            if (profile == 0) return;

            float minAltitude;
            float maxAltitude;
            GetAltitudeEnvelope(body, profile, out minAltitude, out maxAltitude);

            contract.AddParameter(new ReachAltitudeEnvelope(minAltitude, maxAltitude));
        }

        private static void GetAltitudeEnvelope(
            CelestialBody body,
            int profile,
            out float minAltitude,
            out float maxAltitude)
        {
            string bodyName = body == null ? "Kerbin" : body.bodyName;

            switch (bodyName)
            {
                case "Mun":
                    minAltitude = profile == 1 ? 15000f : 25000f;
                    maxAltitude = profile == 1 ? 45000f : 65000f;
                    return;

                case "Minmus":
                    minAltitude = profile == 1 ? 10000f : 20000f;
                    maxAltitude = profile == 1 ? 30000f : 45000f;
                    return;

                case "Duna":
                    minAltitude = profile == 1 ? 50000f : 75000f;
                    maxAltitude = profile == 1 ? 100000f : 140000f;
                    return;

                case "Ike":
                    minAltitude = profile == 1 ? 12000f : 20000f;
                    maxAltitude = profile == 1 ? 35000f : 50000f;
                    return;

                case "Eve":
                    minAltitude = profile == 1 ? 90000f : 130000f;
                    maxAltitude = profile == 1 ? 160000f : 220000f;
                    return;

                default:
                    minAltitude = profile == 1 ? 75000f : 100000f;
                    maxAltitude = profile == 1 ? 160000f : 220000f;
                    return;
            }
        }
    }
}
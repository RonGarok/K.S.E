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
        /// Every orbital contract receives a deterministic, body-specific altitude
        /// envelope. The mission seed selects one of three operational orbit classes.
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

            int profile = Math.Abs(missionSeed == int.MinValue ? 0 : missionSeed) % 3;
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
                    SetRange(profile, 12000f, 18000f, 25000f, 35000f, 45000f, 60000f, out minAltitude, out maxAltitude);
                    return;
                case "Minmus":
                    SetRange(profile, 8000f, 12000f, 18000f, 25000f, 30000f, 40000f, out minAltitude, out maxAltitude);
                    return;
                case "Duna":
                    SetRange(profile, 45000f, 65000f, 75000f, 100000f, 115000f, 145000f, out minAltitude, out maxAltitude);
                    return;
                case "Ike":
                    SetRange(profile, 10000f, 16000f, 20000f, 30000f, 35000f, 48000f, out minAltitude, out maxAltitude);
                    return;
                case "Eve":
                    SetRange(profile, 80000f, 110000f, 130000f, 170000f, 190000f, 230000f, out minAltitude, out maxAltitude);
                    return;
                default:
                    SetRange(profile, 80000f, 110000f, 120000f, 160000f, 180000f, 220000f, out minAltitude, out maxAltitude);
                    return;
            }
        }

        private static void SetRange(
            int profile,
            float min1, float max1,
            float min2, float max2,
            float min3, float max3,
            out float minAltitude,
            out float maxAltitude)
        {
            if (profile == 0)
            {
                minAltitude = min1;
                maxAltitude = max1;
            }
            else if (profile == 1)
            {
                minAltitude = min2;
                maxAltitude = max2;
            }
            else
            {
                minAltitude = min3;
                maxAltitude = max3;
            }
        }
    }
}
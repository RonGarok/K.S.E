using System;
using Contracts;
using Contracts.Parameters;

namespace KSE.Contracts
{
    /// <summary>Commercial exploration contract targeting Kerbin's moons and planets.</summary>
    public sealed class CommercialExplorationContract : Contract
    {
        private const string Customer = "Munar Development Consortium";

        public override bool MeetRequirements()
        {
            return HighLogic.CurrentGame != null &&
                   HighLogic.CurrentGame.Mode == Game.Modes.CAREER &&
                   GetTargetBody() != null;
        }

        protected override bool Generate()
        {
            CelestialBody body = GetTargetBody();
            if (body == null) return false;

            SetExpiry(2, 6);
            SetDeadlineDays(GetDeadline(body));
            SetFunds(GetAdvance(body), GetReward(body), 0f, body);
            SetReputation(GetRep(body), -4f);
            SetScience(GetScience(body), body);
            agent = KSEContractSupport.FindAgent(Customer);

            AddParameter(new ReachDestination(
                body,
                "Reach the " + body.bodyName + " system"));

            KSEContractSupport.AddOrbitRequirements(
                this,
                body,
                MissionSeed,
                "Establish a stable orbit around " + body.bodyName);

            return true;
        }

        protected override string GetHashString()
        {
            return GetType().FullName + "_" + MissionSeed;
        }

        protected override string GetTitle()
        {
            CelestialBody body = GetTargetBody();
            return body == null
                ? "Commercial planetary exploration"
                : "Commercial exploration of " + body.bodyName;
        }

        protected override string GetDescription()
        {
            CelestialBody body = GetTargetBody();
            if (body == null) return "Explore a target selected by the commercial market.";

            return "The " + Customer + " is financing an expansion of commercial operations beyond Kerbin. " +
                   "Send a spacecraft to the " + body.bodyName + " system and establish a stable orbit. " +
                   "The mission will provide the customer with operational orbital data for future infrastructure planning.";
        }

        protected override string GetSynopsys()
        {
            CelestialBody body = GetTargetBody();
            return body == null
                ? "Explore a new planetary system for a commercial customer."
                : "Reach and orbit " + body.bodyName + " for commercial exploration.";
        }

        protected override string MessageAccepted()
        {
            return "The " + Customer + " has approved the exploration mission and issued the advance.";
        }

        protected override string MessageCompleted()
        {
            KSEContractSupport.RecordOutcome(Customer, true);
            return "The " + Customer + " has received the orbital survey data and completed the contract.";
        }

        protected override string MessageFailed()
        {
            KSEContractSupport.RecordOutcome(Customer, false);
            return "The " + Customer + " has closed the unsuccessful exploration contract.";
        }

        private CelestialBody GetTargetBody()
        {
            CelestialBody[] candidates =
            {
                FindBody("Mun"),
                FindBody("Minmus"),
                FindBody("Duna"),
                FindBody("Ike"),
                FindBody("Eve")
            };

            int index = Math.Abs(MissionSeed) % candidates.Length;
            return candidates[index];
        }

        private static CelestialBody FindBody(string name)
        {
            if (FlightGlobals.Bodies == null)
                return null;

            for (int i = 0; i < FlightGlobals.Bodies.Count; i++)
            {
                CelestialBody body = FlightGlobals.Bodies[i];
                if (body != null && body.bodyName == name)
                    return body;
            }

            return null;
        }

        private static float GetAdvance(CelestialBody body)
        {
            return body == null ? 0f : body.bodyName == "Mun" ? 30000f :
                body.bodyName == "Minmus" ? 42000f :
                body.bodyName == "Ike" ? 65000f :
                body.bodyName == "Duna" ? 90000f : 120000f;
        }

        private static float GetReward(CelestialBody body)
        {
            return body == null ? 0f : GetAdvance(body) * 3f;
        }

        private static float GetDeadline(CelestialBody body)
        {
            return body == null ? 60f : body.bodyName == "Mun" ? 45f :
                body.bodyName == "Minmus" ? 50f :
                body.bodyName == "Ike" ? 90f :
                body.bodyName == "Duna" ? 120f : 150f;
        }

        private static float GetRep(CelestialBody body)
        {
            return body == null ? 0f : body.bodyName == "Mun" ? 3f :
                body.bodyName == "Minmus" ? 4f : 6f;
        }

        private static float GetScience(CelestialBody body)
        {
            return body == null ? 0f : body.bodyName == "Mun" ? 8f :
                body.bodyName == "Minmus" ? 10f : 18f;
        }
    }
}
using System;
using Contracts;
using Contracts.Parameters;

namespace KSE.Contracts
{
    /// <summary>Commercial landing contract for bodies with practical surface access.</summary>
    public sealed class CommercialLandingContract : Contract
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

            SetExpiry(3, 7);
            SetDeadlineDays(body == FindBody("Mun") ? 60f : 90f);
            SetFunds(35000f, body == FindBody("Mun") ? 110000f : 160000f, 0f, body);
            SetReputation(4f, -5f);
            SetScience(body == FindBody("Mun") ? 10f : 18f, body);
            agent = KSEContractSupport.FindAgent(Customer);

            AddParameter(new ReachSituation(
                Vessel.Situations.LANDED,
                "Land on " + body.bodyName));

            return true;
        }

        protected override string GetHashString()
        {
            return GetType().FullName + "_" + MissionSeed;
        }

        protected override string GetTitle()
        {
            CelestialBody body = GetTargetBody();
            return body == null ? "Commercial landing mission" : "Commercial landing on " + body.bodyName;
        }

        protected override string GetDescription()
        {
            CelestialBody body = GetTargetBody();
            return body == null
                ? "Land a commercial spacecraft on a selected celestial body."
                : "The " + Customer + " needs surface access for infrastructure planning. " +
                  "Deliver a spacecraft to the surface of " + body.bodyName + " and complete a controlled landing.";
        }

        protected override string GetSynopsys()
        {
            CelestialBody body = GetTargetBody();
            return body == null
                ? "Complete a commercial landing."
                : "Land a commercial spacecraft on " + body.bodyName + ".";
        }

        protected override string MessageAccepted()
        {
            return "The " + Customer + " has authorised the landing mission.";
        }

        protected override string MessageCompleted()
        {
            KSEContractSupport.RecordOutcome(Customer, true);
            return "The " + Customer + " confirms that the surface landing was successful.";
        }

        protected override string MessageFailed()
        {
            KSEContractSupport.RecordOutcome(Customer, false);
            return "The " + Customer + " has closed the failed landing mission.";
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

        private CelestialBody GetTargetBody()
        {
            CelestialBody[] candidates =
            {
                FindBody("Mun"),
                FindBody("Minmus")
            };

            return candidates[Math.Abs(MissionSeed) % candidates.Length];
        }
    }
}
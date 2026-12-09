using Contracts;
using Contracts.Parameters;

namespace KSE.Contracts
{
    /// <summary>Commercial relay deployment contract.</summary>
    public sealed class CommercialRelayContract : Contract
    {
        private const string Customer = "Kerbin Navigation Authority";

        public override bool MeetRequirements()
        {
            return HighLogic.CurrentGame != null &&
                   HighLogic.CurrentGame.Mode == Game.Modes.CAREER;
        }

        protected override bool Generate()
        {
            SetExpiry(2, 5);
            SetDeadlineDays(50f);
            SetFunds(12000f, 48000f, 0f);
            SetReputation(2.5f, -3f);
            SetScience(3f);
            agent = KSEContractSupport.FindAgent(Customer);

            KSEContractSupport.AddOrbitRequirements(
                this,
                FlightGlobals.GetHomeBody(),
                MissionSeed,
                "Establish an operational relay orbit around Kerbin");

            return true;
        }

        protected override string GetHashString()
        {
            return GetType().FullName + "_" + MissionSeed;
        }

        protected override string GetTitle()
        {
            return "Commercial navigation relay deployment";
        }

        protected override string GetDescription()
        {
            return "The " + Customer + " is expanding its orbital navigation infrastructure. " +
                   "Deploy a relay spacecraft into a stable Kerbin orbit. This contract establishes the " +
                   "commercial demand for navigation services. This contract requires a compact transmitter, a deployable solar panel and at least 50 EC of battery capacity. The assigned VAB design is checked before launch. The relay must reach the requested operational orbit around Kerbin.";
        }

        protected override string GetSynopsys()
        {
            return "Deploy a commercial navigation relay around Kerbin.";
        }

        protected override string MessageAccepted()
        {
            return "The " + Customer + " has accepted the relay deployment proposal.";
        }

        protected override string MessageCompleted()
        {
            KSEContractSupport.RecordOutcome(Customer, true);
            return "The " + Customer + " confirms that the navigation relay is in orbit.";
        }

        protected override string MessageFailed()
        {
            KSEContractSupport.RecordOutcome(Customer, false);
            return "The " + Customer + " has closed the failed navigation relay contract.";
        }
    }
}
using Contracts;
using Contracts.Parameters;

namespace KSE.Contracts
{
    /// <summary>Commercial research-platform deployment contract.</summary>
    public sealed class CommercialResearchContract : Contract
    {
        private const string Customer = "Kerbin Research Bureau";

        public override bool MeetRequirements()
        {
            return HighLogic.CurrentGame != null &&
                   HighLogic.CurrentGame.Mode == Game.Modes.CAREER;
        }

        protected override bool Generate()
        {
            SetExpiry(2, 5);
            SetDeadlineDays(55f);
            SetFunds(4500f, 22000f, 0f);
            SetReputation(1.5f, -2f);
            SetScience(0f);
            agent = KSEContractSupport.FindAgent(Customer);

            KSEContractSupport.AddOrbitRequirements(
                this,
                FlightGlobals.GetHomeBody(),
                MissionSeed,
                "Establish orbit for the research platform");

            return true;
        }

        protected override string GetHashString()
        {
            return GetType().FullName + "_" + MissionSeed;
        }

        protected override string GetTitle()
        {
            return "Low-orbit research platform deployment";
        }

        protected override string GetDescription()
        {
            return "The Kerbin Research Bureau is funding a small orbital research platform to validate a new " +
                   "generation of uncrewed experiments. Deliver the platform to a stable orbit around Kerbin. " +
                   "The assigned VAB design must include a science instrument, a compact antenna, a deployable solar panel and at least 50 EC of battery capacity. The requested Kerbin orbit is specified by the contract's altitude parameter. Experiment operation and science-data recovery are not yet simulated by K.S.E.";
        }

        protected override string GetSynopsys()
        {
            return "Deploy a low-orbit research platform for the Kerbin Research Bureau.";
        }

        protected override string MessageAccepted()
        {
            return "The Kerbin Research Bureau has authorised the deployment and transferred the advance.";
        }

        protected override string MessageCompleted()
        {
            KSEContractSupport.RecordOutcome(Customer, true);
            return "The Kerbin Research Bureau confirms that the research platform has reached orbit.";
        }

        protected override string MessageFailed()
        {
            KSEContractSupport.RecordOutcome(Customer, false);
            return "The Kerbin Research Bureau has recorded the failed deployment and closed the commission.";
        }
    }
}
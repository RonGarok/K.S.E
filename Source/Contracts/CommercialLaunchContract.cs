using Contracts;
using Contracts.Parameters;

namespace KSE.Contracts
{
    /// <summary>Commercial launch contract issued by Kerbin Communications.</summary>
    public sealed class CommercialLaunchContract : Contract
    {
        private const string Customer = "Kerbin Communications";

        public override bool MeetRequirements()
        {
            return HighLogic.CurrentGame != null &&
                   HighLogic.CurrentGame.Mode == Game.Modes.CAREER;
        }

        protected override bool Generate()
        {
            SetExpiry(2, 5);
            SetDeadlineDays(45f);
            SetFunds(5000f, 25000f, 0f);
            SetReputation(1.5f, -2f);
            SetScience(0f);
            agent = KSEContractSupport.FindAgent(Customer);

            KSEContractSupport.AddOrbitRequirements(
                this,
                FlightGlobals.GetHomeBody(),
                MissionSeed,
                "Establish a stable orbit around Kerbin");

            return true;
        }

        protected override string GetHashString()
        {
            return GetType().FullName + "_" + MissionSeed;
        }

        protected override string GetTitle()
        {
            return "Commercial communications payload launch";
        }

        protected override string GetDescription()
        {
            return "Kerbin Communications is expanding its orbital communications network and has commissioned " +
                   "your space programme to deliver a new payload. Place a spacecraft into a stable orbit around " +
                   "Kerbin so that the customer can begin commissioning its communications equipment. " +
                   "The customer will release the completion payment once the orbital deployment objective is met.";
        }

        protected override string GetSynopsys()
        {
            return "Deliver a commercial communications payload to Kerbin orbit for Kerbin Communications.";
        }

        protected override string MessageAccepted()
        {
            return "Kerbin Communications has approved the launch order. The contractual advance has been issued.";
        }

        protected override string MessageCompleted()
        {
            KSEContractSupport.RecordOutcome(Customer, true);
            return "Kerbin Communications confirms that the payload has reached orbit. The contract is complete.";
        }

        protected override string MessageFailed()
        {
            KSEContractSupport.RecordOutcome(Customer, false);
            return "Kerbin Communications has recorded the failed deployment and withdrawn its commission.";
        }
    }
}
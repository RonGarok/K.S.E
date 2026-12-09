using Contracts;
using Contracts.Parameters;

namespace KSE.Contracts
{
    /// <summary>Commercial orbital-observation contract.</summary>
    public sealed class CommercialObservationContract : Contract
    {
        private const string Customer = "Kerbin Mapping Office";

        public override bool MeetRequirements()
        {
            return HighLogic.CurrentGame != null &&
                   HighLogic.CurrentGame.Mode == Game.Modes.CAREER;
        }

        protected override bool Generate()
        {
            SetExpiry(2, 5);
            SetDeadlineDays(60f);
            SetFunds(6500f, 32000f, 0f);
            SetReputation(2f, -2.5f);
            SetScience(0f);
            agent = KSEContractSupport.FindAgent(Customer);

            KSEContractSupport.AddOrbitRequirements(
                this,
                FlightGlobals.GetHomeBody(),
                MissionSeed,
                "Place an observation spacecraft into orbit around Kerbin");

            return true;
        }

        protected override string GetHashString()
        {
            return GetType().FullName + "_" + MissionSeed;
        }

        protected override string GetTitle()
        {
            return "Kerbin orbital observation demonstrator";
        }

        protected override string GetDescription()
        {
            return "The Kerbin Mapping Office is commissioning an orbital observation demonstrator to support " +
                   "future surface-mapping operations. Launch an observation spacecraft and establish an orbit " +
                   "around Kerbin. The assigned VAB design must include a science instrument, a compact antenna, a deployable solar panel and at least 50 EC of battery capacity. The requested Kerbin orbit is specified by the contract's altitude parameter.";
        }

        protected override string GetSynopsys()
        {
            return "Deploy an orbital observation demonstrator for the Kerbin Mapping Office.";
        }

        protected override string MessageAccepted()
        {
            return "The Kerbin Mapping Office has accepted the mission proposal and issued the advance.";
        }

        protected override string MessageCompleted()
        {
            KSEContractSupport.RecordOutcome(Customer, true);
            return "The Kerbin Mapping Office has confirmed the orbital deployment. The contract is complete.";
        }

        protected override string MessageFailed()
        {
            KSEContractSupport.RecordOutcome(Customer, false);
            return "The Kerbin Mapping Office has recorded the unsuccessful deployment and cancelled the commission.";
        }
    }
}
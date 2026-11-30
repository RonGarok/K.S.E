using Contracts;
using Contracts.Parameters;

namespace KSE.Contracts
{
    /// <summary>
    /// A first native KSP contract used to prove that K.S.E. can participate in
    /// the stock Mission Control contract flow without removing stock contracts.
    /// </summary>
    public sealed class CommercialLaunchContract : Contract
    {
        private const float AdvanceFunds = 5000f;
        private const float CompletionFunds = 25000f;

        protected override bool MeetRequirements()
        {
            return HighLogic.CurrentGame != null &&
                   HighLogic.CurrentGame.Mode == Game.Modes.CAREER;
        }

        protected override bool Generate()
        {
            SetExpiry(2, 5);
            SetDeadlineDays(45f);
            SetFunds(AdvanceFunds, CompletionFunds, 0f);
            SetReputation(1f, -1f);
            SetScience(0f);

            AddParameter(new ReachSituation(
                Vessel.Situations.ORBITING,
                "Place a payload into orbit around Kerbin"));

            return true;
        }

        protected override string GetHashString()
        {
            return GetType().FullName + "_" + MissionSeed;
        }

        protected override string GetTitle()
        {
            return "Commercial launch demonstration";
        }

        protected override string GetDescription()
        {
            return "A commercial customer wants to demonstrate the delivery of a payload into orbit. " +
                   "Launch a vessel and establish a stable orbit around Kerbin.";
        }

        protected override string GetSynopsys()
        {
            return "Launch a payload into orbit around Kerbin for a commercial customer.";
        }

        protected override string MessageCompleted()
        {
            return "The customer has confirmed that the payload reached orbit. Payment has been issued.";
        }

        protected override string MessageAccepted()
        {
            return "The customer has approved the launch contract. The advance has been transferred.";
        }
    }
}

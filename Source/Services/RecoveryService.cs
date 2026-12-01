using System;
using KSE.Data;
using KSP.UI.Screens;

namespace KSE.Services
{
    /// <summary>
    /// Handles K.S.E.'s reusable-hardware reimbursement on top of stock recovery.
    /// </summary>
    public static class RecoveryService
    {
        private const double IntactRefundRate = 0.60d;

        public static void OnVesselRecoveryProcessing(
            ProtoVessel vessel,
            MissionRecoveryDialog dialog,
            float recoveryScore)
        {
            if (vessel == null || dialog == null || recoveryScore < 0.999f)
                return;

            double eligiblePartValue = 0d;
            int recoveredPartCount = 0;

            foreach (ProtoPartSnapshot snapshot in vessel.GetAllProtoPartsIncludingCargo())
            {
                if (snapshot == null || string.IsNullOrEmpty(snapshot.partName))
                    continue;

                AvailablePart partInfo = PartLoader.getPartInfoByName(snapshot.partName);
                if (partInfo == null)
                    continue;

                double partValue = partInfo.cost + snapshot.moduleCosts;
                if (partValue <= 0d)
                    continue;

                eligiblePartValue += partValue;
                recoveredPartCount++;
            }

            if (eligiblePartValue <= 0d || Funding.Instance == null)
                return;

            double refund = eligiblePartValue * IntactRefundRate;
            Funding.Instance.AddFunds(refund, TransactionReasons.VesselRecovery);

            KSEScenario scenario = KSEScenario.Instance;
            if (scenario != null && scenario.Data != null)
            {
                scenario.Data.Transactions.Add(new FinancialTransactionRecord(
                    "K.S.E. intact-part recovery refund (60%): " + vessel.vesselName,
                    vessel.vesselID.ToString(),
                    TransactionType.RecoveryRefund,
                    refund,
                    Planetarium.GetUniversalTime()));
            }

            ScreenMessages.PostScreenMessage(
                "K.S.E. recovery: +" + refund.ToString("N0") +
                " Funds (60% intact-part refund, " + recoveredPartCount + " part(s))",
                6f,
                ScreenMessageStyle.UPPER_CENTER);
        }
    }
}
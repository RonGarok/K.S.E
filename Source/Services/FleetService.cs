using System.Linq;
using KSE.Data;

namespace KSE.Services
{
    /// <summary>
    /// Refreshes the last known state of K.S.E.-registered spacecraft.
    /// Missing vessels keep their last known values instead of being marked destroyed.
    /// </summary>
    public static class FleetService
    {
        public static void Refresh(KSESaveData data, double universalTime)
        {
            if (data == null || FlightGlobals.Vessels == null) return;

            foreach (SatelliteRecord record in data.Satellites)
            {
                Vessel vessel = FlightGlobals.Vessels.FirstOrDefault(v =>
                    v != null && v.id.ToString() == record.VesselId);
                if (vessel == null) continue;

                record.VesselName = vessel.vesselName;
                record.LastKnownSituation = vessel.situation.ToString();
                record.LastKnownBody = vessel.mainBody == null ? "Unknown" : vessel.mainBody.bodyName;
                record.LastKnownAltitude = vessel.altitude;
                record.LastKnownApoapsis = vessel.orbit == null ? 0d : vessel.orbit.ApA;
                record.LastKnownPeriapsis = vessel.orbit == null ? 0d : vessel.orbit.PeA;
                record.LastUpdateUniversalTime = universalTime;
                record.Operational = true;
            }
        }
    }
}
using System;

namespace KSE.Data
{
    public enum SatelliteRole
    {
        Communications,
        Relay,
        EarthObservation,
        Weather,
        Navigation,
        Science,
        Unknown
    }

    [Serializable]
    public sealed class SatelliteRecord
    {
        public string Id;
        public string VesselId;
        public string VesselName;
        public string CompanyId;
        public SatelliteRole Role;
        public string RegisteredAt;
        public bool Operational;
        public double Capacity;
        public double MonthlyOperatingCost;
        public string LastKnownBody;
        public string LastKnownSituation;
        public double LastKnownAltitude;
        public double LastKnownApoapsis;
        public double LastKnownPeriapsis;
        public double LastUpdateUniversalTime;

        public SatelliteRecord()
        {
            Id = Guid.NewGuid().ToString("N");
            VesselId = string.Empty;
            VesselName = "Unnamed spacecraft";
            CompanyId = string.Empty;
            Role = SatelliteRole.Unknown;
            RegisteredAt = DateTime.UtcNow.ToString("o");
            Operational = true;
            Capacity = 0d;
            MonthlyOperatingCost = 0d;
            LastKnownBody = "Unknown";
            LastKnownSituation = "Unknown";
            LastKnownAltitude = 0d;
            LastKnownApoapsis = 0d;
            LastKnownPeriapsis = 0d;
            LastUpdateUniversalTime = 0d;
        }
    }
}
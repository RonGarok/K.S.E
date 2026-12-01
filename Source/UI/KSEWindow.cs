using System;
using System.Linq;
using KSE.Data;
using KSE.Services;
using UnityEngine;

namespace KSE
{
    public sealed class KSEWindow
    {
        private Rect rect = new Rect(30f, 90f, 520f, 560f);
        private bool visible;
        private string satelliteName = string.Empty;
        private SatelliteRole selectedRole = SatelliteRole.Communications;
        private Vector2 scroll;
        private string statusMessage = "Market data loaded.";

        public void Draw()
        {
            if (GUI.Button(new Rect(10f, 10f, 115f, 28f), "K.S.E."))
                visible = !visible;

            if (!visible) return;
            rect = GUI.Window(741203, rect, DrawWindow, "Kerbal Space Economy");
        }

        private void DrawWindow(int id)
        {
            KSEScenario scenario = KSEScenario.Instance;
            if (scenario == null)
            {
                GUILayout.Label("K.S.E. career data is not available in this scene.");
                GUI.DragWindow();
                return;
            }

            scenario.EnsureInitialized();
            KSESaveData data = scenario.Data;
            GUILayout.Label("Commercial standing: " + data.PlayerReputation.ToString("0.0") + " / 100");
            GUILayout.Label("Tracked spacecraft: " + data.Satellites.Count);

            if (HighLogic.LoadedScene == GameScenes.TRACKSTATION)
            {
                DrawTrackingStationFleet(data);
                GUI.DragWindow();
                return;
            }

            GUILayout.Label("Market ledger: " + MarketService.GetLedgerBalance(data).ToString("N0") + " funds");
            GUILayout.Space(8f);
            GUILayout.Label("Prototype market offers");

            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(205f));
            foreach (MarketContractRecord contract in data.MarketContracts)
            {
                CompanyRecord company = data.Companies.FirstOrDefault(c => c.Id == contract.CompanyId);
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label(contract.Title + "  [" + contract.Status + "]");
                GUILayout.Label((company == null ? "Independent client" : company.Name) +
                    "  |  " + contract.Category);
                GUILayout.Label(contract.Description, GUILayout.Height(34f));
                GUILayout.BeginHorizontal();
                GUILayout.Label("Reward: " + contract.Reward.ToString("N0") +
                    "  |  Advance: " + contract.Advance.ToString("N0"));
                if (contract.Status == MarketContractStatus.Offered && GUILayout.Button("Accept", GUILayout.Width(75f)))
                {
                    bool accepted = MarketService.Accept(data, contract.Id, CurrentUniversalTime());
                    statusMessage = accepted
                        ? "Offer accepted in the local K.S.E. ledger. It is not a native KSP contract."
                        : "This offer could not be accepted.";
                }
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }
            GUILayout.EndScrollView();

            GUILayout.Space(8f);
            GUILayout.Label("Companies and competitors");
            foreach (CompanyRecord company in data.Companies)
                GUILayout.Label(company.Name + " — " + company.Sector +
                    " | competitive rating: " + company.Reputation.ToString("0.0"));

            GUILayout.Space(8f);
            GUILayout.Label("Register an active vessel as a tracked spacecraft");
            satelliteName = GUILayout.TextField(satelliteName);
            selectedRole = (SatelliteRole)GUILayout.SelectionGrid((int)selectedRole,
                Enum.GetNames(typeof(SatelliteRole)), 3);

            GUI.enabled = HighLogic.LoadedSceneIsFlight && FlightGlobals.ActiveVessel != null;
            if (GUILayout.Button("Register active vessel"))
                RegisterActiveVessel(data);
            GUI.enabled = true;

            GUILayout.Space(6f);
            GUILayout.Label(statusMessage);
            GUILayout.Label("Native KSP contracts appear in Mission Control. The market-offer board remains a separate prototype.");
            GUI.DragWindow();
        }

        private void DrawTrackingStationFleet(KSESaveData data)
        {
            GUILayout.Space(6f);
            GUILayout.Label("Registered commercial spacecraft");
            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(390f));

            if (data.Satellites.Count == 0)
                GUILayout.Label("No spacecraft registered yet. Register a vessel from Flight first.");

            foreach (SatelliteRecord record in data.Satellites)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label(record.VesselName + "  |  " + record.Role);
                GUILayout.Label(record.LastKnownBody + " — " + record.LastKnownSituation);
                GUILayout.Label("Altitude: " + record.LastKnownAltitude.ToString("N0") +
                    " m | Ap: " + record.LastKnownApoapsis.ToString("N0") +
                    " m | Pe: " + record.LastKnownPeriapsis.ToString("N0") + " m");
                GUILayout.Label("Assign commercial role");
                record.Role = (SatelliteRole)GUILayout.SelectionGrid(
                    (int)record.Role,
                    new string[] { "Comms", "Relay", "Observation", "Weather", "Navigation", "Science", "Unknown" },
                    4,
                    GUILayout.Height(42f));
                GUILayout.EndVertical();
            }

            GUILayout.EndScrollView();
            GUILayout.Label("Data refreshes when KSP exposes a registered vessel; otherwise its last known orbit is retained.");
        }

        private static double CurrentUniversalTime()
        {
            return Planetarium.GetUniversalTime();
        }

        private void RegisterActiveVessel(KSESaveData data)
        {
            Vessel vessel = FlightGlobals.ActiveVessel;
            if (vessel == null)
            {
                statusMessage = "No active vessel is available.";
                return;
            }

            string vesselId = vessel.id.ToString();
            if (data.FindSatellite(vesselId) != null)
            {
                statusMessage = "This vessel is already registered.";
                return;
            }

            SatelliteRecord record = new SatelliteRecord();
            record.VesselId = vesselId;
            record.VesselName = string.IsNullOrEmpty(satelliteName) ? vessel.vesselName : satelliteName;
            record.Role = selectedRole;
            record.LastKnownBody = vessel.mainBody == null ? "Unknown" : vessel.mainBody.bodyName;
            record.LastKnownSituation = vessel.situation.ToString();
            record.LastKnownAltitude = vessel.altitude;
            record.LastKnownApoapsis = vessel.orbit == null ? 0d : vessel.orbit.ApA;
            record.LastKnownPeriapsis = vessel.orbit == null ? 0d : vessel.orbit.PeA;
            record.LastUpdateUniversalTime = CurrentUniversalTime();

            CompanyRecord firstCompany = data.Companies.FirstOrDefault();
            record.CompanyId = firstCompany == null ? string.Empty : firstCompany.Id;
            data.Satellites.Add(record);
            satelliteName = string.Empty;
            statusMessage = "Registered " + record.VesselName + " as " + record.Role + ".";
        }
    }
}
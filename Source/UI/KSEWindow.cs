using System;
using System.Linq;
using KSE.Data;
using UnityEngine;

namespace KSE
{
    public sealed class KSEWindow
    {
        private Rect rect = new Rect(30f, 90f, 430f, 470f);
        private bool visible;
        private string satelliteName = string.Empty;
        private SatelliteRole selectedRole = SatelliteRole.Communications;
        private Vector2 scroll;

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
                GUILayout.Label("K.S.E. save data is not available in this scene yet.");
                GUI.DragWindow();
                return;
            }

            scenario.EnsureInitialized();
            KSESaveData data = scenario.Data;

            GUILayout.BeginHorizontal();
            GUILayout.Label("Companies", GUILayout.Width(100f));
            GUILayout.Label(data.Companies.Count.ToString());
            GUILayout.Label("Tracked satellites", GUILayout.Width(130f));
            GUILayout.Label(data.Satellites.Count.ToString());
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            GUILayout.Label("Companies currently in the market");
            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(110f));
            foreach (CompanyRecord company in data.Companies)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(company.Name, GUILayout.Width(190f));
                GUILayout.Label(company.Sector, GUILayout.Width(130f));
                GUILayout.Label(company.Budget.ToString("N0") + " funds");
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();

            GUILayout.Space(8f);
            GUILayout.Label("Register an active vessel as a tracked spacecraft");
            satelliteName = GUILayout.TextField(satelliteName);
            selectedRole = (SatelliteRole)GUILayout.SelectionGrid((int)selectedRole,
                Enum.GetNames(typeof(SatelliteRole)), 3);

            if (GUILayout.Button("Register active vessel"))
                RegisterActiveVessel(data);

            GUILayout.Space(8f);
            GUILayout.Label("Tracked spacecraft");
            foreach (SatelliteRecord satellite in data.Satellites.ToList())
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(satellite.VesselName + " — " + satellite.Role, GUILayout.Width(285f));
                GUILayout.Label(satellite.Operational ? "Operational" : "Inactive");
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(6f);
            GUILayout.Label("Early development build. Registration is currently manual.");
            GUI.DragWindow();
        }

        private void RegisterActiveVessel(KSESaveData data)
        {
            Vessel vessel = FlightGlobals.ActiveVessel;
            if (vessel == null)
            {
                Debug.LogWarning("[KSE] No active vessel is available. Switch to a flight scene first.");
                return;
            }

            string vesselId = vessel.id.ToString();
            if (data.FindSatellite(vesselId) != null)
            {
                Debug.Log("[KSE] This vessel is already registered.");
                return;
            }

            SatelliteRecord record = new SatelliteRecord();
            record.VesselId = vesselId;
            record.VesselName = string.IsNullOrEmpty(satelliteName) ? vessel.vesselName : satelliteName;
            record.Role = selectedRole;
            record.CompanyId = data.Companies.FirstOrDefault() == null ? string.Empty : data.Companies[0].Id;
            data.Satellites.Add(record);
            satelliteName = string.Empty;

            Debug.Log("[KSE] Registered spacecraft: " + record.VesselName + " (" + record.Role + ")");
        }
    }
}

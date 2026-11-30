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

            GUILayout.BeginHorizontal();
            GUILayout.Label("Companies: " + data.Companies.Count);
            GUILayout.Label("Tracked spacecraft: " + data.Satellites.Count);
            GUILayout.EndHorizontal();

            GUILayout.Label("Market ledger: " + MarketService.GetLedgerBalance(data).ToString("N0") + " funds");
            GUILayout.Space(8f);
            GUILayout.Label("Contract offers");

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
                        ? "Contract accepted. The advance is recorded in the K.S.E. ledger."
                        : "This offer could not be accepted.";
                }
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }
            GUILayout.EndScrollView();

            GUILayout.Space(8f);
            GUILayout.Label("Companies");
            foreach (CompanyRecord company in data.Companies)
                GUILayout.Label(company.Name + " — " + company.Sector);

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
            GUILayout.Label("Development build: accepted offers are recorded locally; objectives and payouts are not wired into KSP contracts yet.");
            GUI.DragWindow();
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
            CompanyRecord firstCompany = data.Companies.FirstOrDefault();
            record.CompanyId = firstCompany == null ? string.Empty : firstCompany.Id;
            data.Satellites.Add(record);
            satelliteName = string.Empty;
            statusMessage = "Registered " + record.VesselName + " as " + record.Role + ".";
        }
    }
}

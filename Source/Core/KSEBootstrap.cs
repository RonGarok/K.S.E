using UnityEngine;
using KSE.Services;

namespace KSE
{
    [KSPAddon(KSPAddon.Startup.EveryScene, false)]
    public sealed class KSEBootstrap : MonoBehaviour
    {
        public static string CurrentFacility { get; private set; }

        private KSEWindow window;

        private void Start()
        {
            GameEvents.onVesselRecoveryProcessing.Add(RecoveryService.OnVesselRecoveryProcessing);
            GameEvents.onGUIAdministrationFacilitySpawn.Add(OnAdministration);
            GameEvents.onGUIAdministrationFacilityDespawn.Add(OnFacilityClosed);
            GameEvents.onGUIMissionControlSpawn.Add(OnMissionControl);
            GameEvents.onGUIMissionControlDespawn.Add(OnFacilityClosed);
            GameEvents.onGUIRnDComplexSpawn.Add(OnResearch);
            GameEvents.onGUIRnDComplexDespawn.Add(OnFacilityClosed);
            GameEvents.onGUIAstronautComplexSpawn.Add(OnAstronautCenter);
            GameEvents.onGUIAstronautComplexDespawn.Add(OnFacilityClosed);
        }

        private void OnDestroy()
        {
            GameEvents.onVesselRecoveryProcessing.Remove(RecoveryService.OnVesselRecoveryProcessing);
            GameEvents.onGUIAdministrationFacilitySpawn.Remove(OnAdministration);
            GameEvents.onGUIAdministrationFacilityDespawn.Remove(OnFacilityClosed);
            GameEvents.onGUIMissionControlSpawn.Remove(OnMissionControl);
            GameEvents.onGUIMissionControlDespawn.Remove(OnFacilityClosed);
            GameEvents.onGUIRnDComplexSpawn.Remove(OnResearch);
            GameEvents.onGUIRnDComplexDespawn.Remove(OnFacilityClosed);
            GameEvents.onGUIAstronautComplexSpawn.Remove(OnAstronautCenter);
            GameEvents.onGUIAstronautComplexDespawn.Remove(OnFacilityClosed);
            CurrentFacility = null;
            window = null;
        }

        private void OnAdministration() { CurrentFacility = "ADMINISTRATION"; }
        private void OnMissionControl() { CurrentFacility = "MISSIONCONTROL"; }
        private void OnResearch() { CurrentFacility = "RESEARCH"; }
        private void OnAstronautCenter() { CurrentFacility = "ASTRONAUTCENTER"; }
        private void OnFacilityClosed() { CurrentFacility = null; }

        private void Update()
        {
            if (HighLogic.CurrentGame == null ||
                HighLogic.CurrentGame.Mode != Game.Modes.CAREER)
                return;

            if (KSEScenario.Instance != null)
                KSEScenario.Instance.EnsureInitialized();

            KSEContractRegistrar.TryRegister();

            if (window == null)
                window = new KSEWindow();
        }

        private void OnGUI()
        {
            if (window == null ||
                HighLogic.CurrentGame == null ||
                HighLogic.CurrentGame.Mode != Game.Modes.CAREER)
                return;

            window.Draw();
        }

    }
}
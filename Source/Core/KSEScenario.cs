using KSE.Data;
using KSE.Services;
using UnityEngine;

namespace KSE
{
    [KSPScenario(ScenarioCreationOptions.AddToNewCareerGames,
        GameScenes.SPACECENTER, GameScenes.MISSIONCONTROL, GameScenes.RESEARCH,
        GameScenes.ADMIN, GameScenes.ASTRONAUTCENTER, GameScenes.TRACKSTATION,
        GameScenes.FLIGHT, GameScenes.VAB, GameScenes.SPH)]
    public sealed class KSEScenario : ScenarioModule
    {
        public static KSEScenario Instance { get; private set; }
        public KSESaveData Data { get; private set; }

        public override void OnAwake()
        {
            base.OnAwake();
            Instance = this;
            Data = new KSESaveData();
            Data.EnsureInitialized();
        }

        public override void OnLoad(ConfigNode node)
        {
            base.OnLoad(node);
            if (Data == null) Data = new KSESaveData();
            Data.Load(node);
        }

        public override void OnSave(ConfigNode node)
        {
            base.OnSave(node);
            if (Data == null) Data = new KSESaveData();
            Data.EnsureInitialized();
            Data.Save(node);
        }

        public void Update()
        {
            if (Data == null || HighLogic.CurrentGame == null ||
                HighLogic.CurrentGame.Mode != Game.Modes.CAREER)
                return;

            Data.EnsureInitialized();

            // Reapply periodically even after the save flag is set. This repairs
            // careers created with earlier KSE builds where the flag could be true
            // while R&D or the VAB part list was still incomplete.
            if (Data.StarterPackageAccepted && Time.frameCount % 300 == 0)
                KSECareerSetupService.TryUnlockStarterTechnology(Data);

            KSEReputationService.Tick(Data, Planetarium.GetUniversalTime());
            MarketService.TickServices(Data, Planetarium.GetUniversalTime());

            if (Time.frameCount % 60 == 0 &&
                (HighLogic.LoadedSceneIsFlight || HighLogic.LoadedScene == GameScenes.TRACKSTATION))
                FleetService.Refresh(Data, Planetarium.GetUniversalTime());
        }

        public void EnsureInitialized()
        {
            if (Data == null) Data = new KSESaveData();
            Data.EnsureInitialized();
        }

        public void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
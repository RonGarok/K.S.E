using KSE.Data;

namespace KSE
{
    [KSPScenario(ScenarioCreationOptions.AddToNewCareerGames, GameScenes.SPACECENTER, GameScenes.FLIGHT)]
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

        public void EnsureInitialized()
        {
            if (Data == null) Data = new KSESaveData();
            Data.EnsureInitialized();
        }

        public override void OnDestroy()
        {
            if (Instance == this) Instance = null;
            base.OnDestroy();
        }
    }
}

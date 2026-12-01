using UnityEngine;

namespace KSE
{
    [KSPAddon(KSPAddon.Startup.EveryScene, false)]
    public sealed class KSEBootstrap : MonoBehaviour
    {
        private KSEWindow window;

        private void Update()
        {
            if (HighLogic.CurrentGame == null ||
                HighLogic.CurrentGame.Mode != Game.Modes.CAREER)
                return;

            if (KSEScenario.Instance != null)
                KSEScenario.Instance.EnsureInitialized();

            KSEContractRegistrar.TryRegister();

            if (HighLogic.LoadedScene == GameScenes.SPACECENTER ||
                HighLogic.LoadedScene == GameScenes.TRACKSTATION ||
                HighLogic.LoadedSceneIsFlight)
            {
                if (window == null)
                    window = new KSEWindow();
            }
        }

        private void OnGUI()
        {
            if (window == null ||
                HighLogic.CurrentGame == null ||
                HighLogic.CurrentGame.Mode != Game.Modes.CAREER)
                return;

            window.Draw();
        }

        private void OnDestroy()
        {
            window = null;
        }
    }
}
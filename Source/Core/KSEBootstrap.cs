using UnityEngine;

namespace KSE
{
    [KSPAddon(KSPAddon.Startup.EveryScene, false)]
    public sealed class KSEBootstrap : MonoBehaviour
    {
        private KSEWindow window;

        private void Update()
        {
            if (HighLogic.CurrentGame != null &&
                HighLogic.CurrentGame.Mode == Game.Modes.CAREER)
            {
                KSEContractRegistrar.TryRegister();
            }

            if (HighLogic.LoadedSceneIsFlight ||
                HighLogic.LoadedScene == GameScenes.SPACECENTER ||
                HighLogic.LoadedScene == GameScenes.TRACKSTATION)
            {
                if (window == null) window = new KSEWindow();
            }
            else
            {
                window = null;
            }
        }

        private void OnGUI()
        {
            if (window == null || HighLogic.CurrentGame == null ||
                HighLogic.CurrentGame.Mode != Game.Modes.CAREER)
                return;

            window.Draw();
        }
    }
}
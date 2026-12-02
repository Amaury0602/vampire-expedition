using UnityEngine;

namespace SpinHero
{
    public class SpinLevel : MonoBehaviour
    {
        [field: SerializeField] public Map Map { get; private set; }
        [field: SerializeField] public Fog Fog { get; private set; }
        [field: SerializeField] public Spinner Spinner { get; private set; }
        [field: SerializeField] public SpinnerLauncher Launcher { get; private set; }

        public void Init()
        {
            Map.Init();
            Spinner.Init();

            if (Fog != null)
            {
                Fog.Init();
            }

            Launcher.Init();
        }
    }
}

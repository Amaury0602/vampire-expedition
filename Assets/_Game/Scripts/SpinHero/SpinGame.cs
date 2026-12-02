using UnityEngine;

namespace SpinHero
{
    public static class SpinGame
    {
        public static SpinLevel Level { get; private set; }

        public static bool IsInitialized { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Level = null;
            IsInitialized = false;
        }

        public static void Init()
        {
            Level = Object.FindAnyObjectByType<SpinLevel>();

            if (Level == null)
            {
                Debug.LogError("[SpinGame] Init : no SpinLevel found in loaded scenes.");
                IsInitialized = false;
                return;
            }

            Level.Init();
            IsInitialized = true;
        }
    }
}

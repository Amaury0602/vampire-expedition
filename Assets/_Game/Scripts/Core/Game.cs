using Economy;
using UnityEngine;
using Worlds;

namespace Core
{
    public static class Game
    {
        public static Level Level { get; private set; }

        public static World World { get; private set; }

        public static PlayerInput Input { get; private set; }

        public static EconomyService Economy { get; private set; }

        public static bool IsInitialized { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            if (Input != null)
            {
                Input.Disable();
                Input = null;
            }

            Level = null;
            World = null;
            Economy = null;
            IsInitialized = false;
        }

        public static void InitInput()
        {
            if (Input != null)
            {
                return;
            }

            Input = new PlayerInput();
            Input.Enable();
            Application.quitting += DisposeInput;
        }

        private static void DisposeInput()
        {
            Application.quitting -= DisposeInput;

            if (Input == null)
            {
                return;
            }

            Input.Disable();
            Input.Dispose();
            Input = null;
        }

        public static void InitEconomy(EconomySettings settings)
        {
            if (Economy != null)
            {
                return;
            }

            if (settings == null || settings.Save == null)
            {
                Debug.LogError("[Game] InitEconomy : missing EconomySettings or CurrencySave.");
                return;
            }

            Economy = new EconomyService(settings);
        }

        public static void Init()
        {
            Level = Object.FindAnyObjectByType<Level>();

            if (Level == null)
            {
                Debug.LogError("[Game] Init : no Level found in loaded scenes.");
                IsInitialized = false;
                return;
            }

            Level.Init();
            IsInitialized = true;
        }

        public static void InitWorld(WorldSettings settings, PlayerRosterSettings roster)
        {
            if (settings == null || roster == null)
            {
                Debug.LogError("[Game] InitWorld : missing WorldSettings or PlayerRosterSettings.");
                World = null;
                return;
            }

            World = new World(settings, roster);
        }
    }
}

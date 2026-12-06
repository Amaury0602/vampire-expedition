using Sequences;
using UnityEngine;

namespace TunnelDigger
{
    public static class DiggerGame
    {
        public static DiggerLevel Level { get; private set; }

        public static bool IsInitialized { get; private set; }

        public static UpgradeState Upgrades { get; private set; }

        public static PlayerInput Input { get; private set; }

        private static Sequence _runSequence;
        private static bool _isStartingRun;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            DisposeInput();
            Level = null;
            IsInitialized = false;
            Upgrades = null;
            _runSequence = null;
            _isStartingRun = false;
        }

        public static void Init()
        {
            Level = Object.FindAnyObjectByType<DiggerLevel>();

            if (Level == null)
            {
                Debug.LogError("[DiggerGame] Init : no DiggerLevel found in loaded scenes.");
                IsInitialized = false;
                return;
            }

            InitInput();
            Upgrades = new UpgradeState();
            Level.Init();
            IsInitialized = true;
        }

        private static void InitInput()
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

        public static void StartRunLoop()
        {
            if (!IsInitialized)
            {
                return;
            }

            StartNextRun();
        }

        private static void StartNextRun()
        {
            if (_runSequence != null)
            {
                _runSequence.Completed -= OnRunCompleted;
            }

            _runSequence = DiggerSequenceProvider.RunSequence();
            _runSequence.Completed += OnRunCompleted;
            _isStartingRun = true;
            _runSequence.Start();
            _isStartingRun = false;
        }

        private static void OnRunCompleted()
        {
            if (Level == null)
            {
                return;
            }

            if (_isStartingRun)
            {
                Debug.LogWarning("[DiggerGame] Run sequence completed synchronously : run loop stopped.");
                return;
            }

            StartNextRun();
        }
    }
}

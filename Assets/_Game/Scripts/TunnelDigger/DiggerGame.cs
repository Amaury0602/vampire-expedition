using Sequences;
using UnityEngine;

namespace TunnelDigger
{
    public static class DiggerGame
    {
        public static DiggerLevel Level { get; private set; }

        public static bool IsInitialized { get; private set; }

        public static UpgradeState Upgrades { get; private set; }

        public static float BestDistance { get; private set; }

        private static Sequence _runSequence;
        private static bool _isStartingRun;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Level = null;
            IsInitialized = false;
            Upgrades = null;
            BestDistance = 0f;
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

            Upgrades = new UpgradeState();
            Level.Init();
            IsInitialized = true;
        }

        public static void StartRunLoop()
        {
            if (!IsInitialized)
            {
                return;
            }

            StartNextRun();
        }

        public static void RegisterDistance(float distance)
        {
            if (distance > BestDistance)
            {
                BestDistance = distance;
            }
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

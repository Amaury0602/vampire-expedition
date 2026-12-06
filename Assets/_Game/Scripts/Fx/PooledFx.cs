using Pooling;
using UnityEngine;

namespace Fx
{
    [RequireComponent(typeof(ParticleSystem))]
    public class PooledFx : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public FxId Id { get; private set; }
        [field: SerializeField] public int Prewarm { get; private set; } = 10;

        private ParticleSystem _particles;
        private bool _playing;

        private void Awake()
        {
            _particles = GetComponent<ParticleSystem>();
            ParticleSystem.MainModule main = _particles.main;
            main.stopAction = ParticleSystemStopAction.Callback;
        }

        public void Play()
        {
            _playing = true;
            _particles.Clear(true);
            _particles.Play(true);
        }

        public void Emit()
        {
            if (!_particles.isEmitting)
            {
                _particles.Play(true);
            }
        }

        public void Stop(bool clear)
        {
            if (clear)
            {
                _particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                return;
            }

            if (_particles.isEmitting)
            {
                _particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        public void OnGet()
        {
        }

        public void OnRelease()
        {
            _playing = false;
            _particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void OnParticleSystemStopped()
        {
            if (!_playing)
            {
                return;
            }

            _playing = false;
            this.Release();
        }
    }
}

using Core;
using Economy;
using Pooling;
using UnityEngine;

namespace Pinball
{
    public class PinballTable : MonoBehaviour
    {
        [SerializeField] private LayerMask _simulationMask;
        [SerializeField] private BuyBallButton _buyButton;
        [SerializeField] private Rigidbody2D _ballPrefab;
        [SerializeField] private Transform _ballSpawn;
        [SerializeField] private Price _ballPrice;

        public bool IsActive { get; private set; }

        private PinballBaseElement[] _elements = new PinballBaseElement[0];

        public void Init()
        {
            _elements = GetComponentsInChildren<PinballBaseElement>(true);

            if (_buyButton != null)
            {
                _buyButton.Pressed -= OnBuyPressed;
                _buyButton.Pressed += OnBuyPressed;
            }

            Close();
        }

        public void Open()
        {
            IsActive = true;

            for (int i = 0; i < _elements.Length; i++)
            {
                _elements[i].ResetTriggers();
            }

            Physics2D.simulationLayers = _simulationMask;
            Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
        }

        public void Close()
        {
            IsActive = false;
            Physics2D.simulationMode = SimulationMode2D.Script;
            Physics2D.simulationLayers = Physics2D.AllLayers;
        }

        private void OnDestroy()
        {
            if (_buyButton != null)
            {
                _buyButton.Pressed -= OnBuyPressed;
            }

            Physics2D.simulationLayers = Physics2D.AllLayers;
        }

        private void OnBuyPressed()
        {
            if (!IsActive)
            {
                return;
            }

            if (Game.Economy == null)
            {
                Debug.LogError("[PinballTable] Game.Economy not initialized.", this);
                return;
            }

            if (!Game.Economy.PlayerAccount.TrySpend(_ballPrice))
            {
                return;
            }

            SpawnBall();
        }

        private void SpawnBall()
        {
            Rigidbody2D ball = _ballPrefab.Get(_ballSpawn.position, _ballSpawn.rotation);
            ball.linearVelocity = Vector2.zero;
            ball.angularVelocity = 0f;

            TrailRenderer trail = ball.GetComponentInChildren<TrailRenderer>();
            if (trail != null)
            {
                trail.Clear();
            }
        }
    }
}

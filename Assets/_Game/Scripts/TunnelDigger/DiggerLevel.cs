using System.Collections.Generic;
using Fx;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TunnelDigger
{
    public class DiggerLevel : MonoBehaviour
    {
        [field: Title("Data")]
        [field: SerializeField] public DiggerSettings Settings { get; private set; }
        [field: SerializeField] public List<UpgradeSettings> Upgrades { get; private set; } = new List<UpgradeSettings>();
        [field: Title("Systems")]
        [field: SerializeField] public Tunnel Tunnel { get; private set; }
        [field: SerializeField] public FogOfWar Fog { get; private set; }
        [field: SerializeField] public Digger Digger { get; private set; }
        [field: SerializeField] public Transform DiggerStartPosition { get; private set; }
        [field: SerializeField] public Player Player { get; private set; }
        [field: SerializeField] public Transform PlayerSpawn { get; private set; }
        [field: SerializeField] public CameraManager CameraManager { get; private set; }
        [field: SerializeField] public FxManager FxManager { get; private set; }

        public void Init()
        {
            FxManager.Init();
            Tunnel.Init();
            Fog.Init(Tunnel);
            Digger.Init();
            Player.Init();
            CameraManager.Init();
        }
    }
}

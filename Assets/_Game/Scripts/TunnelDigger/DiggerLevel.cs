using System.Collections.Generic;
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
        [field: SerializeField] public Digger Digger { get; private set; }
        [field: SerializeField] public Transform Home { get; private set; }

        public void Init()
        {
            Tunnel.Init();
            Digger.Init();
        }
    }
}

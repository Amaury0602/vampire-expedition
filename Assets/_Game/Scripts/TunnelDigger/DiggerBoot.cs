using Economy;
using Menus;
using UnityEngine;

namespace TunnelDigger
{
    public class DiggerBoot : MonoBehaviour
    {
        [SerializeField] private MenuDatabase _menuDatabase;
        [SerializeField] private Transform _menuRoot;
        [SerializeField] private int _gameSceneBuildIndex = 3;
        [SerializeField] private EconomySettings _economy;

        private void Start()
        {
            DiggerSequenceProvider.BootSequence(_menuDatabase, _menuRoot, _gameSceneBuildIndex, _economy).Start();
        }
    }
}

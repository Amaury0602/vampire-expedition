using Economy;
using Menus;
using UnityEngine;

namespace SpinHero
{
    public class SpinHeroBoot : MonoBehaviour
    {
        [SerializeField] private MenuDatabase _menuDatabase;
        [SerializeField] private Transform _menuRoot;
        [SerializeField] private int _gameSceneBuildIndex = 2;
        [SerializeField] private EconomySettings _economy;

        private void Start()
        {
            SpinSequenceProvider.BootSequence(_menuDatabase, _menuRoot, _gameSceneBuildIndex, _economy).Start();
        }
    }
}

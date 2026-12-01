using Battle;
using Pinball;
using Skills;
using UnityEngine;

namespace Core
{
    public class Level : MonoBehaviour
    {
        [field: SerializeField] public Battlefield Battlefield { get; private set; }
        [field: SerializeField] public CombatClock Clock { get; private set; }
        [field: SerializeField] public ManaPool Mana { get; private set; }
        [field: SerializeField] public SkillCaster SkillCaster { get; private set; }
        [field: SerializeField] public Deployment Deployment { get; private set; }
        [field: SerializeField] public PinballTable Pinball { get; private set; }

        public void Init()
        {
            Clock.Init();
            Mana.Init();
            SkillCaster.Init();
            Battlefield.Init();

            if (Pinball != null)
            {
                Pinball.Init();
            }
        }
    }
}

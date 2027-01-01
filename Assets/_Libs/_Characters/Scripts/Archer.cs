using UnityEngine;
using Weapons;

namespace Characters
{
    [RequireComponent(typeof(ArcherCombatState))]
    public class Archer : Character
    {
        // [SerializeField] ProjectSO _projectSO;
        [Header("Archer:")]
        public ArcherCombatState archerCombat;
        public ProjectSO ProjectDto;

        protected override void Awake()
        {
            base.Awake();
            archerCombat = GetComponent<ArcherCombatState>();
        }

        protected override void InitStates()
        {
            base.InitStates();
            archerCombat.Init(this);

            CombatState = archerCombat;
        }
    }
}
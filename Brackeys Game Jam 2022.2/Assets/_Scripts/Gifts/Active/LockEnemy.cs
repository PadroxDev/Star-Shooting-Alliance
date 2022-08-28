using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Lock Enemy", menuName = "Gifts/Actives/Lock Enemy")]
    public class LockEnemy : Gift
    {
        public override void Activate(GameObject parent)
        {
            EnemyStats stats = parent.GetComponent<BrainComponent>().Enemy.GetComponent<EnemyStats>();
            stats.MoveSpeed.AddModifier(new StatModifier(-10000, StatModType.Flat, this));
        }

        public override void BeginCooldown(GameObject parent)
        {
            EnemyStats stats = parent.GetComponent<BrainComponent>().Enemy.GetComponent<EnemyStats>();
            stats.MoveSpeed.RemoveAllModifiersFromSource(this);
        }
    }
}

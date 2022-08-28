using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Midas' Dread", menuName = "Gifts/Actives/Midas' Dread")]
    public class MidasDebuffer : Gift
    {
        public override void Activate(GameObject parent)
        {
            EnemyStats stats = parent.GetComponent<BrainComponent>().Enemy.GetComponent<EnemyStats>();
            stats.AttackDamage.AddModifier(new StatModifier(-0.4f, StatModType.PercentAdd, this));
            stats.AttackRate.AddModifier(new StatModifier(-0.4f, StatModType.PercentAdd, this));
        }

        public override void BeginCooldown(GameObject parent)
        {
            EnemyStats stats = parent.GetComponent<BrainComponent>().Enemy.GetComponent<EnemyStats>();
            stats.AttackDamage.RemoveAllModifiersFromSource(this);
            stats.AttackRate.RemoveAllModifiersFromSource(this);
        }
    }
}

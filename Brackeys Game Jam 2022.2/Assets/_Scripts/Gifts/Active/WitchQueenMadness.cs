using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Witch Queen's Madness", menuName = "Gifts/Actives/Witch Queen's Madness")]
    public class WitchQueenMadness : Gift
    {
        public override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.AttackRate.AddModifier(new StatModifier(0.5f, StatModType.PercentAdd, this));
            stats.ProjectilePerce.AddModifier(new StatModifier(5, StatModType.Flat, this));
            stats.ProjectileBounces.AddModifier(new StatModifier(5, StatModType.Flat, this));
        }

        public override void BeginCooldown(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.AttackRate.RemoveAllModifiersFromSource(this);
            stats.ProjectileBounces.RemoveAllModifiersFromSource(this);
            stats.ProjectilePerce.RemoveAllModifiersFromSource(this);
        }
    }
}

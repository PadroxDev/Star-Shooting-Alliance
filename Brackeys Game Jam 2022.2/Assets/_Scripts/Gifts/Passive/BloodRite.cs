using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "BloodRite", menuName = "Gifts/Actives/Vlad's Blood Rite")]
    public class BloodRite : Gift
    {
        public float AttackDamageBonus = 1.5f;
        public float AttackRateBonus = 2f;

        public override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            if (stats.currentHealth <= 1) return;
            int healthSacrifice = Mathf.RoundToInt(stats.currentHealth / 2f);
            stats.TakeDamage(healthSacrifice);
            stats.AttackDamage.AddModifier(new StatModifier(AttackDamageBonus, StatModType.PercentMult, this));
            stats.AttackRate.AddModifier(new StatModifier(AttackRateBonus, StatModType.PercentMult, this));
        }

        public override void BeginCooldown(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.AttackDamage.RemoveAllModifiersFromSource(this);
            stats.AttackRate.RemoveAllModifiersFromSource(this);
        }
    }
}

using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Benediction", menuName = "Gifts/Passives/Benediction")]
    public class Benediction : PassiveGift
    {
        public float sm_value = 0.3f;
        public StatModType sm_type = StatModType.PercentMult;

        public override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            StatModifier mod = new StatModifier(sm_value, sm_type, this);
            stats.MaxHealth.AddModifier(mod);
            stats.MoveSpeed.AddModifier(mod);
            stats.AttackDamage.AddModifier(mod);
            stats.AttackRate.AddModifier(mod);
            stats.ProjectileLifetime.AddModifier(mod);
            stats.ProjectileSpeed.AddModifier(mod);
            stats.ProjectilePerce.AddModifier(mod);
            stats.ProjectileBounces.AddModifier(mod);
            stats.ProjectileScale.AddModifier(mod);
            stats.GravityResistance.AddModifier(mod);
        }
    }
}

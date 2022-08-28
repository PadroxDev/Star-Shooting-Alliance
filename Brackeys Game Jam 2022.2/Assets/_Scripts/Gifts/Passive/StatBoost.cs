using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    public enum StatType
    {
        MoveSpeed = 0, // Common
        MaxHealth = 1,
        AttackDamage = 100, // Player
        AttackRate = 101,
        ProjectileLifetime = 102,
        ProjectileSpeed = 103,
        ProjectilePerce = 104,
        ProjectileBounces = 105,
        ProjectileScale = 106,
        GravityResistance = 107,
        EnemyRelatedStuff = 200 // Enemy
    }

    [CreateAssetMenu(fileName = "New Stat Boost", menuName = "Gifts/Passives/Stat Boost")]
    public class StatBoost : PassiveGift
    {
        public StatType StatType;
        public float sm_Value;
        public StatModType sm_ModType;

        public override void Activate(GameObject parent)
        {
            StatModifier mod = new StatModifier(sm_Value, sm_ModType, this);
            if ((int)StatType < 100) // CharStats
            {
                CharStats stats = parent.GetComponent<CharStats>();
                switch(StatType)
                {
                    case StatType.MoveSpeed:
                        stats.MoveSpeed.AddModifier(mod);
                        break;
                    case StatType.MaxHealth:
                        stats.MaxHealth.AddModifier(mod);
                        break;
                }
            }
            else if ((int)StatType < 200) // PlayerStats
            {
                PlayerStats stats = parent.GetComponent<PlayerStats>();
                switch(StatType)
                {
                    case StatType.AttackDamage:
                        stats.AttackDamage.AddModifier(mod);
                        break;
                    case StatType.AttackRate:
                        stats.AttackRate.AddModifier(mod);
                        break;
                    case StatType.ProjectileLifetime:
                        stats.ProjectileLifetime.AddModifier(mod);
                        break;
                    case StatType.ProjectileSpeed:
                        stats.ProjectileSpeed.AddModifier(mod);
                        break;
                    case StatType.ProjectilePerce:
                        stats.ProjectilePerce.AddModifier(mod);
                        break;
                    case StatType.ProjectileBounces:
                        stats.ProjectileBounces.AddModifier(mod);
                        break;
                    case StatType.ProjectileScale:
                        stats.ProjectileScale.AddModifier(mod);
                        break;
                    case StatType.GravityResistance:
                        stats.GravityResistance.AddModifier(mod);
                        break;
                }
            }
            else // Enemy Stats
            {
                EnemyStats stats = parent.GetComponent<EnemyStats>();
                switch(StatType)
                {
                    case StatType.EnemyRelatedStuff:
                        stats.MaxHealth.AddModifier(mod);
                        break;
                }
            }
        }
    }
}
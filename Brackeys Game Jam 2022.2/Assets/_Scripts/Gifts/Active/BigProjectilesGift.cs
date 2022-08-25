using Padrox.CharacterStats;
using UnityEngine;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "BigProjectiles", menuName = "Gifts/Actives/Big Projectiles")]
    public class BigProjectilesGift : Gift
    {
        public float sm_Value = 2f;
        public StatModType sm_ModType = StatModType.Flat;

        public override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.ProjectileScale.AddModifier(new StatModifier(sm_Value, sm_ModType, this));
        }

        public override void BeginCooldown(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.ProjectileScale.RemoveAllModifiersFromSource(this);
        }
    }
}

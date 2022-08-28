using Padrox.CharacterStats;
using UnityEngine;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Healing Spell Percent", menuName = "Gifts/Actives/Healing Spell Percent")]
    public class HealingSpellPercent : Gift
    {
        public float healAmount = 0.3f;

        public override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.Heal(Mathf.RoundToInt(stats.MaxHealth.Value * healAmount));
        }
    }
}

using Padrox.CharacterStats;
using UnityEngine;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Healing Spell", menuName = "Gifts/Actives/Healing Spell")]
    public class HealingSpell : Gift
    {
        public int healAmount = 200;

        public override void Activate(GameObject parent)
        {
            parent.GetComponent<PlayerStats>().Heal(healAmount);
        }
    }
}

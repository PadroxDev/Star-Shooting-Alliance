using UnityEngine;
using Padrox.CharacterStats;
using System.Collections;
using System.Threading.Tasks;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Heal Over Duration", menuName = "Gifts/Actives/Heal Over Duration")]
    public class HealOverDuration : Gift
    {
        public float healAmount = 0.5f;
        public float duration = 3;

        public override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            Heal(stats, Mathf.RoundToInt(stats.MaxHealth.Value * healAmount), duration);
        }

        private async void Heal(PlayerStats stats, int toHeal, float duration)
        {
            int healed = 0;
            do
            {
                int heal = Mathf.RoundToInt(toHeal / (duration * 100));
                stats.Heal(heal);
                healed += heal;
                await Task.Delay(10);
            } while (healed < toHeal);
        }
    }
}

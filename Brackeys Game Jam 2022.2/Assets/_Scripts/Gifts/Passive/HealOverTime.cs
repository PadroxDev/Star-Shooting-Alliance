using System.Threading.Tasks;
using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Heal Over Time", menuName = "Gifts/Passives/Heal Over Time")]
    public class HealOverTime : PassiveGift
    {
        [Tooltip("In % of max health"), SerializeField]
        private float healAmount;

        public async override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            int healing = Mathf.RoundToInt(stats.MaxHealth.Value * healAmount);

            while (FightManager.Instance != null && FightManager.Instance.GameRunning)
            {
                stats.Heal(healing);
                await Task.Delay(1000);
            }
        }
    }
}

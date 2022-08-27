using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "MidasTouch", menuName = "Gifts/Passives/Midas'Touch")]
    public class MidasTouch : PassiveGift
    {
        public float GoldBoost = 0.5f;

        public override void Activate(GameObject parent)
        {
            PlayerData.Instance.IncomeMultiplicator.AddModifier(new StatModifier(GoldBoost, StatModType.PercentAdd, this));
        }

        public override void Deactivate(GameObject parent)
        {
            PlayerData.Instance.IncomeMultiplicator.RemoveAllModifiersFromSource(this);
        }
    }
}

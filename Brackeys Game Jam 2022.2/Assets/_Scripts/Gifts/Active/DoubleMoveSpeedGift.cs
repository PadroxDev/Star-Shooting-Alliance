using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "SpeedBoostGift", menuName = "Gifts/Actives/Speed Boost")]
    public class DoubleMoveSpeedGift : Gift
    {
        public float sm_Value = 2f;
        public StatModType sm_ModType = StatModType.Flat;

        public override void Activate(GameObject parent)
        {
            CharStats stats = parent.GetComponent<CharStats>();
            stats.MoveSpeed.AddModifier(new StatModifier(sm_Value, sm_ModType, this));
        }

        public override void BeginCooldown(GameObject parent)
        {
            CharStats stats = parent.GetComponent<CharStats>();
            stats.MoveSpeed.RemoveAllModifiersFromSource(this);
        }
    }
}

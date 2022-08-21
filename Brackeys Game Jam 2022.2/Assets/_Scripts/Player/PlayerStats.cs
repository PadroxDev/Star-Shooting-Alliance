using UnityEngine;

namespace Padrox.CharacterStats
{
    public class PlayerStats : CharStats
    {
        public CharacterStat AttackDamage;
        public CharacterStat AttackSpeed;
        public CharacterStat GravityResistance;

        public override void Die()
        {
            base.Die();
            Debug.Log("Game Over");
            Destroy(gameObject);
        }
    }
}

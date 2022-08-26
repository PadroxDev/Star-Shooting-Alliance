using UnityEngine;

namespace Padrox.CharacterStats
{
    public class PlayerStats : CharStats
    {
        public CharacterStat AttackDamage;
        public CharacterStat AttackRate;
        public CharacterStat ProjectileLifetime;
        public CharacterStat ProjectileSpeed;
        public CharacterStat ProjectilePerce;
        public CharacterStat ProjectileScale;
        public CharacterStat ProjectileBounces;
        public CharacterStat GravityResistance;

        private HealthBar _healthBar;

        public override void Init(HealthBar healthbar)
        {
            base.Init();
            _healthBar = healthbar;
            _healthBar.UpdateHealthBar(currentHealth, MaxHealth.Value);
            TakeDamage(Mathf.RoundToInt(currentHealth * 0.8f));
        }

        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage);
            _healthBar.UpdateHealthBar(currentHealth, MaxHealth.Value);
        }

        public override void Heal(int heal)
        {
            base.Heal(heal);
            _healthBar.UpdateHealthBar(currentHealth, MaxHealth.Value);
        }

        public override void Die()
        {
            base.Die();
            Debug.Log("Game Over");
            FightManager.Instance.Lost();
            Destroy(gameObject);
        }
    }
}

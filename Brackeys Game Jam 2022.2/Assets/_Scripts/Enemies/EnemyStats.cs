using System.Collections;
using UnityEngine;

namespace Padrox.CharacterStats
{
    public class EnemyStats : CharStats
    {
        public CharacterStat AttackDamage;
        public CharacterStat AttackRate;
        public CharacterStat ProjectileLifetime;
        public CharacterStat ProjectileSpeed;
        public CharacterStat Perce;
        public CharacterStat Scale;
        public CharacterStat Bounces;

        private HealthBar _healthBar;

        public override void Init(HealthBar healthbar)
        {
            base.Init();
            _healthBar = healthbar;
            _healthBar.UpdateHealthBar(currentHealth, MaxHealth.Value);
        }

        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage);
            _healthBar.UpdateHealthBar(currentHealth, MaxHealth.Value);
        }

        public override void Die()
        {
            Debug.Log("The player won!");
            GetComponent<Collider2D>().enabled = false;
            GetComponent<EnemyAI>().enabled = false;
            FightManager.Instance.Win();
        }
    }
}
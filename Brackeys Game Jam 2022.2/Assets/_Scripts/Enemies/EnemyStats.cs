using System.Collections;
using UnityEngine;

namespace Padrox.CharacterStats
{
    public class EnemyStats : CharStats
    {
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
using UnityEngine;
using UnityEngine.InputSystem;

namespace Padrox.CharacterStats
{
    public class CharStats : MonoBehaviour
    {
        public CharacterStat MaxHealth;
        public int currentHealth { get; private set; }

        public CharacterStat MoveSpeed;

        public virtual void Init()
        {
            currentHealth = (int)MaxHealth.Value;
        }

        public virtual void Init(HealthBar healthBar)
        {
            Init();
        }

        public virtual void TakeDamage(int damage)
        {
            currentHealth = Mathf.Clamp(currentHealth - damage, 0, (int)MaxHealth.Value);

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public virtual void Heal(int heal)
        {
            currentHealth = Mathf.Clamp(currentHealth + heal, 0, (int)MaxHealth.Value);
        }

        public virtual void Die()
        {
            // Die in some way
            // This method is meant to be overwritten
            Debug.Log(transform.name + " died");
        }
    }
}
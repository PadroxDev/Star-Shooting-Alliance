using UnityEngine;
using UnityEngine.InputSystem;

namespace Padrox.CharacterStats
{
    public class CharacterStats : MonoBehaviour
    {
        public CharacterStat MaxHealth;
        public int currentHealth { get; private set; }

        public CharacterStat AttackDamage;
        public CharacterStat AttackSpeed;
        public CharacterStat Range;
        public CharacterStat WideAOERange;
        public CharacterStat MoveSpeed;
        public CharacterStat GravityResistance;

        private void Awake()
        {
            MaxHealth.AddModifier(new StatModifier(0.35f, StatModType.PercentMult, this));
            currentHealth = (int)MaxHealth.Value;
        }

        private void Update()
        {
            if (Keyboard.current.tKey.wasPressedThisFrame)
            {
                TakeDamage(10);
            }
        }

        public void TakeDamage(int damage)
        {
            currentHealth = Mathf.Clamp(currentHealth - damage, 0, (int)MaxHealth.Value);
            Debug.Log(transform.name + " takes " + damage + " damage");

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public virtual void Die()
        {
            // Die in some way
            // This method is meant to be overwritten
            Debug.Log(transform.name + " died");
        }
    }
}
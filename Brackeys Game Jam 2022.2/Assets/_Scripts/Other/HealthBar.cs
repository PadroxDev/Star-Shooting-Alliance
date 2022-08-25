using UnityEngine;
using UnityEngine.UI;

namespace Padrox
{
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] private Image _healthbarFill;

        public void UpdateHealthBar(float currentHealth, float maxHealth)
        {
            _healthbarFill.fillAmount = currentHealth / maxHealth;
        }
    }
}

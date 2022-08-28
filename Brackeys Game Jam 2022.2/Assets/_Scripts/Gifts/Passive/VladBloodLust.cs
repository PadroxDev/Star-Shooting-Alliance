using Padrox.CharacterStats;
using UnityEngine;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Vlad's Blood Lust", menuName = "Gifts/Passives/Blood Lust")]
    public class VladBloodLust : PassiveGift
    {
        private PlayerStats _stats;

        public override void Activate(GameObject parent)
        {
            _stats = parent.GetComponent<PlayerStats>();
            PlayerShootProjectiles shooter = parent.GetComponent<PlayerShootProjectiles>();
            shooter.OnShoot += (Transform x) => x.GetComponent<Projectile>().OnHit += LifeSteal;
        }

        private void LifeSteal(Transform projectileTransform, Transform targetTransform)
        {
            Projectile projectile = projectileTransform.GetComponent<Projectile>();

            int healAmount = Mathf.RoundToInt(projectile.Damage * 0.5f);
            _stats.Heal(healAmount);
        }
    }
}
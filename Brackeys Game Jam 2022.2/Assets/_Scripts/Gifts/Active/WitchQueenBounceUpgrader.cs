using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Bounces Updade", menuName = "Gifts/Passives/Witch Queen's Bounces Upgrader")]
    public class WitchQueenBounceUpgrader : PassiveGift
    {
        public override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.ProjectileBounces.AddModifier(new StatModifier(5, StatModType.Flat, this));
            stats.ProjectilePerce.AddModifier(new StatModifier(5, StatModType.Flat, this));
            stats.ProjectileLifetime.AddModifier(new StatModifier(3, StatModType.PercentMult));

            PlayerShootProjectiles shooter = parent.GetComponent<PlayerShootProjectiles>();
            shooter.OnShoot += (Transform projectileTransform) => projectileTransform.GetComponent<Projectile>().OnBounce += OnBounce;
        }

        private void OnBounce(Transform projectileTransform)
        {
            Projectile projectile = projectileTransform.GetComponent<Projectile>();
            projectile.Damage = Mathf.RoundToInt(projectile.Scale * 1.1f);
            projectile.Speed = Mathf.RoundToInt(projectile.Scale * 1.1f);
            projectile.Scale = Mathf.RoundToInt(projectile.Scale * 1.05f);
        }
    }
}

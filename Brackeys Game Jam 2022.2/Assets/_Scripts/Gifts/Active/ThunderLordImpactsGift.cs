using Padrox.CharacterStats;
using UnityEngine;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Thunder Lord Impacts Gift", menuName = "Gifts/Actives/Thunder Lord Impacts")]
    public class ThunderLordImpactsGift : Gift
    {
        [Tooltip("Percent Multiplicator")]
        public float AttackRateBonus = 0.1f;
        [Tooltip("Float")]
        public float AttackDamageBonus = 10;

        [SerializeField] private Transform ThunderImpactPrefab;

        public override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.AttackRate.AddModifier(new StatModifier(AttackRateBonus, StatModType.PercentMult, this));
            stats.AttackDamage.AddModifier(new StatModifier(AttackDamageBonus, StatModType.Flat, this));
            Debug.Log(stats.AttackDamage.Value);

            PlayerShootProjectiles shootComponent = parent.GetComponent<PlayerShootProjectiles>();
            shootComponent.OnShoot += AssignThunderLordCall;
        }

        public override void BeginCooldown(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.AttackRate.RemoveAllModifiersFromSource(this);

            PlayerShootProjectiles shootComponent = parent.GetComponent<PlayerShootProjectiles>();
            shootComponent.OnShoot -= AssignThunderLordCall;
        }

        public void AssignThunderLordCall(Transform projectileTransform)
        {
            Projectile projectileComponent = projectileTransform.GetComponent<Projectile>();
            projectileComponent.OnHit += ThunderLordImpact;
        }

        public void ThunderLordImpact(Transform projectile, Transform enemyHit)
        {
            Instantiate(ThunderImpactPrefab, projectile.position, Quaternion.identity, projectile.transform);
        }
    }
}

using Padrox.CharacterStats;
using System.Threading.Tasks;
using UnityEngine;

namespace Padrox.Gifts
{
    [CreateAssetMenu(fileName = "Gaia Earth Enchantment", menuName = "Gifts/Actives/Gaia's Earth Enchantment")]
    public class GaiaEarthEnchantment : Gift
    {
        public float sm_ProjectileScaleBonus = 2f;
        public StatModType sm_ScaleType = StatModType.PercentMult;
        public float sm_SlowAmount = -.5f;
        public StatModType sm_SlowType = StatModType.PercentAdd;
        public float SlowDuration = 5f;

        [SerializeField] private Transform _gaiaBenedictionPrefab;

        public override void Activate(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.ProjectileScale.AddModifier(new StatModifier(sm_ProjectileScaleBonus, sm_ScaleType, this));

            PlayerShootProjectiles shootComponent = parent.GetComponent<PlayerShootProjectiles>();
            shootComponent.OnShoot += AssignOnHit;
        }

        public override void BeginCooldown(GameObject parent)
        {
            PlayerStats stats = parent.GetComponent<PlayerStats>();
            stats.ProjectileScale.RemoveAllModifiersFromSource(this);

            PlayerShootProjectiles shootComponent = parent.GetComponent<PlayerShootProjectiles>();
            shootComponent.OnShoot -= AssignOnHit;
        }

        public void AssignOnHit(Transform projectileTransform)
        {
            Projectile projectileComponent = projectileTransform.GetComponent<Projectile>();
            projectileComponent.OnHit += GaiaBenediction;
        }

        public async void GaiaBenediction(Transform projectile, Transform enemyHit)
        {
            Instantiate(_gaiaBenedictionPrefab, projectile.position, Quaternion.identity, projectile);

            EnemyStats stats = enemyHit.GetComponent<EnemyStats>();
            stats.MoveSpeed.AddModifier(new StatModifier(sm_SlowAmount, sm_SlowType, this));
            await Task.Delay((int)(SlowDuration * 1000));
            stats.MoveSpeed.RemoveAllModifiersFromSource(this);
        }
    }
}

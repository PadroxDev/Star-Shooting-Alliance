using UnityEngine;
using UnityEngine.InputSystem;
using Padrox.CharacterStats;
using System;

namespace Padrox
{
    public class PlayerShootProjectiles : MonoBehaviour
    {
        [SerializeField]
        private Transform _projectilePrefab;
        [SerializeField]
        private float _distanceWithBody = 0.5f;

        private float nextAttackTime = 0f;

        private PlayerStats _stats;

        public Action<Transform> OnShoot;

        private void Awake()
        {
            _stats = GetComponent<PlayerStats>();
        }

        public void Shoot(InputAction.CallbackContext ctx)
        {
            if (!ctx.performed) return;

            if (Time.time < nextAttackTime) return;
            nextAttackTime = Time.time + 1 / _stats.AttackRate.Value;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector3 mouseWorldPoint = Helpers.Camera.ScreenToWorldPoint(mousePos);
            Vector3 shootDir = (mouseWorldPoint - transform.position).normalized;
            Vector3 shootPoint = transform.position + shootDir * _distanceWithBody;

            Transform bulletTransform = Instantiate(_projectilePrefab, shootPoint, Quaternion.identity);
            bulletTransform.GetComponent<Projectile>().Setup(shootDir, (int)_stats.AttackDamage.Value,
                _stats.ProjectileSpeed.Value, (int)_stats.ProjectilePerce.Value, _stats.ProjectileScale.Value,
                (int)_stats.ProjectileBounces.Value);
            OnShoot?.Invoke(bulletTransform);
            Destroy(bulletTransform.gameObject, _stats.ProjectileLifetime.Value);
        }
    }
}

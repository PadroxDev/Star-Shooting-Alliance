using UnityEngine;
using UnityEngine.InputSystem;
using Padrox.CharacterStats;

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

        private void Awake()
        {
            _stats = GetComponent<PlayerStats>();
        }

        public void Shoot(InputAction.CallbackContext ctx)
        {
            if (!ctx.performed) return;

            if (Time.time < nextAttackTime) return;
            nextAttackTime = Time.time + 1 / _stats.AttackRate.Value;

            Vector3 mousePos = Mouse.current.position.ReadValue();
            Vector3 shootPoint = transform.position + (mousePos - transform.position).normalized * _distanceWithBody;
            Vector3 shootDir = (mousePos - shootPoint).normalized;

            Transform bulletTransform = Instantiate(_projectilePrefab, shootPoint, Quaternion.identity);

            bulletTransform.GetComponent<Projectile>().Setup(shootDir, _stats.ProjectileSpeed.Value);
            Destroy(bulletTransform.gameObject, _stats.ProjectileLifetime.Value);
        }
    }
}

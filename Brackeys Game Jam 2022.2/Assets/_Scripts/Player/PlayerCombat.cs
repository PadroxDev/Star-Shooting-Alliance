using UnityEngine;
using UnityEngine.InputSystem;
using Padrox.CharacterStats;

namespace Padrox
{
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField]
        private float _distanceFromBody;
        [SerializeField]
        private Projectile _projectilePrefab;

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

            Vector2 direction = (Mouse.current.position.ReadValue() - (Vector2)transform.position).normalized;

            Projectile spawned = Instantiate(_projectilePrefab, transform.position + (Vector3)direction * _distanceFromBody, Quaternion.identity);
            Debug.Log(spawned.gameObject.transform.name);
            spawned.Init(direction, _stats.ProjectileSpeed.Value);
            //Destroy(spawned, _stats.ProjectileLifetime.Value);
        }
    }
}

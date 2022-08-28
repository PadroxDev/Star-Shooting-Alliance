using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox
{
    public class EnemyAI : MonoBehaviour
    {
        [SerializeField] private Transform _projectilePrefab;

        public float TargetDistance = 30;
        public float RetreatDistance = 20f;

        public float SideWaysSpeed = 3f;
        public float SideWaysAmplitude = 1f;

        public LayerMask WhatIsBorder;
        public float RaycastRange = 1f;

        public LayerMask WhatIsPlayer;
        public float ShootingRange = 10f;

        public Transform Target { get; private set; }

        public Vector2 Direction { get; private set; }

        private float nextAttackTime;

        private ControllerComponent _controller;
        private EnemyStats _stats;

        void Awake()
        {
            _controller = GetComponent<ControllerComponent>();
            _stats = GetComponent<EnemyStats>();
        }

        private void Update()
        {
            Shoot();
        }

        private void FixedUpdate()
        {
            Move();
        }

        private void Move()
        {
            if (Target == null) return;
            Direction = Target.position - transform.position;
            float magnitude = Direction.magnitude;
            if (magnitude > TargetDistance)
            {
                _controller.MoveTo(Direction); // Move Towards Player
            }
            else if (magnitude < RetreatDistance)
            {
                _controller.MoveTo(-Direction); // Retreat
            }
            else
            {
                Direction *= Mathf.Sin(Time.time * SideWaysSpeed) * SideWaysAmplitude;
                _controller.MoveTo(Direction);
            }

            RaycastHit2D[] results = new RaycastHit2D[1];
            int hit = Physics2D.RaycastNonAlloc(transform.position, Direction.normalized, results,
                RaycastRange, WhatIsBorder);
            if (hit > 0)
            {
                _controller.MoveTo(results[0].normal);
            }
        }

        private void Shoot()
        {
            if (Target == null) return;
            Vector2 direction = Target.position - transform.position;
            float magnitude = Vector2.Distance(transform.position, Target.position);
            if (magnitude > ShootingRange) return;

            if (Time.time < nextAttackTime) return;
            nextAttackTime = Time.time + 1 / _stats.AttackRate.Value;

            RaycastHit2D[] results = new RaycastHit2D[1];
            int hit = Physics2D.RaycastNonAlloc(transform.position, direction.normalized, results, ShootingRange,
                WhatIsPlayer);
            if (hit <= 0 || results[0].collider.tag == "Border") return;

            Vector3 shootPoint = transform.position + (Vector3)direction.normalized * 0.5f;
            Transform projectileTransform = Instantiate(_projectilePrefab, shootPoint, Quaternion.identity);
            projectileTransform.GetComponent<EnemyProjectile>().Setup(
                direction.normalized, _stats.AttackDamage.Value, _stats.ProjectileSpeed.Value,
                _stats.Perce.Value, _stats.Scale.Value, _stats.Bounces.Value);
            Destroy(projectileTransform.gameObject, _stats.ProjectileLifetime.Value);
        }

        public void SetTarget(Transform target)
        {
            Target = target;
        }
    }
}

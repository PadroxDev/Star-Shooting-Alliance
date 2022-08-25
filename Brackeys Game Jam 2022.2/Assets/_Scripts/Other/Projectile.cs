using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Padrox.CharacterStats;
using UnityEngine;

namespace Padrox
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField]
        private LayerMask whatIsBorder;

        public Vector3 ShootDir { get; private set; }
        public int Damage { get; private set; }
        public float Speed { get; private set; }
        public int Perce { get; private set; }
        public float Scale { get; private set; }
        public int Bounces { get; private set; }

        public Action<Transform, Transform> OnHit;

        public List<Collider2D> TargetsHit { get; private set; }

        Rigidbody2D rb;

        public void Setup(Vector3 shootDir, int damage, float speed, int perce, float scale, int bounces)
        {
            rb = GetComponent<Rigidbody2D>();

            Damage = damage;
            Speed = speed;
            Perce = perce;
            Scale = scale;
            Bounces = bounces;

            SetDirection(shootDir);
            transform.localScale = new Vector3(1 * scale, 1 * scale, 1);

            TargetsHit = new List<Collider2D>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            Debug.Log("Collision: " + collision.collider.name);
            
        }

        private async void OnTriggerEnter2D(Collider2D collider)
        {
            if (collider.tag == "Border")
            {
                if (Bounces > 0)
                    Bounce(collider);
                else
                    Destroy(gameObject);
                return;
            }

            EnemyStats enemyStats = collider.GetComponent<EnemyStats>();
            if (enemyStats == null || TargetsHit.Contains(collider)) return;
            OnHit?.Invoke(transform, collider.transform);
            enemyStats.TakeDamage(Damage);
            Perce--;
            if (Perce < 0) Destroy(gameObject);
            else
            {
                TargetsHit.Add(collider);
                await Task.Delay(1000);
                TargetsHit.Remove(collider);
            }
        }

        private void SetDirection(Vector2 direction)
        {
            ShootDir = direction;
            rb.velocity = (ShootDir * Speed);
            transform.eulerAngles = new Vector3(0, 0, Helpers.GetAngleFromVectorFloat(ShootDir));
        }

        private void Bounce(Collider2D collider)
        {
            Bounces--;
            Vector3 colliderPoint = collider.ClosestPoint(transform.position);
            Vector3 direction = colliderPoint - transform.position;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, direction.magnitude, whatIsBorder);
            if (!hit) Destroy(gameObject);
            Vector3 reflectDir = Vector3.Reflect(transform.right, hit.normal);
            Debug.DrawLine(transform.position, transform.position + reflectDir * 3f, Color.red, 3f);
            SetDirection(reflectDir.normalized);
        }
    }
}

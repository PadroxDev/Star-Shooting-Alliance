using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox
{
    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private LayerMask whatIsBorder;

        public Vector2 Direction { get; private set; }
        public int Damage { get; private set; }
        public float Speed { get; private set; }
        public int Perce { get; private set; }
        public float Scale { get; private set; }
        public int Bounces { get; private set; }

        Rigidbody2D _rb;
        bool _targetHit = false;

        public void Setup(Vector2 direction, float damage, float speed, float perce, float scale, float bounces)
        {
            _rb = GetComponent<Rigidbody2D>();

            Damage = Mathf.RoundToInt(damage);
            Speed = speed;
            Perce = Mathf.RoundToInt(perce);
            Scale = scale;
            Bounces = Mathf.RoundToInt(bounces);

            SetDirection(direction);
            transform.localScale = new Vector3(1 * scale, 1 * scale, 1);
        }

        private void SetDirection(Vector2 direction)
        {
            Direction = direction;
            _rb.velocity = (direction * Speed);
            transform.eulerAngles = new Vector3(0, 0, Helpers.GetAngleFromVectorFloat(direction));
        }

        private void Bounce(Collider2D collider)
        {
            Bounces--;
            Vector3 colliderPoint = collider.ClosestPoint(transform.position);
            Vector3 direction = colliderPoint - transform.position;
            RaycastHit2D hit = Physics2D.Raycast(transform.position,
                direction.normalized, whatIsBorder);
            if (!hit)
            {
                Destroy(gameObject);
                return;
            }
            Vector3 reflectDir = Vector3.Reflect(transform.right, hit.normal);
            SetDirection(reflectDir.normalized);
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

            PlayerStats playerStats = collider.GetComponent<PlayerStats>();
            if (playerStats == null || _targetHit) return;
            playerStats.TakeDamage(Damage);
            Perce--;
            if (Perce < 0) Destroy(gameObject);
            else
            {
                _targetHit = true;
                await Task.Delay(1000);
                _targetHit = false;
            }
        }


    }
}
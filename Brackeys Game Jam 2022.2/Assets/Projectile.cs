using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Padrox
{
    public class Projectile : MonoBehaviour
    {
        public float Speed { get; private set; }
        public Vector2 Direction { get; private set; }

        Rigidbody2D _rb;
        bool initialized;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public void Init(Vector2 direction, float speed)
        {
            Direction = direction;
            Speed = speed;
            initialized = true;
        }

        void FixedUpdate()
        {
            if (!initialized) return;
            Move();
        }

        private void Move()
        {
            _rb.AddForce(_rb.position + Direction * Speed, ForceMode2D.Force);
            Quaternion toRotation = Quaternion.LookRotation(Vector3.forward, -Direction);
            transform.rotation = toRotation;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            
            if (collision.collider.tag == "Border")
            {
                Destroy(gameObject);
                //    ContactPoint2D contactPoint = collision.GetContact(0);
                //    transform.position = -contactPoint.point;
            }
        }
    }
}

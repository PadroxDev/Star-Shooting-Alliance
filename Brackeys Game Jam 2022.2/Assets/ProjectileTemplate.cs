using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Padrox
{
    public class ProjectileTemplate : MonoBehaviour
    {
        public float Speed;

        Vector2 Direction;

        Rigidbody2D _rb;

        void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            Direction = (Vector2.right + Vector2.up * 0.5f).normalized;
        }

        void FixedUpdate()
        {
            Move();
        }

        private void Move()
        {
            _rb.MovePosition(_rb.position + Direction * Speed * Time.fixedDeltaTime);
            Quaternion toRotation = Quaternion.LookRotation(Vector3.forward, -Direction);
            transform.rotation = toRotation;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.tag == "Border")
            {
                ContactPoint2D contactPoint = collision.GetContact(0);
                transform.position = -contactPoint.point;
            }
        }
    }
}

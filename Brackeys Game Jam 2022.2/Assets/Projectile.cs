using UnityEngine;

namespace Padrox
{
    public class Projectile : MonoBehaviour
    {
        public Vector3 ShootDir { get; private set; }
        public float Speed { get; private set; }

        public void Setup(Vector3 shootDir, float speed)
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            ShootDir = shootDir;
            Speed = speed;

            rb.AddForce(shootDir * speed, ForceMode2D.Impulse);
            transform.eulerAngles = new Vector3(0, 0, Helpers.GetAngleFromVectorFloat(shootDir));
        }

        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (collider.tag == "Border")
            {
                Destroy(gameObject);
            }
        }
    }
}

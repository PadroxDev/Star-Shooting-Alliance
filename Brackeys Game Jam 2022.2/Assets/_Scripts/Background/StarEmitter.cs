using System.Collections.Generic;
using UnityEngine;

namespace Padrox
{
    public class StarEmitter : MonoBehaviour
    {
        [SerializeField] GameObject _staticStarPrefab;
        [Header("Star Count:"), SerializeField]
        private int minStars = 50;
        [SerializeField]
        private int maxStars = 100;
        [SerializeField]
        private float shiningStarRate = 0.03f;

        [Header("Bounds:"), SerializeField]
        private Collider2D _colliderBounds;
        private Bounds _bounds;

        [Header("Stars Types:")]
        public List<Sprite> StaticStars = new List<Sprite>();
        public List<GameObject> ShiningStars = new List<GameObject>();

        void Start()
        {
            _bounds = _colliderBounds.bounds;

            int nStars = Random.Range(minStars, maxStars);
            for (int i = 0; i < nStars; i++)
            {
                var spawned = Instantiate(_staticStarPrefab, GetRandomPosInBounds(), Quaternion.identity, transform);
                spawned.GetComponent<SpriteRenderer>().sprite = StaticStars[Random.Range(0, StaticStars.Count)];
            }
        }

        private void FixedUpdate()
        {
            float random = Random.Range(0.0f, 1.0f);
            if (random <= shiningStarRate)
            {
                SpawnShiningStar();
            }
        }

        private Vector3 GetRandomPosInBounds()
        {
            Vector3 pos = new Vector3(
                    Random.Range(_bounds.min.x, _bounds.max.x),
                    Random.Range(_bounds.min.y, _bounds.max.y),
                    0
                );
            return pos;
        }

        private void SpawnShiningStar()
        {
            var spawned = Instantiate(ShiningStars[Random.Range(0, ShiningStars.Count)], GetRandomPosInBounds(), Quaternion.identity, transform);
            spawned.transform.localScale *= Random.Range(1f, 2f);
            Destroy(spawned, 4);
        }
    }
}

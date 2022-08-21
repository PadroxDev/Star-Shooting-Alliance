using UnityEngine;
using UnityEngine.InputSystem;

namespace Padrox
{
    public class Interactor : MonoBehaviour
    {
        [SerializeField] private Transform _interactPoint;
        [SerializeField] private float _interactPointRadius = 0.5f;
        [SerializeField] private LayerMask _interactableMask;

        private readonly Collider2D[] _colliders = new Collider2D[3];
        private int _numFound;

        private void Update()
        {
            _numFound = Physics2D.OverlapCircleNonAlloc(_interactPoint.position, _interactPointRadius, _colliders,
                _interactableMask);

            if (_numFound <= 0) return;

            // Gets any Component inluding IInteractable interface
            var interactable = _colliders[0].GetComponent<IInteractable>();

            if (interactable != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                interactable.Interact(this);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (_interactPoint == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(_interactPoint.position, _interactPointRadius);
        }
    }
}
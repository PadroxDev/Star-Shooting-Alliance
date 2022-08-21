using UnityEngine;
using UnityEngine.InputSystem;

namespace Padrox
{
    public class BrainComponent : MonoBehaviour
    {
        public Vector2 Direction { get; private set; }

        ControllerComponent _controller;

        #region Default Unity Functions

        void Awake()
        {
            _controller = GetComponent<ControllerComponent>();
        }

        void Update()
        {

        }

        void FixedUpdate()
        {
            Move();
        }

        #endregion

        private void Move()
        {
            if (Direction == Vector2.zero) return;

            _controller.MoveTo(Direction);
        }

        #region Unity Events - Input Actions

        public void OnMove(InputAction.CallbackContext ctx)
        {
            Direction = ctx.ReadValue<Vector2>();
        }

        public void OnLeftButtonPressed(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                Debug.Log("Pressed");
            }
        }

        #endregion
    }
}

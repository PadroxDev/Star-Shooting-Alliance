using UnityEngine;
using UnityEngine.InputSystem;

namespace Padrox
{
    public class BrainComponent : MonoBehaviour
    {
        public Vector2 Direction { get; private set; }
        public Transform Enemy { get; private set; }
        
        ControllerComponent _controller;
        Animator _animator;

        int anim_moveX = Animator.StringToHash("MoveX");
        int anim_sideDirections = Animator.StringToHash("SideDirection");
        int anim_higherThanEnemy = Animator.StringToHash("HigherThanEnemy");

        #region Default Unity Functions

        void Awake()
        {
            _controller = GetComponent<ControllerComponent>();
            _animator = GetComponent<Animator>();
        }

        void Update()
        {
            Animate();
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

        private void Animate()
        {
            _animator.SetFloat(anim_moveX, Direction.x);
            _animator.SetBool(anim_sideDirections, Direction.x >= 0.1f || Direction.x <= -0.1f);
            _animator.SetBool(anim_higherThanEnemy, transform.position.y > Enemy.position.y);
        }

        public void SetEnemy(Transform enemy)
        {
            Enemy = enemy;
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

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Padrox
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class ControllerComponent : MonoBehaviour
    {
        public int MoveSpeed = 50;

        private Rigidbody2D _rb;

        #region Default Unity Functions

        void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        #endregion

        /// <summary>
        /// Move the player along the given Direction
        /// <para>
        /// Have to be called from FixedUpdate once per frame.
        /// </para>
        /// </summary>
        /// <param name="Direction"></param>
        public void MoveTo(Vector2 Direction)
        {
            //Vector2 delta = Direction * Helpers.GetFixedStat(MoveSpeed) * Time.fixedDeltaTime;
            //_rb.MovePosition(_rb.position + delta);

            _rb.AddForce(Direction * MoveSpeed, ForceMode2D.Force);
        }
    }
}

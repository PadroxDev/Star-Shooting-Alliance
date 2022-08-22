using System.Collections.Generic;
using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class ControllerComponent : MonoBehaviour
    {
        private Rigidbody2D _rb;
        private CharStats _stats;

        #region Default Unity Functions

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _stats = GetComponent<CharStats>();
        }

        #endregion

        /// <summary>
        /// Move the character along the given Direction
        /// <para>
        /// Have to be called from FixedUpdate once per frame.
        /// </para>
        /// </summary>
        /// <param name="Direction"></param>
        public void MoveTo(Vector2 Direction)
        {
            _rb.AddForce(Direction * _stats.MoveSpeed.Value, ForceMode2D.Force);
        }

        public void Dash(Vector2 Direction, float Force)
        {
            _rb.AddForce(Direction * Force, ForceMode2D.Impulse);
        }
    }
}

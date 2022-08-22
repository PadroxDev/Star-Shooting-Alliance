using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Padrox.CharacterStats;

namespace Padrox
{
    public enum MovementTypes
    {
        KeepItsDistanceAndMoveSideWays,
    }

    public class EnemyAI : MonoBehaviour
    {
        public float minDistanceWithTarget = 30;
        public float sideWaysSpeed = 3f;
        public float sideWaysAmplitude = 1f;
        public LayerMask WhatIsBorder;
        public float raycastRange = 1f;

        public MovementTypes MovementType;

        public Transform Target { get; private set; }

        public Vector2 Direction { get; private set; }

        private ControllerComponent _controller;
        private EnemyStats _stats;

        void Awake()
        {
            _controller = GetComponent<ControllerComponent>();
            _stats = GetComponent<EnemyStats>();
        }

        private void FixedUpdate()
        {
            Direction = Vector3.zero;
            Move();
        }

        private void Move()
        {
            switch(MovementType)
            {
                case MovementTypes.KeepItsDistanceAndMoveSideWays:
                    KeepItsDistanceAndMoveSideWays();
                    break;
            }
        }

        private void KeepItsDistanceAndMoveSideWays()
        {
            // Direction towards the target
            Vector2 dirTowardsTarget = Target.position - transform.position;
            // Magnitude
            float magnitude = dirTowardsTarget.magnitude;
            if (magnitude <= minDistanceWithTarget)
            {
                Direction += -dirTowardsTarget.normalized;
            }
            else
            {
                Direction += new Vector2((Mathf.Sin(Time.time) * sideWaysSpeed) * sideWaysAmplitude, 0);
            }

            Direction = Vector2.ClampMagnitude(Direction, 1);

            RaycastHit2D[] results = new RaycastHit2D[1];
            int hit = Physics2D.RaycastNonAlloc(transform.position, Direction.normalized, results,
                raycastRange, WhatIsBorder);

            if (hit > 0) // We hit the border
            {
                _controller.Dash(-Direction.normalized, 5); // Dash to the oppose Direction
                return;
            }
            _controller.MoveTo(Direction);
        }

        public void SetTarget(Transform target)
        {
            Target = target;
        }

        private void OnDrawGizmosSelected()
        {
            if (MovementType == MovementTypes.KeepItsDistanceAndMoveSideWays)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position, minDistanceWithTarget);
            }
        }
    }
}

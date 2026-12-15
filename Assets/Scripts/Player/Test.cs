using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Bricks.Player
{
    public class Test : MonoBehaviour
    {
        [SerializeField] Transform target;

        [SerializeField] int pointCount;

        [SerializeField] float arch;

        private void OnDrawGizmos()
        {
            float resolution = 1f / pointCount;
            DrawArcWithLerp(resolution);
            DrawArcWithBezier(resolution);
        }

        private void DrawArcWithBezier(float resolution)
        {
            Vector3 current = transform.position;

            float distance = (transform.position - target.position).magnitude;

            Vector3 upVector = Vector3.up * (distance / 2f);

            Vector3 p1 = transform.position;
            Vector3 p2 = transform.position + upVector;
            Vector3 p3 = target.position + upVector;
            Vector3 p4 = target.position;

            Gizmos.color = Color.magenta;
            for (int i = 0; i < pointCount + 1; i++)
            {
                float t = i * resolution;
                Vector3 next1 = Vector3.Lerp(p1, p2, t);
                Vector3 next2 = Vector3.Lerp(p3, p4, t);

                Vector3 next = Vector3.Lerp(next1, next2, t);

                Gizmos.DrawLine(current, next);

                current = next;
            }
        }

        private void DrawArcWithLerp(float resolution)
        {
            Vector3 current = transform.position;

            float distance = (transform.position - target.position).magnitude;

            Gizmos.color = Color.cyan;
            for (int i = 0; i < pointCount + 1; i++)
            {
                float t = i * resolution;
                Vector3 next = Vector3.Lerp(transform.position, target.position, t);

                next += Vector3.up * Arch(t) * arch * distance;

                Gizmos.DrawLine(current, next);

                current = next;
            }
        }

        private float Arch(float t)
        {
            return 4 * t * (1 - t);
        }
    }
}

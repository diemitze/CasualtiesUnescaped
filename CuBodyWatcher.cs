using System;
using System.Collections.Generic;
using EFT.Interactive;
using UnityEngine;

namespace CasualtiesUnescaped
{
    /// <summary>
    /// Notices bodies the player can actually see
    /// </summary>
    internal sealed class CuBodyWatcher
    {
        private const float LookInterval = 0.4f;
        private const float RescanInterval = 4f;

        /// <summary>Cosine of the half angle that counts as "looking at it" (about 50 degrees).</summary>
        private const float ViewCosine = 0.64f;

        private readonly HashSet<IntPtr> _seen = new HashSet<IntPtr>();
        private readonly List<Corpse> _bodies = new List<Corpse>();

        private float _lookTimer;
        private float _rescanTimer;

        internal void Reset()
        {
            _seen.Clear();
            _bodies.Clear();
            _lookTimer = 0f;
            _rescanTimer = 0f;
        }

        /// <summary>Returns how many new bodies came into view since the last call.</summary>
        internal int Tick(float deltaTime, float range)
        {
            _lookTimer -= deltaTime;
            _rescanTimer -= deltaTime;
            if (_lookTimer > 0f || range <= 0f)
            {
                return 0;
            }

            _lookTimer = LookInterval;
            if (_rescanTimer <= 0f)
            {
                _rescanTimer = RescanInterval;
                Rescan();
            }

            Camera camera = Camera.main;
            if (camera == null)
            {
                return 0;
            }

            Vector3 eye = camera.transform.position;
            Vector3 forward = camera.transform.forward;
            int found = 0;
            foreach (Corpse body in _bodies)
            {
                if (body == null || _seen.Contains(body.Pointer))
                {
                    continue;
                }

                // The pelvis: the root may stay where the body first fell.
                Transform tracked = body.TrackableTransform;
                Vector3 position = tracked != null ? tracked.position : body.transform.position;
                Vector3 target = position + Vector3.up * 0.3f;
                Vector3 toBody = target - eye;
                float distance = toBody.magnitude;
                if (distance > range || Vector3.Dot(forward, toBody / Mathf.Max(distance, 0.01f)) < ViewCosine)
                {
                    continue;
                }

                if (Physics.Linecast(eye, target, LayersMaskController.HighPolyWithTerrainMask))
                {
                    continue;
                }

                _seen.Add(body.Pointer);
                found++;
            }

            return found;
        }

        private void Rescan()
        {
            _bodies.Clear();
            foreach (Corpse body in UnityEngine.Object.FindObjectsByType<Corpse>())
            {
                _bodies.Add(body);
            }
        }
    }
}

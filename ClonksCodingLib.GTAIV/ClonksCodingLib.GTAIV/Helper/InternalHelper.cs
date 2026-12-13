using System;
using System.Numerics;
using System.Threading;

using IVSDKDotNet;

namespace CCL.GTAIV
{
    internal static class InternalHelper
    {

        // One Random per thread, each seeded from a shared generator. Creating "new Random()" per call seeds from the
        // tick count, so calls within the same ~15 ms return the same values; Random itself is not thread-safe.
        private static readonly Random seedSource = new Random();
        private static readonly ThreadLocal<Random> threadRandom = new ThreadLocal<Random>(() =>
        {
            lock (seedSource)
                return new Random(seedSource.Next());
        });

        public static Random Random => threadRandom.Value;

        /// <summary>
        /// Shared view-cone test behind CanCharSeeChar and CanVehicleSeeVehicle: distance, field of view, then line of sight.
        /// </summary>
        /// <param name="distanceOrigin">The position the view distance is measured from.</param>
        /// <param name="eye">The position the field of view and line of sight are measured from.</param>
        /// <param name="heading">The heading the viewer is facing.</param>
        /// <param name="target">The position being looked at.</param>
        /// <param name="viewDistance">The maximum view distance.</param>
        /// <param name="fov">The full field-of-view angle in degrees.</param>
        public static bool IsInViewCone(Vector3 distanceOrigin, Vector3 eye, float heading, Vector3 target, float viewDistance, float fov)
        {
            // Check if within view distance
            if (Vector3.Distance(distanceOrigin, target) > viewDistance)
                return false;

            Vector3 toTarget = target - eye;

            // A target at the eye position has no direction; Normalize would produce NaN, and NaN comparisons are always false
            if (toTarget.LengthSquared() > 1e-6f)
            {
                toTarget = Vector3.Normalize(toTarget);

                // Clamp: float rounding can push the dot product just outside [-1, 1], where Acos returns NaN and the FOV test would silently pass
                float dotProduct = Vector3.Dot(Helper.HeadingToDirection(heading), toTarget);
                dotProduct = Math.Max(-1f, Math.Min(1f, dotProduct));
                float angleToTarget = (float)Math.Acos(dotProduct) * (180f / (float)Math.PI);

                if (angleToTarget > fov / 2f)
                    return false;
            }

            // Check for a clear line-of-sight to the target
            return !IVWorld.ProcessLineOfSight(eye, target, out IVLineOfSightResults res, 1);
        }

    }
}

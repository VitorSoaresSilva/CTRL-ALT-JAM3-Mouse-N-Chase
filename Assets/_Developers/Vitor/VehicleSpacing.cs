using System.Collections.Generic;
using UnityEngine;

namespace _Developers.Vitor
{
    /// <summary>
    /// Shared minimum spacing for traffic and mission vehicles.
    /// </summary>
    public static class VehicleSpacing
    {
        struct Occupant
        {
            public int id;
            public float distance;
            public float speed;
            public int direction;
        }

        struct RecentDespawn
        {
            public float distance;
            public float time;
        }

        static readonly List<Occupant> occupants = new List<Occupant>();
        static readonly List<RecentDespawn> recentDespawns = new List<RecentDespawn>();
        public static float PathLength;

        public static float BaseSpacing => GameDifficulty.MinimumVehicleSpacing;

        public static void Clear()
        {
            occupants.Clear();
            recentDespawns.Clear();
        }

        public static void ClearRecentDespawns()
        {
            recentDespawns.Clear();
        }

        public static float PathGap(float a, float b)
        {
            float gap = Mathf.Abs(a - b);
            if (PathLength > 1f)
                gap = Mathf.Min(gap, Mathf.Abs(PathLength - gap));
            return gap;
        }

        public static void Register(int id, float distance, float speed, int direction)
        {
            Unregister(id);
            occupants.Add(new Occupant
            {
                id = id,
                distance = distance,
                speed = speed,
                direction = direction == 0 ? 1 : direction
            });
        }

        public static void Update(int id, float distance, float speed, int direction)
        {
            for (int i = 0; i < occupants.Count; i++)
            {
                if (occupants[i].id != id)
                    continue;

                Occupant occupant = occupants[i];
                occupant.distance = distance;
                occupant.speed = speed;
                occupant.direction = direction == 0 ? 1 : direction;
                occupants[i] = occupant;
                return;
            }

            Register(id, distance, speed, direction);
        }

        public static void Unregister(int id)
        {
            for (int i = occupants.Count - 1; i >= 0; i--)
            {
                if (occupants[i].id == id)
                    occupants.RemoveAt(i);
            }
        }

        public static void RememberDespawn(float distance)
        {
            recentDespawns.Add(new RecentDespawn { distance = distance, time = Time.time });
        }

        public static bool IsFree(float distance, float speed, int direction, int ignoreId = 0)
        {
            PruneDespawns();
            int dir = direction == 0 ? 1 : direction;

            for (int i = 0; i < occupants.Count; i++)
            {
                Occupant other = occupants[i];
                if (ignoreId != 0 && other.id == ignoreId)
                    continue;

                float required = RequiredGap(speed, dir, other.speed, other.direction);
                if (Gap(distance, other.distance) < required)
                    return false;
            }

            for (int i = 0; i < recentDespawns.Count; i++)
            {
                if (Gap(distance, recentDespawns[i].distance) < BaseSpacing * 1.35f)
                    return false;
            }

            return true;
        }

        static float Gap(float a, float b)
        {
            float gap = Mathf.Abs(a - b);
            if (PathLength > 1f)
                gap = Mathf.Min(gap, Mathf.Abs(PathLength - gap));
            return gap;
        }

        public static float RequiredGap(float speed, int direction, float otherSpeed, int otherDirection)
        {
            float gap = BaseSpacing;
            bool opposite = direction != otherDirection;
            float closing = opposite
                ? Mathf.Abs(speed) + Mathf.Abs(otherSpeed)
                : Mathf.Abs(speed - otherSpeed);

            gap += closing * (opposite ? 0.55f : 0.35f);
            if (opposite)
                gap += 4f;
            return gap;
        }

        public static bool TryFindFreeDistance(float desired, float minDistance, float maxDistance, float speed, int direction, out float chosen)
        {
            chosen = desired;
            if (maxDistance < minDistance)
                return false;

            desired = Mathf.Clamp(desired, minDistance, maxDistance);
            if (IsFree(desired, speed, direction))
            {
                chosen = desired;
                return true;
            }

            float step = Mathf.Max(4f, BaseSpacing * 0.5f);
            for (float offset = step; offset <= (maxDistance - minDistance); offset += step)
            {
                float forward = desired + offset;
                if (forward <= maxDistance && IsFree(forward, speed, direction))
                {
                    chosen = forward;
                    return true;
                }

                float backward = desired - offset;
                if (backward >= minDistance && IsFree(backward, speed, direction))
                {
                    chosen = backward;
                    return true;
                }
            }

            return false;
        }

        static void PruneDespawns()
        {
            for (int i = recentDespawns.Count - 1; i >= 0; i--)
            {
                if (Time.time - recentDespawns[i].time > 1.1f)
                    recentDespawns.RemoveAt(i);
            }
        }
    }
}

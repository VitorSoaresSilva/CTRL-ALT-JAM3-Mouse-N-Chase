using PathCreation;
using UnityEngine;

/// <summary>
/// Lane placement for Fast Response and Pursuit pickups.
/// </summary>
public static class MissionPowerUpLanes
{
    public const float InstanceScale = 0.8f;
    public const float LaneOffset = 3.5f;

    static int lastLane = int.MinValue;

    public static void Reset()
    {
        lastLane = int.MinValue;
    }

    public static int NextLane()
    {
        int lane = Random.Range(-1, 2);
        if (lane == lastLane)
        {
            int step = Random.Range(1, 3);
            lane = lastLane + step;
            if (lane > 1)
                lane -= 3;
        }

        lastLane = lane;
        return lane;
    }

    public static float OffsetForLane(int lane)
    {
        return Mathf.Clamp(lane, -1, 1) * LaneOffset;
    }

    public static void ApplyScale(GameObject powerUp)
    {
        if (powerUp == null)
            return;

        powerUp.transform.localScale *= InstanceScale;
    }

    public static void PlaceOnLane(VertexPath path, float distance, int lane, Transform target)
    {
        if (path == null || target == null)
            return;

        Vector3 point = path.GetPointAtDistance(distance, EndOfPathInstruction.Loop);
        Vector3 normal = path.GetNormalAtDistance(distance, EndOfPathInstruction.Loop);
        point += normal * OffsetForLane(lane);
        point.y = target.position.y;
        target.position = point;
    }

    /// <summary>
    /// Moves health and shield pickups onto left, center, or right and shrinks them slightly.
    /// </summary>
    public static void RestyleSharedPickupsIfChanged()
    {
        MultipleObjectSpawner spawner = MultipleObjectSpawner.FindGameplayPowerupSpawner();
        if (spawner == null || spawner.holder == null)
            return;

        int count = spawner.holder.transform.childCount;
        PathGenerator pathGenerator = PathGenerator.instance;
        VertexPath path = pathGenerator != null && pathGenerator.pathCreatorInstance != null
            ? pathGenerator.pathCreatorInstance.path
            : null;

        for (int i = 0; i < count; i++)
        {
            Transform child = spawner.holder.transform.GetChild(i);
            if (child == null)
                continue;

            bool shared = child.GetComponent<HealthPowerup>() != null
                || child.GetComponent<ShieldPowerup>() != null
                || child.GetComponent<SpeedPowerUp>() != null;
            if (!shared)
                continue;
            if (child.GetComponent<MissionPowerUpLaneMark>() != null)
                continue;

            child.gameObject.AddComponent<MissionPowerUpLaneMark>();

            if (path != null && path.length > 1f)
            {
                float best = 0f;
                float bestSqr = float.MaxValue;
                float step = 2f;
                for (float dst = 0f; dst <= path.length; dst += step)
                {
                    Vector3 sample = path.GetPointAtDistance(dst, EndOfPathInstruction.Loop);
                    float sqr = (sample - child.position).sqrMagnitude;
                    if (sqr < bestSqr)
                    {
                        bestSqr = sqr;
                        best = dst;
                    }
                }

                PlaceOnLane(path, best, NextLane(), child);
            }

            ApplyScale(child.gameObject);
        }
    }
}

public class MissionPowerUpLaneMark : MonoBehaviour
{
}

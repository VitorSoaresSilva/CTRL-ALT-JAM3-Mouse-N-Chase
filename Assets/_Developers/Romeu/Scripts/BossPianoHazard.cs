using UnityEngine;

/// <summary>
/// Piano dropped by the Boss. Counts one player impact and reports ground contact.
/// </summary>
public class BossPianoHazard : MonoBehaviour
{
    bool countedPlayerHit;
    bool landed;

    public void Arm()
    {
        countedPlayerHit = false;
        landed = false;
    }

    public void NotifyLanded(Vector3 point)
    {
        if (landed)
            return;

        landed = true;
        BossMission mission = BossMission.Active;
        if (mission != null)
            mission.PlayPianoGroundImpact(point);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision == null || collision.gameObject == null)
            return;

        if (IsPlayer(collision.gameObject))
        {
            if (countedPlayerHit)
                return;

            countedPlayerHit = true;
            Vector3 point = collision.contactCount > 0
                ? collision.GetContact(0).point
                : transform.position;

            BossMission mission = BossMission.Active;
            if (mission != null)
                mission.RegisterPianoPlayerHit(point);
            return;
        }

        if (!landed)
            NotifyLanded(transform.position);
    }

    static bool IsPlayer(GameObject go)
    {
        return go.CompareTag("Player") || go.GetComponentInParent<PlayerCar>() != null;
    }
}

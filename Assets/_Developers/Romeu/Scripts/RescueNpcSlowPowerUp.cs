using System.Collections;
using UnityEngine;

/// <summary>
/// Rescue slowdown. Lowers the player's speed so distance to the hostage can recover.
/// </summary>
public class RescueNpcSlowPowerUp : MonoBehaviour
{
    public float slowSpeed = 16f;
    public float duration = 2.5f;
    [SerializeField] private GameObject visualPrefab;

    public static Coroutine ActiveCoroutine { get; set; }

    void Start()
    {
        if (visualPrefab != null && transform.Find("SlowVfx") == null)
        {
            GameObject vfx = Instantiate(visualPrefab, transform);
            vfx.transform.localPosition = Vector3.zero;
            vfx.transform.localRotation = Quaternion.identity;
            vfx.transform.localScale = Vector3.one * 0.7f;
            vfx.name = "SlowVfx";
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
            return;

        RescueMission mission = FindFirstObjectByType<RescueMission>();
        if (mission != null && mission.IsMissionEnded)
        {
            gameObject.SetActive(false);
            return;
        }

        PlayerCar playerCar = PlayerCar.FindActiveCar();
        if (playerCar != null && playerCar.Follow != null)
        {
            if (ActiveCoroutine != null)
                playerCar.StopCoroutine(ActiveCoroutine);

            if (RescueNpcBoostPowerUp.ActiveCoroutine != null)
            {
                playerCar.StopCoroutine(RescueNpcBoostPowerUp.ActiveCoroutine);
                RescueNpcBoostPowerUp.ActiveCoroutine = null;
            }

            ActiveCoroutine = playerCar.StartCoroutine(ApplySlow(playerCar, slowSpeed, duration));
            Debug.Log($"[Rescue] Player slow {slowSpeed} for {duration}s");
        }

        gameObject.SetActive(false);
    }

    static IEnumerator ApplySlow(PlayerCar target, float slowAmount, float slowDuration)
    {
        target.Follow.SetPowerupSpeed(slowAmount);
        yield return new WaitForSeconds(slowDuration);
        if (target != null && target.Follow != null)
            target.Follow.ClearPowerupSpeed();
        ActiveCoroutine = null;
    }
}

using System.Collections;
using UnityEngine;

/// <summary>
/// Rescue acceleration. Raises the player's speed so the gap to the hostage changes.
/// </summary>
public class RescueNpcBoostPowerUp : MonoBehaviour
{
    public float speedBoost = 42f;
    public float duration = 2.5f;
    [SerializeField] private GameObject visualPrefab;

    public static Coroutine ActiveCoroutine { get; set; }

    void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(false);

        var rootPs = GetComponent<ParticleSystem>();
        if (rootPs != null) rootPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (visualPrefab != null && transform.Find("SpeedVfx") == null)
        {
            GameObject vfx = Instantiate(visualPrefab, transform);
            vfx.transform.localPosition = Vector3.zero;
            vfx.transform.localRotation = Quaternion.identity;
            vfx.transform.localScale = Vector3.one * 0.7f;
            vfx.name = "SpeedVfx";
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
            return;

        RescueMission mission = FindFirstObjectByType<RescueMission>();
        if (mission == null || mission.IsMissionEnded)
        {
            gameObject.SetActive(false);
            return;
        }

        // During intro the mission rejects without failing — leave the pickup for later.
        if (!mission.TryAcceptSpeedPowerUp())
        {
            if (!mission.IsMissionEnded && !mission.IsChaseActive)
                return;
            gameObject.SetActive(false);
            return;
        }

        PlayerCar playerCar = PlayerCar.FindActiveCar();
        if (playerCar != null && playerCar.Follow != null)
        {
            if (ActiveCoroutine != null)
                playerCar.StopCoroutine(ActiveCoroutine);
            if (RescueNpcSlowPowerUp.ActiveCoroutine != null)
            {
                playerCar.StopCoroutine(RescueNpcSlowPowerUp.ActiveCoroutine);
                RescueNpcSlowPowerUp.ActiveCoroutine = null;
            }

            ActiveCoroutine = playerCar.StartCoroutine(SpeedBoost(playerCar, speedBoost, duration));
            Debug.Log($"[Rescue] Player boost {speedBoost} for {duration}s");
        }

        gameObject.SetActive(false);
    }

    static IEnumerator SpeedBoost(PlayerCar target, float boostAmount, float boostDuration)
    {
        target.Follow.SetPowerupSpeed(boostAmount);
        yield return new WaitForSeconds(boostDuration);
        if (target != null && target.Follow != null)
            target.Follow.ClearPowerupSpeed();
        ActiveCoroutine = null;
    }
}

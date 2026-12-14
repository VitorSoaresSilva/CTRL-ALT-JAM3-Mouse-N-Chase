using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class ShieldPowerup : MonoBehaviour
{
    private PlayerCar playerCar;
    public float duration = 5f;
    static int shieldGeneration;

    void Start()
    {
        if (playerCar == null) playerCar = PlayerCar.FindActiveCar();
    }

    void OnTriggerEnter(Collider other)
    {
        //Debug.Log("SpeedPowerUp OnTriggerEnter");
        // Verifique se o objeto que entrou na colisão tem a tag "Player"
        if (other.gameObject.CompareTag("Player"))
        {
            //Debug.Log("Healing");
            // Acesse o script PlayerCar no objeto do jogador
            playerCar = PlayerCar.FindActiveCar();

            if (playerCar != null && playerCar.carDamage != null)
            {
                playerCar.StartCoroutine(DoShield(playerCar, duration));
            }

            // Desative o objeto do power-up
            gameObject.SetActive(false);
        }
    }

    static IEnumerator DoShield(PlayerCar target, float shieldDuration)
    {
        int generation = ++shieldGeneration;
        target.carDamage.takeDamage = false;
        yield return new WaitForSeconds(shieldDuration);

        if (generation != shieldGeneration || target == null || target.carDamage == null)
            yield break;

        GameplayManager manager = FindFirstObjectByType<GameplayManager>();
        if (manager != null && manager.isIntroPlaying)
            yield break;

        target.carDamage.takeDamage = true;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPowerup : MonoBehaviour
{
    [Range(0, 100) ]public float heathBoost = 25f;
    private PlayerCar playerCar;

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
                float current = playerCar.carDamage.health;
                float healed = current + heathBoost;
                playerCar.carDamage.health = current > 100f ? healed : Mathf.Clamp(healed, 0f, 100f);
            }

            // Desative o objeto do power-up
            gameObject.SetActive(false);
        }
    }
}

using UnityEngine;

public class DashUnlock : MonoBehaviour
{
    private bool playerNearby = false;
    public PlayerController playerController; // arraste o Player aqui no Inspector
    public ScrapCounter scrapCounter; // arraste o contador aqui também

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.F))
        {
            if (scrapCounter.scrapCount == 3)
            {
                playerController.DashGear = true;
                Debug.Log("DashGear habilitado!");
            }
            else
            {
                Debug.Log("Você precisa de 3 scraps para desbloquear o Dash.");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            Debug.Log("Player entrou na área do cubo!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            Debug.Log("Player saiu da área do cubo!");
        }
    }
}

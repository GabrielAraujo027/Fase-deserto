using UnityEngine;

public class ScrapCollectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Verifica se o objeto que encostou é o jogador
        if (other.CompareTag("Player"))
        {
            // Aumenta o contador de sucata
            ScrapCounter.Instance.AddScrap(1);

            // Destroi o objeto coletado
            Destroy(gameObject);
        }
    }
}

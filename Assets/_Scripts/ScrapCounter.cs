using UnityEngine;

public class ScrapCounter : MonoBehaviour
{
    public static ScrapCounter Instance;  // singleton para acesso global
    public int scrapCount = 0;

    void Awake()
    {
        // Garante que só exista um contador na cena
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScrap(int amount)
    {
        scrapCount += amount;
        Debug.Log("Scrap atual: " + scrapCount);
    }
}

using UnityEngine;

public class PortalTriggerItem : MonoBehaviour
{
    [Header("Portal")]
    public bool PortalOpened = false; // vai servir para abrir o portal depois

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PortalOpened = true;   // ativa a flag para abrir o portal
            Debug.Log(" Portal trigger ativado!");
            Destroy(gameObject);   // destrói o item coletável
        }
    }
}

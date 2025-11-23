using UnityEngine;

public class SquareToggle : MonoBehaviour
{
    public bool isBlack = false;                  // Estado atual do quadrado
    public Renderer rend;                         // Material para mudar as cores
    public PuzzleManager puzzleManager;           // Referência ao manager

    private void Start()
    {
        UpdateColor();
    }

    public void Toggle()
    {
        isBlack = !isBlack;
        UpdateColor();

        // Sempre que mudar um quadrado, verificar puzzle
        puzzleManager.CheckPuzzle();
    }

    private void UpdateColor()
    {
        rend.material.color = isBlack ? Color.black : Color.white;
    }

    // Quando o jogador pisar no quadrado
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Toggle();
        }
    }
}

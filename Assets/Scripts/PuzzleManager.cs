using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public SquareToggle[] floorSquares;   // Quadrados do chão
    public bool[] wallPattern;            // True = preto, False = branco
    public GameObject rewardObject;       // Objeto oculto a aparecer

    private void Start()
    {
        rewardObject.SetActive(false);
    }

    public void CheckPuzzle()
    {
        for (int i = 0; i < floorSquares.Length; i++)
        {
            if (floorSquares[i].isBlack != wallPattern[i])
            {
                return; // Não está resolvido
            }
        }

        // Se passou pelo loop sem retornar = puzzle correto
        PuzzleSolved();
    }

    private void PuzzleSolved()
    {
        rewardObject.SetActive(true);
        Debug.Log("Puzzle resolvido!");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeRuneInteractable : Interactable
{
    [SerializeField] RunePuzzle puzzle;

    [SerializeField] int runeIndex;
    [SerializeField] int runeChange;

    bool isPuzzleComplete = false;
    private void Awake()
    {
        if (puzzle == null)
            transform.parent.TryGetComponent<RunePuzzle>(out puzzle);

        puzzle.onPuzzleCompleteEvent.AddListener(OnPuzzleComplete);
    }

    private void OnPuzzleComplete()
    {
        isPuzzleComplete = true;
    }

    public override void Interact(PlayerInteract player)
    {
        if (isPuzzleComplete)
            return;

        AudioManager.Instance.Play("Interação");
        puzzle.ChangeRune(runeIndex, runeChange);
    }
}

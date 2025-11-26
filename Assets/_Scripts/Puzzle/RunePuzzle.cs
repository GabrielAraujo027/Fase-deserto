
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RunePuzzle : MonoBehaviour
{
    public UnityEvent onPuzzleCompleteEvent = new UnityEvent();

    [SerializeField] Sprite[] possibleRunes;

    [SerializeField] Sprite[] possibleRunesHint;

    [SerializeField] Rune[] runes = new Rune[3];

    private void Start()
    {
        for(int i = 0; i < runes.Length; i++)
        {
            int index = UnityEngine.Random.Range(0, possibleRunes.Length);

            runes[i].spriteRenderer.sprite = possibleRunes[0];
            runes[i].runeIndex = 0;
            runes[i].runeAnswer = index;
            runes[i].spriteRendererHint.sprite = possibleRunesHint[index];
        }
    }

    public void ChangeRune(int index, int change)
    {
        runes[index].runeIndex += change;

        if (runes[index].runeIndex >= possibleRunes.Length)
            runes[index].runeIndex -= possibleRunes.Length;
        if (runes[index].runeIndex < 0)
            runes[index].runeIndex += possibleRunes.Length;

        runes[index].spriteRenderer.sprite = possibleRunes[runes[index].runeIndex];

        CheckPuzzleCompletion();
    }

    public void CheckPuzzleCompletion()
    {
        foreach (Rune rune in runes)
        {
            if (rune.runeIndex != rune.runeAnswer)
                return;
        }

        onPuzzleCompleteEvent.Invoke();
    }
}

[Serializable]
public struct Rune
{
    public SpriteRenderer spriteRenderer;
    public SpriteRenderer spriteRendererHint;
    public int runeIndex;
    public int runeAnswer;
}

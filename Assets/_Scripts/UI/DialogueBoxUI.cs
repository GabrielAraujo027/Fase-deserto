using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueBoxUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textLabel;

    private string text;
    private int letterIndex = 0;

    private float letterTime = 0.03f;
    private float spaceTime = 0.06f;
    private float ponctuationTime = 0.2f;

    private float displayTime = 4f;

    public void StartDialogue(string dialogueLine)
    {
        text = dialogueLine;
        StartCoroutine(DisplayLetter());
    }

    private IEnumerator DisplayLetter()
    {

        letterIndex = 0;
        textLabel.text = "";

        //Debug.Log(text);

        while (letterIndex < text.Length)
        {
            textLabel.text += text[letterIndex];

            switch (text[letterIndex].ToString())
            {
                case "!":
                case "?":
                case ",":
                case ".":
                    yield return new WaitForSeconds(ponctuationTime);
                    break;
                case " ":
                    yield return new WaitForSeconds(spaceTime);
                    break;
                default:
                    yield return new WaitForSeconds(letterTime);
                    break;
            }

            letterIndex++;
        }


        yield return new WaitForSeconds(displayTime);

        DialogueManager.Instance.EndDialogue();
    }
}

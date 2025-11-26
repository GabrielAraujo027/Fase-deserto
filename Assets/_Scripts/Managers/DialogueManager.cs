using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueManager : Singleton<DialogueManager>
{
    [SerializeField] private DialogueBoxUI dialogueBox;

    private bool canAdvance = true;
    private bool isDialogueActive = false;

    private string dialogueLine = "";


    private void Start()
    {
        dialogueBox.gameObject.SetActive(false);
    }

    /*
    private void Update()
    {
        if ((!canAdvance) & (!isDialogueActive))
        {

        }
    }
    */

    public void StartDialogue(string line)
    {
        if (isDialogueActive)
            return;

        isDialogueActive = true;
        dialogueLine = line;

        dialogueBox.gameObject.SetActive(true);
        dialogueBox.StartDialogue(dialogueLine);

    }

    public void EndDialogue()
    {
        isDialogueActive = false;
        dialogueLine = "";
        dialogueBox.gameObject.SetActive(false);
    }
}

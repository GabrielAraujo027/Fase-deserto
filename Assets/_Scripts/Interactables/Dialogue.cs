using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dialogue : Interactable
{
    [SerializeField] private string[] dialogueLines;
    
    public override void Interact(PlayerInteract player)
    {
        if (dialogueLines.Length < 1)
        {
            return;
        }


        AudioManager.Instance.Play("Interação");
        DialogueManager.Instance.StartDialogue(dialogueLines[Random.Range(0, dialogueLines.Length)]);
    }


}

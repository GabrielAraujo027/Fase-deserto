using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dialogue : Interactable
{
    [SerializeField] private string[] dialogueLines;

    [SerializeField] private float characterTime;
    
    

    public override void Interact(PlayerInteract player)
    {
        DialogueManager.Instance.StartDialogue(dialogueLines[0]);
    }


}

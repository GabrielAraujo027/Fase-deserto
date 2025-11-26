using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpItem : Interactable
{
    public override void Interact(PlayerInteract player)
    {
        if (player.TryGetComponent<PlayerMovement>(out PlayerMovement movement))
        {
            movement.maxJumps += 1;
            gameObject.SetActive(false);
        }
    }
}

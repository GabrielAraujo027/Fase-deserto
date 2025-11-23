using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField] GameObject textLabel;

    private bool _isSelected = false;
    public bool isSelected
    {
        get
        {
            return _isSelected;
        }
        set
        {   
            _isSelected = value;
            textLabel.SetActive(value);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerInteract>(out PlayerInteract playerInteract))
        {
            playerInteract.AddInteractable(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerInteract>(out PlayerInteract playerInteract))
        {
            playerInteract.RemoveInteractable(this);
        }
    }

    public abstract void Interact();
}

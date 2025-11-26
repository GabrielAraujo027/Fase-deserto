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

            //Debug.Log("selecionado = " + value);
            _isSelected = value;
            textLabel.SetActive(value);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        var parent = other.transform.parent;
    
        if (parent.TryGetComponent<PlayerInteract>(out PlayerInteract playerInteract))
        {

            //Debug.Log("jogador entrou");
            playerInteract.AddInteractable(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var parent = other.transform.parent;
        if (parent.TryGetComponent<PlayerInteract>(out PlayerInteract playerInteract))
        {
            playerInteract.RemoveInteractable(this);
        }
    }

    public abstract void Interact(PlayerInteract player);
}

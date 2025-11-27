using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    List<Interactable> interactables = new List<Interactable>();
    Interactable selectedInteractable = null;
    float selectedDistance = float.MaxValue;


    private void Start()
    {
        StartCoroutine(InteractablesUpdate());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (selectedInteractable != null)
            {
                selectedInteractable.Interact(this);
            }
        }
    }

    public IEnumerator InteractablesUpdate()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.1f);
            CheckSelected();
        }
    }


    public void CheckSelected()
    {
        //Debug.Log("checking for selected");

        if (interactables.Count == 0)
            return;

        //Debug.Log("interactables not empty");

        foreach (Interactable interactable in interactables)
        {
            if (selectedInteractable == null)
            {
                selectedInteractable = interactable;
                selectedDistance = Vector3.Distance(interactable.transform.position, transform.position);
                selectedInteractable.isSelected = true;
                continue;
            }

            float newDist = Vector3.Distance(interactable.transform.position, transform.position);
            selectedDistance = Vector3.Distance(selectedInteractable.transform.position, transform.position);


            //Debug.Log(newDist + interactable.name + "   <<<<<   " + selectedInteractable.name + selectedDistance + "  === " + (newDist < selectedDistance));


            if (newDist < selectedDistance)
            {
                selectedInteractable.isSelected = false;
                interactable.isSelected = true;

                selectedInteractable = interactable;
                selectedDistance = newDist;

                Debug.Log("selectedInteractable  " + selectedInteractable.isSelected);
            }
        }
    }

    public void AddInteractable(Interactable interactable)
    {
        interactables.Add(interactable);
    }

    public void RemoveInteractable(Interactable interactable)
    {
        if (interactables.Contains(interactable))
        {
            if (selectedInteractable != null)
            {
                if (selectedInteractable.Equals(interactable))
                {
                    selectedInteractable.isSelected = false;
                    selectedInteractable = null;
                    selectedDistance = float.MaxValue;
                }
            }

            interactables.Remove(interactable);
            CheckSelected();
        }
    }
}

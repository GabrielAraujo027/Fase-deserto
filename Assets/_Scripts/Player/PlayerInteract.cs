using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    List<Interactable> interactables = new List<Interactable>();
    Interactable selectedInteractable = null;
    float selectedDistance = 0f;


    private void Start()
    {
        StartCoroutine(InteractablesUpdate());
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
        if (interactables.Count == 0)
            return;

        foreach (Interactable interactable in interactables)
        {
            if (selectedInteractable == null)
            {
                selectedInteractable = interactable;
                selectedDistance = Vector3.Distance(interactable.transform.position, transform.position);
                continue;
            }

            float newDist = Vector3.Distance(interactable.transform.position, transform.position);

            if (newDist < selectedDistance)
            {
                selectedInteractable = interactable;
                selectedDistance = newDist;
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
            interactables.Remove(interactable);
        }
    }
}

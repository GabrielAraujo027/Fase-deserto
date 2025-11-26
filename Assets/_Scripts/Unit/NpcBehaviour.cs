using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcBehaviour : MonoBehaviour
{
    [SerializeField] Transform targetLocationsContainer;

    [SerializeField] float speed = 4f;

    private int targetLocationIndex = 0;
    private Vector3 targetLocation = Vector3.zero;

    private bool isTalking = false;
    private bool isWaiting = false;

    private float waitingTime = 1f;

    private Rigidbody rigidbody;



    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        transform.position = targetLocationsContainer.GetChild(0).position;
        targetLocationIndex = 1;
        targetLocation = targetLocationsContainer.GetChild(1).position;

    }

    private void FixedUpdate()
    {
        if (isWaiting)
            return;

        // move para o alvo
        targetLocation.y = transform.position.y;
        Vector3 direction = (targetLocation - transform.position).normalized;
        rigidbody.AddForce(speed * direction, ForceMode.Force);
        transform.LookAt(targetLocation);

        // verifica se cheogu no alvo
        //Debug.Log(Vector3.Distance(transform.position, targetLocation));
        if (Vector3.Distance(transform.position,targetLocation) > 0.2f)
        {
            return;
        }

        // muda para proximo alvo
        targetLocationIndex++;

        if (targetLocationIndex >= targetLocationsContainer.childCount)
        {
            targetLocationIndex = 0;
        }

        targetLocation = targetLocationsContainer.GetChild(targetLocationIndex).position;
        StartCoroutine(waitToMove());
    }

    private IEnumerator waitToMove()
    {
        isWaiting = true;

        yield return new WaitForSeconds(waitingTime);

        isWaiting = false;
    }
}

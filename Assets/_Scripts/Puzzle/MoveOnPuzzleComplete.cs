using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveOnPuzzleComplete : MonoBehaviour
{
    [SerializeField] RunePuzzle runePuzzle;

    [SerializeField] GameObject activateGameObject = null;
    [SerializeField] Transform finalPosition;
    [SerializeField] float duration = 2.0f;

    // Start is called before the first frame update
    void Start()
    {
        runePuzzle.onPuzzleCompleteEvent.AddListener(OnPuzzleComplete);
        if (activateGameObject != null)
            activateGameObject.SetActive(false);
    }

    private void OnPuzzleComplete()
    {
        StartCoroutine(MoveToPosition());
    }

    private IEnumerator MoveToPosition()
    {
        Vector3 startPosition = transform.position;
        Vector3 endPosition = finalPosition.position;
        
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPosition, endPosition, t);
            elapsedTime += Time.fixedDeltaTime;

            yield return new WaitForFixedUpdate();
        }

        transform.position = endPosition;
        if (activateGameObject != null)
            activateGameObject.SetActive(true);
    }
}

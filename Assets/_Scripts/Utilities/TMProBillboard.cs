using UnityEngine;

public class TMProBillboard : MonoBehaviour
{
    private Transform mainCameraTransform;

    void Start()
    {
        mainCameraTransform = Camera.main.transform;
        if (mainCameraTransform == null)
        {
            Debug.LogError("Main Camera não encontrada");
        }
    }

    void LateUpdate()
    {
        if (mainCameraTransform != null)
        {
            transform.LookAt(transform.position + mainCameraTransform.rotation * Vector3.forward,mainCameraTransform.rotation * Vector3.up);
        }
    }
}
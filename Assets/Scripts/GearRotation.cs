using UnityEngine;

public class GearWheelRotation : MonoBehaviour
{
    [Header("Velocidade de rotação (graus/seg)")]
    public float rotationSpeed = 360f;

    [Header("Eixo de rotação")]
    public Vector3 rotationAxis = Vector3.right; // eixo horizontal

    void Update()
    {
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.Self);
    }
}

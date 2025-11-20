using UnityEngine;

public class CristalGiro : MonoBehaviour
{
    [Header("Rotação própria")]
    public Vector3 rotationSpeed = new Vector3(0, 180, 0); // velocidade de rotação

    [Header("Travamento de inclinação")]
    public bool keepUpright = true; // mantém o objeto apontando pra cima

    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.rotation;
    }

    void LateUpdate()
    {
        // Gira sobre o próprio eixo
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);

        if (keepUpright)
        {
            // Mantém o eixo "pra cima", mas ainda segue o giro no Y
            Vector3 euler = transform.rotation.eulerAngles;
            transform.rotation = Quaternion.Euler(0, euler.y, 0);
        }
    }
}

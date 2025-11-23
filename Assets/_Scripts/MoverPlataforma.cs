using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movimento")]
    public float moveDistance = 5f;
    public float moveSpeed = 2f;

    private Vector3 startPos;
    private Vector3 lastPos;

    void Start()
    {
        startPos = transform.position;
        lastPos = startPos;
    }

    void Update()
    {
        // Calcula nova posição
        float offset = Mathf.PingPong(Time.time * moveSpeed, moveDistance * 2) - moveDistance;
        Vector3 newPos = startPos + transform.right * offset;

        // Move a plataforma
        transform.position = newPos;

        // Calcula deslocamento
        Vector3 deltaMove = newPos - lastPos;

        // Move qualquer player em cima
        MovePlayers(deltaMove);

        lastPos = newPos;
    }

    private void MovePlayers(Vector3 deltaMove)
    {
        Collider[] hits = Physics.OverlapBox(transform.position, transform.localScale / 2, transform.rotation);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                CharacterController cc = hit.GetComponent<CharacterController>();
                if (cc != null)
                {
                    cc.Move(deltaMove); // move o player junto com a plataforma
                }
            }
        }
    }
}

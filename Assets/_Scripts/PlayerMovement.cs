using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public Transform orientation;

    public float groundDrag;

    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    public int maxJumps;
    private int currentJumps;
    bool readyToJump = true;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Gournd Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    bool grounded;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rigidbody;

    [SerializeField]
    private Animator animator;

    private void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.freezeRotation = true;
        currentJumps = maxJumps;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, new Vector3(0, -0.2f, 0));
    }
    private void Update()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, 0.2f, whatIsGround);
        animator.SetBool("isGrounded", grounded);
        MyInput();
        SpeedControl();

        if (grounded)
        {
            rigidbody.drag = groundDrag;
            if (readyToJump)
            {
                currentJumps = maxJumps;
            }

        }
        else
        {
            rigidbody.drag = groundDrag/2;
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }
    private void MyInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(jumpKey) && readyToJump && currentJumps > 0)
        {
            Jump();
            readyToJump = false;
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void MovePlayer()
    {
        //calcular direcao do movimento
        moveDirection = (orientation.forward * verticalInput + orientation.right * horizontalInput).normalized;

        if (grounded)
            rigidbody.AddForce(moveDirection * moveSpeed * 10f, ForceMode.Force);

        else if (!grounded)
            rigidbody.AddForce(moveDirection * moveSpeed * 10f * airMultiplier, ForceMode.Force);

        if(moveDirection == Vector3.zero)
        {
            rigidbody.velocity = new Vector3(0, rigidbody.velocity.y, 0);
            animator.SetFloat("MoveSpeed", 0);

            return;
        }

        animator.SetFloat("MoveSpeed", 1);
    }

    private void Jump()
    {
        currentJumps--;

        rigidbody.velocity = new Vector3(rigidbody.velocity.x, 0f, rigidbody.velocity.z);

        rigidbody.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rigidbody.velocity.x, 0f, rigidbody.velocity.z);

        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rigidbody.velocity = new Vector3(limitedVel.x, rigidbody.velocity.y, limitedVel.z);
        }
    }
}

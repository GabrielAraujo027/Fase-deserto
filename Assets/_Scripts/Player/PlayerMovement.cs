using Unity.VisualScripting;
using System.Collections;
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

    [Header("Dash")]
    public float dashForce = 10f;
    public float dashDuration = 0.10f;
    public float dashCooldown = 2;
    private bool canDash = true;
    private bool isDashing = false;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode dashKey = KeyCode.LeftShift;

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
        if(isDashing)
        {
            animator.SetFloat("MoveSpeed", 5);
        }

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
            rigidbody.drag = groundDrag / 2;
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

        // pulo
        if (Input.GetKeyDown(jumpKey) && readyToJump && currentJumps > 0)
        {
            Jump();
            readyToJump = false;
            Invoke(nameof(ResetJump), jumpCooldown);
        }

        // dash
        if (Input.GetKeyDown(dashKey) && canDash && !isDashing)
        {
            Vector3 inputDir = (orientation.forward * verticalInput + orientation.right * horizontalInput).normalized;
            Vector3 dashDir = inputDir.magnitude > 0.1f ? inputDir : orientation.forward;
            StartCoroutine(Dash(dashDir));
        }
    }

    private void MovePlayer()
    {
        // daca estiver dashando não aplique movimento normal
        if (isDashing) return;

        //calcular direcao do movimento
        moveDirection = (orientation.forward * verticalInput + orientation.right * horizontalInput).normalized;

        if (grounded)
            rigidbody.AddForce(moveDirection * moveSpeed * 10f, ForceMode.Force);

        else if (!grounded)
            rigidbody.AddForce(moveDirection * moveSpeed * 10f * airMultiplier, ForceMode.Force);

        if (moveDirection == Vector3.zero)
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

    private IEnumerator Dash(Vector3 direction)
    {
        canDash = false;
        isDashing = true;

        // guarda estado anterior
        float originalDrag = rigidbody.drag;
        bool originalUseGravity = rigidbody.useGravity;
        float savedY = rigidbody.velocity.y;

        // desliga gravidade pra dash ficar "limpo"
        rigidbody.useGravity = false;
        rigidbody.drag = 0f;

        // aplica dash (mantendo componente Y)
        Vector3 dashVel = new Vector3(direction.x, 0f, direction.z).normalized * dashForce;
        rigidbody.velocity = new Vector3(dashVel.x, savedY, dashVel.z);

        float endTime = Time.time + dashDuration;
        while (Time.time < endTime)
        {
            // garante velocidade constante enquanto dashar
            Vector3 v = rigidbody.velocity;
            rigidbody.velocity = new Vector3(dashVel.x, v.y, dashVel.z);
            yield return null;
        }

        // restaura estado
        rigidbody.useGravity = originalUseGravity;
        rigidbody.drag = originalDrag;
        isDashing = false;

        // pequeno delay antes do cooldown começar a contar (já contamos na espera abaixo)
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}

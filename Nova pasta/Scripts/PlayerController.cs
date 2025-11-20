using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator playerAnim;
    public CharacterController controller;
    public Transform cam;
    public float speed = 6f;
    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;

    public float jumpSpeed = 8.0f;
    public float gravity = 20.0f;
    private float verticalVelocity = 0f;

    [Header("Dash Settings")]
    public bool DashGear = false;          // controla se o dash está habilitado
    private bool canDash = true;
    private bool isDashing = false;
    public float dashingPower = 24f;       // velocidade do dash (m/s)
    public float dashingTime = 0.2f;       // duração do dash (s)
    public float dashingCooldown = 1f;     // cooldown do dash (s)

    private bool ignoreGravityDuringDash = false;

    void Start()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        playerAnim = GetComponent<Animator>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // iniciar dash — só se DashGear estiver ativo
        if (DashGear && Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            StartCoroutine(Dash());
        }

        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

        // movimentação normal (somente se não estiver dashando)
        if (!isDashing)
        {
            if (inputDir.magnitude > 0.1f)
            {
                float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
                transform.rotation = Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                controller.Move(moveDir.normalized * speed * Time.deltaTime);
            }
        }

        // atualiza parâmetro Speed do Animator
        Vector3 horVel = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
        float Speed = horVel.magnitude;
        playerAnim.SetFloat("Speed", Speed);

        // gravidade / grounded
        if (controller.isGrounded)
        {
            verticalVelocity = -gravity * Time.deltaTime;
            playerAnim.SetBool("isGrounded", true);
        }
        else
        {
            playerAnim.SetBool("isGrounded", false);
            if (!ignoreGravityDuringDash)
            {
                verticalVelocity -= gravity * Time.deltaTime;
            }
        }

        // pulo
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            playerAnim.SetTrigger("Jump_Trig");
            verticalVelocity = jumpSpeed;
        }

        // aplicar movimento vertical
        controller.Move(new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime);
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        // salva e zera velocidade vertical
        float savedVertical = verticalVelocity;
        verticalVelocity = 0f;
        ignoreGravityDuringDash = true;

        // calcula direção do dash
        Vector3 inputDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized;
        Vector3 dashDir;
        if (inputDir.magnitude > 0.1f)
            dashDir = Quaternion.Euler(0f, cam.eulerAngles.y, 0f) * inputDir;
        else
            dashDir = transform.forward;

        float endTime = Time.time + dashingTime;
        while (Time.time < endTime)
        {
            controller.Move(dashDir.normalized * dashingPower * Time.deltaTime);
            yield return null;
        }

        // restaura vertical/gravity
        verticalVelocity = savedVertical;
        ignoreGravityDuringDash = false;
        isDashing = false;

        // cooldown
        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;
    }
}

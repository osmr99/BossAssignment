using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    PlayerAttack playerAttack;
    public Player_Inputs playerInputs;
    [SerializeField] Animator anim;
    [SerializeField] CharacterController cc;
    [SerializeField] Transform _cam;
    bool lockMouse = true;
    PlayerHealthScript healthScript;

    [Header("Movement")]
    public float moveSpeed = 6f;
    [SerializeField] private float turnSmoothVelocity;
    public float turnSpeed = 0.1f;
    [SerializeField] Vector2 moveInput;

    [Header("Player Gravity")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float playerGravity = -12;

    [Header("Booleans")]
    [SerializeField] private bool isGrounded;
    [SerializeField] private bool canDodge;

    public float dodgeCooldown;
    float elapsedTime;
    float percentageComplete;
    [SerializeField] Image dodgeBar;

    private void Awake()
    {
        playerInputs = new Player_Inputs();
        playerAttack = GetComponent<PlayerAttack>();
        cc = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
        _cam = Camera.main.transform;
        healthScript = GetComponent<PlayerHealthScript>();
    }

    private void OnEnable() => playerInputs.Enable();

    private void OnDisable() => playerInputs.Disable();

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);
        HandleInputs();
        HandleMovement();

        if(Keyboard.current.altKey.wasPressedThisFrame)
            lockMouse = !lockMouse;

        if (lockMouse)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (healthScript.isDead)
            OnDisable();

        if(!canDodge)
        {
            percentageComplete = elapsedTime / dodgeCooldown;
            dodgeBar.fillAmount = Mathf.Lerp(0, 1, percentageComplete);
        }
    }

    void HandleInputs()
    {
        if(!playerAttack.isAttacking)
            moveInput = playerInputs.Player.Move.ReadValue<Vector2>();
        else
            moveInput = Vector2.zero;

        if (!playerAttack.isAttacking && playerInputs.Player.Dodge.triggered && canDodge)
        {
            canDodge = false;
            StartCoroutine(Dodging());
        }
            
    }

    void HandleMovement()
    {
        Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y).normalized;
        anim.SetFloat("Speed", moveDirection.magnitude, 0.15f, Time.deltaTime);
        
        float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg + _cam.eulerAngles.y;
        float _angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSpeed);
        
        Vector3 newDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

        if (moveInput.magnitude < 0.1f)
            newDirection = Vector3.zero;
        else
            transform.rotation = Quaternion.Euler(0f, _angle, 0f);
        cc.Move(newDirection * moveSpeed * Time.deltaTime);
    }

    IEnumerator Dodging()
    {
        elapsedTime = 0;
        dodgeBar.fillAmount = 0;
        anim.SetTrigger("Dodge");
        healthScript.invTimeReal = healthScript.invTime / 2f;
        yield return new WaitForSeconds(dodgeCooldown);
        canDodge = true;
    }
}

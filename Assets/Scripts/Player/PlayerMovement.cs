using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public bool isMoving { get; private set; } = false;
    public Vector2 movement { get; private set; }

    private AudioSource stepAudioSource;
    private Animator animator;
    private Rigidbody2D rb;
    private PlayerInputActions inputActions;
    private bool canMove = true;

    private void Awake()
    {
        stepAudioSource = GetComponent<AudioSource>();
        inputActions = new PlayerInputActions();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Move.performed += OnPlayerMove;
        inputActions.Player.Move.canceled += OnPlayerMove;
    }

    private void OnDisable()
    {
        inputActions.Player.Move.performed -= OnPlayerMove;
        inputActions.Player.Move.canceled -= OnPlayerMove;
        inputActions.Disable();
    }

    private void Start()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnLevelComplete += OnLevelEnd_EventHandler;
            LevelManager.Instance.OnGameOver += OnLevelEnd_EventHandler;
        }

        if (PauseMenuManager.Instance != null)
        {
            PauseMenuManager.Instance.GamePaused += OnGamePaused_EventHandler;
            PauseMenuManager.Instance.GameResumed += OnGameResumed_EventHandler;
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnPlayerMove(InputAction.CallbackContext context)
    {
        if (!canMove)
        {
            return;
        }

        animator.SetBool("isWalking", true);

        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("lastInputX", movement.x);
            animator.SetFloat("lastInputY", movement.y);
        }

        movement = context.ReadValue<Vector2>();
        movement.Normalize();

        animator.SetFloat("inputX", movement.x);
        animator.SetFloat("inputY", movement.y);

        if (movement != Vector2.zero)
        {
            isMoving = true;
            stepAudioSource.enabled = true;
        }
        else
        {
            isMoving = false;
            stepAudioSource.enabled = false;
        }
    }

    private void OnLevelEnd_EventHandler(object sender, EventArgs e)
    {
        canMove = false;
        animator.SetBool("isWalking", false);
        animator.SetFloat("lastInputX", movement.x);
        animator.SetFloat("lastInputY", movement.y);
        movement = Vector2.zero;
    }

    private void OnGamePaused_EventHandler(object sender, EventArgs e)
    {
        canMove = false;
        animator.SetFloat("lastInputX", movement.x);
        animator.SetFloat("lastInputY", movement.y);
        movement = Vector2.zero;
    }

    private void OnGameResumed_EventHandler(object sender, EventArgs e)
    {
        canMove = true;
        animator.SetBool("isWalking", false);
    }
}

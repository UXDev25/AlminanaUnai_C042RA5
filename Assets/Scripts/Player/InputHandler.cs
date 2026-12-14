using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class InputHandler : MonoBehaviour
{
	public Vector2 MoveInput { get; private set; }
	public bool IsSprinting { get; private set; }

	// -- EVENTS --

	public static event Action JumpPressed;
	public static event Action CrouchPressed;
	public static event Action DiePressed;
	public static event Action InteractPressed;

	//
	public InputAction moveAction;
	public InputAction sprintAction;
	public InputAction jumpAction;
	public InputAction crouchAction;
	public InputAction dieAction;
	public InputAction interactAction;

	private void Awake() 
	{
		Cursor.lockState = CursorLockMode.Locked;
		moveAction = InputSystem.actions.FindAction("Move");
		jumpAction = InputSystem.actions.FindAction("Jump");
		crouchAction = InputSystem.actions.FindAction("Crouch");
		dieAction = InputSystem.actions.FindAction("Die");
		sprintAction = InputSystem.actions.FindAction("Sprint");
	}

	private void OnEnable()
	{
		moveAction.performed += OnMove;
		moveAction.canceled += OnMove;
		sprintAction.performed += OnSprint;
		sprintAction.canceled += OnSprint;
		jumpAction.performed += OnJump;
		crouchAction.performed += OnCrouch;
		dieAction.performed += OnDie;
		interactAction.performed += OnInteract;
	}

	private void OnDisable()
	{
		moveAction.performed -= OnMove;
		moveAction.canceled -= OnMove;
		sprintAction.performed -= OnSprint;
		sprintAction.canceled -= OnSprint;
		jumpAction.performed -= OnJump;
		crouchAction.performed -= OnCrouch;
		dieAction.performed -= OnDie;
		interactAction.performed -= OnInteract;
	}

	public void OnMove(InputAction.CallbackContext context) 
	{
		MoveInput = context.ReadValue<Vector2>();
		print(MoveInput);
	} 

	public void OnSprint(InputAction.CallbackContext context)
	{
		if (context.performed) IsSprinting = true;
		if (context.canceled) IsSprinting = false;
	}

	public void OnJump(InputAction.CallbackContext context)
	{
		JumpPressed?.Invoke();
	}

	public void OnCrouch(InputAction.CallbackContext context)
	{
		if (context.performed) IsSprinting = true;
		if (context.canceled) IsSprinting = false;
	}

	public void OnDie(InputAction.CallbackContext context)
	{
		DiePressed?.Invoke();
	}

	public void OnInteract(InputAction.CallbackContext context)
	{
		InteractPressed?.Invoke();
	}
}

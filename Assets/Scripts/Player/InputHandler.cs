using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
	private PlayerController playerController;

	public Vector2 MoveInput { get; private set; }
	public Vector2 LookInput { get; private set; }
	public bool IsSprinting { get; private set; }

	// -- EVENTS --
	public InputAction moveAction;
	public InputAction jumpAction;
	public InputAction crouchAction;

	private void Start() 
	{
		playerController = GetComponent<PlayerController>();

		moveAction = InputSystem.actions.FindAction("Move");
		jumpAction = InputSystem.actions.FindAction("Jump");
		crouchAction = InputSystem.actions.FindAction("Crouch");
	}

	private void OnEnable()
	{
		moveAction.performed += OnMove;
		moveAction.canceled += OnMove;
		jumpAction.performed += OnJump;
		crouchAction.performed += OnCrouch;
	}


	public void OnMove(InputAction.CallbackContext context) => MoveInput = context.ReadValue<Vector2>();
	
	public void OnLook(InputAction.CallbackContext context) => LookInput = context.ReadValue<Vector2>();

	public void OnSprint(InputAction.CallbackContext context)
	{
		if (context.started)
		{
			IsSprinting = true;
		}
		else if (context.canceled)
		{
			IsSprinting = false;
		}
	}

	public void OnJump(InputAction.CallbackContext context)
	{
		if (playerController.IsGrounded) playerController.Jump();
	}

	public void OnCrouch(InputAction.CallbackContext context)
	{
		playerController.IsCrouching =! playerController.IsCrouching;
	}

	/*public void OnInteract(InputAction.CallbackContext context)
	{
		if (context.performed && hittedObjectInfo.collider != null && !inventory.IsItemOnHand())
		{
			if (hittedObjectInfo.collider.TryGetComponent<InteractiveItem>(out var interactive))
			{
				interactive.Interact(this);
			}
		}
		else if (context.performed && hittedObjectInfo.collider != null && inventory.IsItemOnHand())
		{
			print("...las. Se oyen tan solas...");
			inventory?.Placing();
		}
	}

	

	
	*/


}

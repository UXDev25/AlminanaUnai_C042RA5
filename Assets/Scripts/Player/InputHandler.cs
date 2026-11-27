using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
	private PlayerController playerController;

	public Vector2 MoveInput { get; private set; }
	public Vector2 LookInput { get; private set; }

	public bool JumpPressed { get; private set; }   
	public bool IsSprinting { get; private set; }
	public bool IsCrouching { get; private set; }

	public void OnMove(InputAction.CallbackContext context) => MoveInput = context.ReadValue<Vector2>();
	
	public void OnLook(InputAction.CallbackContext context) => LookInput = context.ReadValue<Vector2>();
	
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

	public void OnCrouch(InputAction.CallbackContext context)
	{
		if (context.started)
		{
			IsCrouching = true;
		}
		else if (context.canceled)
		{
			IsCrouching = false;
		}

	}

	public void OnJump(InputAction.CallbackContext context)
	{
		//JUMPMECANIC
	}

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
	}*/

}

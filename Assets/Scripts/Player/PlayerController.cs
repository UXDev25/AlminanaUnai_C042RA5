using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Windows;

public class PlayerController : MonoBehaviour
{
	// -- COMPONENTS --
	CharacterController controller;
	private InputHandler input;

    // -- VARIABLES --

    public float VerticalSpeed { get; private set; }
	[SerializeField] float gravity = -16f;

	private Vector3 MoveDirection;
	[SerializeField] float maxSpeed = 15f;
	[SerializeField] float acceleration = 0.5f;
	[SerializeField] float deceleration = 1f;

	public float realSpeed { get; private set; }
	public bool IsCrouching { get; private set; }
	public bool IsGrounded { get; private set; }


	private void OnEnable()
    {
        InputHandler.CrouchPressed += 
    }

    private void OnDisable()
    {
        
    }

	void Start()
	{
		controller = GetComponent<CharacterController>();
		input = GetComponent<InputHandler>();
	}

	void Update()
    {
		ApplyGravity();
		MoveDirection = GetMoveDirection();
		Vector3 velocity = MoveDirection * maxSpeed;
		realSpeed = velocity.magnitude;
		velocity.y = VerticalSpeed;
		controller.Move(velocity * Time.deltaTime);
		
	}

	private void ApplyGravity()
	{
		if (controller.isGrounded && VerticalSpeed < 0f)
			VerticalSpeed = -2f;

		VerticalSpeed += gravity * Time.deltaTime;
	}

	private Vector3 GetMoveDirection()
	{
		Vector2 inputValue = input.MoveInput;

		// Només la part horitzontal de la càmera
		Vector3 forward = Camera.main.transform.forward;
		forward.y = 0f;
		forward.Normalize();
		Vector3 right = Camera.main.transform.right;
		right.y = 0f;
		right.Normalize();

		Vector3 direction = forward * inputValue.y + right * inputValue.x;
		return Vector3.ClampMagnitude(direction, 1f);
	}


	public void OnJump() 
	{
	
	} 
	public void OnMove() 
	{ 
	
	}


}

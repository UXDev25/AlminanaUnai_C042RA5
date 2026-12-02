using UnityEngine;

public class PlayerController : MonoBehaviour
{
	// -- COMPONENTS --


	// -- VARIABLES --

	public bool IsCrouching { get; set; }
	public bool IsGrounded { get; private set; }
	void Start()
    {
    }

    void Update()
    {
        
    }

	public void Jump() 
	{
	
	}

	/*void CamMove()
	{
		float horCam = playerInputs.cameraAction.ReadValue<Vector2>().x;
		float VerCam = cameraAction.ReadValue<Vector2>().y;

		if (horCam != 0)
		{
			Quaternion spin = Quaternion.Euler(0, horCam * lm.playerData.sensibility, 0);
			rb.MoveRotation(rb.rotation * spin);
		}

		if (VerCam != 0 && (lm.wheelController.currentWheelState == EWheelState.normal || (lm.wheelController.currentWheelState == EWheelState.maxDown && VerCam > 0) ||
		   (lm.wheelController.currentWheelState == EWheelState.maxUp && VerCam < 0)))
		{
			cameraHolder.Rotate(Vector3.left * VerCam * lm.playerData.sensibility);
			float angle = (cameraHolder.localEulerAngles.x - VerCam * lm.playerData.sensibility + 360) % 360;

			if (angle > 180)
			{
				angle -= 360;
			}

			angle = Mathf.Clamp(angle, -90, 90);
			cameraHolder.localEulerAngles = Vector3.right * angle;
		}
	}*/
}

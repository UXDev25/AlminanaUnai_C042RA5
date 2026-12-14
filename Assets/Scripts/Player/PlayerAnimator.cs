
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private PlayerController controller;
    private Animator animator;
    void Start()
    {
        animator = transform.GetChild(0).GetComponent<Animator>();
        controller = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        InputHandler.JumpPressed += OnJumpStarted;
		InputHandler.DiePressed += OnDie;
	}

    private void OnDisable()
    {
		InputHandler.JumpPressed -= OnJumpStarted;
		InputHandler.DiePressed -= OnDie;
	}
    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("Speed", controller.realSpeed);
        animator.SetFloat("VSpeed", controller.VerticalSpeed);
        animator.SetBool("IsCrouching", controller.IsCrouching);
        animator.SetBool("IsGrounded", controller.IsGrounded);
    }

    private void OnJumpStarted() => animator.SetTrigger("Jump"); 
	private void OnDie() => animator.SetTrigger("Die");
}

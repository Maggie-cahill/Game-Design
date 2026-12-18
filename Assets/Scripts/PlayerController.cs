using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2.5f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float speedSmoothing = 10f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.2f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private InputActionReference movementAction;

    private CharacterController controller;
    private Animator animator;
    private float verticalVelocity;
    private float currentSpeed;

    

    private void Awake() {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (cameraTransform == null && Camera.main != null) {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Update() {
        Debug.Log(movementAction == null ? "No action assigned" : movementAction.action.ReadValue<Vector2>().ToString());
        Vector3 movementDirection = ReadCameraRelativeDirection();
        ApplyRotation(movementDirection);
        ApplyGravity();

        float targetSpeed = walkSpeed * movementDirection.magnitude;
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, speedSmoothing * Time.deltaTime);

        Vector3 velocity = movementDirection.normalized * currentSpeed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        updateAnimator();
    }

    private Vector3 ReadCameraRelativeDirection() {
        if(movementAction == null || cameraTransform == null) {
            return Vector3.zero;
        }

        Vector2 input = movementAction.action.ReadValue<Vector2>();

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.y + right * input.x;

        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void ApplyRotation(Vector3 movementDirection)
    {
        Vector3 flatForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);
        if (flatForward.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(flatForward, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    private void ApplyGravity() {
        if(controller.isGrounded && verticalVelocity < 0f) {
            verticalVelocity = -2f;
        } else {
            verticalVelocity += gravity * Time.deltaTime;
        }
    }

    private void OnEnable() {
        if (movementAction != null) {
            movementAction.action.Enable();
        }
    }

    private void OnDisable() {
        if (movementAction != null) {
            movementAction.action.Disable();
        }
    }

    private void updateAnimator() {
        if (animator == null) {
            return;
        }

        animator.SetFloat("Speed", currentSpeed);
        animator.SetFloat("MotionSpeed", 1f);
        animator.SetBool("Grounded", controller.isGrounded);
    }

    private void OnFootstep(AnimationEvent animationEvent)
    {
        // Footstep sounds can be added here later
    }

    private void OnLand(AnimationEvent animationEvent)
    {
        // Landing sounds can be added here later
    }
}

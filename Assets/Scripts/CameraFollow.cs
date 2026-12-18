using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Input")]
    [SerializeField] private InputActionReference lookAction;

    [Header("Position Settings")]
    [SerializeField] private float eyeHeight = 1.6f;
    [SerializeField] private float forwardOffset = .15f;
    

    [Header("Look Settings")]
    [SerializeField] private float sensitivity = 2f;
    [SerializeField] private float minPitch =-80f;
    [SerializeField] private float maxPitch = 80f;


    private float yaw;
    private float pitch;

    private void Start() {
        if (target != null)
        {
            yaw = target.eulerAngles.y;
        }

       

       Cursor.lockState = CursorLockMode.Locked;
       Cursor.visible = false;
    }

    private void OnEnable()
    {
        if(lookAction != null)
        {
            lookAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (lookAction != null)
        {
            lookAction.action.Disable();
        }
    }

    private void LateUpdate() {
        if (Time.timeScale == 0f) return;
        if (target == null) {
            return;
        }

        if (lookAction == null) {
            return;
        }

        Vector2 look = lookAction.action.ReadValue<Vector2>();
        yaw += look.x * sensitivity;
        pitch -= look.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        


        transform.position = target.position + Vector3.up * eyeHeight + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * forwardOffset;
        transform.rotation = rotation;
    }
}
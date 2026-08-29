using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraEffects : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference moveAction;

    [Header("Head Bob")]
    [SerializeField] private float bobFrequency = 8f;
    [SerializeField] private float bobAmplitude = 0.025f;

    [Header("Sway")]
    [SerializeField] private float swayAmount = 0.03f;
    [SerializeField] private float maxSway = 2f;
    [SerializeField] private float swaySmoothness = 10f;

    [Header("Recovery")]
    [SerializeField] private float positionSmoothness = 12f;

    private Vector3 defaultPosition;
    private Quaternion defaultRotation;

    private float bobTimer;
    private Quaternion currentSwayRotation = Quaternion.identity;

    private void Awake()
    {
        defaultPosition = transform.localPosition;
        defaultRotation = transform.localRotation;
    }

    private void LateUpdate()
    {
        HandleHeadBob();
        HandleSway();
    }

    private void HandleHeadBob()
    {
        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
        bool isMoving = moveInput.sqrMagnitude > 0.01f;

        Vector3 targetPosition = defaultPosition;

        if (isMoving)
        {
            bobTimer += Time.deltaTime * bobFrequency;

            float horizontalBob = Mathf.Cos(bobTimer * 0.5f) * bobAmplitude * 0.6f;
            float verticalBob = Mathf.Sin(bobTimer) * bobAmplitude;

            targetPosition += new Vector3(horizontalBob, verticalBob, 0f);
        }
        else
        {
            bobTimer = 0f;
        }

        float t = 1f - Mathf.Exp(-positionSmoothness * Time.deltaTime);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, t);
    }

    private void HandleSway()
    {
        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();

        float pitch = Mathf.Clamp(-lookInput.y * swayAmount, -maxSway, maxSway);
        float yaw = Mathf.Clamp(lookInput.x * swayAmount, -maxSway, maxSway);
        float roll = Mathf.Clamp(-lookInput.x * swayAmount * 0.5f, -maxSway, maxSway);

        Quaternion targetRotation = Quaternion.Euler(pitch, yaw, roll);

        float t = 1f - Mathf.Exp(-swaySmoothness * Time.deltaTime);

        currentSwayRotation = Quaternion.Slerp(currentSwayRotation, targetRotation, t);
        transform.localRotation = defaultRotation * currentSwayRotation;
    }
}
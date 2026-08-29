using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraEffects : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;

    [Header("Head Bob")]
    [SerializeField] private float bobFrequency = 8f;
    [SerializeField] private float bobAmplitude = 0.025f;

    [Header("Recovery")]
    [SerializeField] private float positionSmoothness = 12f;

    private Vector3 defaultPosition;
    private float bobTimer;

    private void Awake()
    {
        defaultPosition = transform.localPosition;
    }

    private void LateUpdate()
    {
        HandleHeadBob();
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

        float t = 1f - Mathf.Exp(-positionSmoothness * Time.deltaTime);

        transform.localPosition =
            Vector3.Lerp(transform.localPosition, targetPosition, t);
    }
}
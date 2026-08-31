using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject _target;
    [SerializeField] private bool _autoPossess = true;
    [SerializeField] private Transform _cameraHolder;
    [SerializeField] private float _lookSensitivity = 0.1f;
    [SerializeField] private float _pitchMin = -80f;
    [SerializeField] private float _pitchMax = 80f;

    private CharacterMovement _characterMovement;

    private float _yaw;
    private float _pitch;

    private bool _possessed;

    private void Start()
    {
        if (_autoPossess && _target != null)
            Possess(_target);
    }

    public void Possess(GameObject target)
    {
        _target = target;

        if (target != null &&
            target.TryGetComponent(out CharacterMovement characterMovement))
        {
            _characterMovement = characterMovement;
            _possessed = true;

            Debug.Log($"Possessed {target.name}");
        }
        else
        {
            _characterMovement = null;
            _possessed = false;

            Debug.LogError("PlayerController failed to possess CharacterMovement!");
        }
    }

    private void Update()
    {
        if (!_possessed || _characterMovement == null)
            return;

        if (MenuManager.Instance != null && MenuManager.Instance.IsPaused)
        {
            _characterMovement.SetMoveInput(Vector3.zero);
            return;
        }

        HandleMovement();
        HandleCamera();
    }

    private void HandleMovement()
    {
        if (Keyboard.current == null)
            return;

        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed) input.y += 1f;
        if (Keyboard.current.sKey.isPressed) input.y -= 1f;
        if (Keyboard.current.dKey.isPressed) input.x += 1f;
        if (Keyboard.current.aKey.isPressed) input.x -= 1f;

        input = Vector2.ClampMagnitude(input, 1f);

        Quaternion yawRotation = Quaternion.Euler(0f, _yaw, 0f);

        Vector3 forward = yawRotation * Vector3.forward;
        Vector3 right = yawRotation * Vector3.right;

        Vector3 moveInput =
            forward * input.y +
            right * input.x;

        _characterMovement.SetMoveInput(moveInput);
        _characterMovement.SetLookDirection(forward);
    }

    private void HandleCamera()
    {
        if (_cameraHolder == null || Mouse.current == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        _yaw += mouseDelta.x * _lookSensitivity;
        _pitch -= mouseDelta.y * _lookSensitivity;

        _pitch = Mathf.Clamp(_pitch, _pitchMin, _pitchMax);

        Quaternion yawRotation = Quaternion.Euler(0f, _yaw, 0f);

        _cameraHolder.rotation =
            yawRotation * Quaternion.Euler(_pitch, 0f, 0f);
    }
}
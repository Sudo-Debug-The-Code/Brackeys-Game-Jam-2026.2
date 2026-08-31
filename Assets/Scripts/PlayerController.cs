using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject _target;
    [SerializeField] private bool _autoPossess = true;
    [SerializeField] private Transform _cameraHolder;
    [SerializeField] private float _lookSensitivity = 2f;
    [SerializeField] private float _pitchMin = -80f;
    [SerializeField] private float _pitchMax = 80f;

    private float _yaw;
    private float _pitch;

    private Camera _mainCamera;
    private CharacterMovement _characterMovement;

    private Vector2 _lookInput;
    private Vector2 _moveInput;
    private bool _possessed = false;

    void Start()
    {
        _mainCamera = Camera.main;

        if (_autoPossess && _target != null)
            Possess(_target);
    }

    public void Possess(GameObject target)
    {
        _target = target;

        if (target.TryGetComponent(out CharacterMovement characterMovement))
        {
            _characterMovement = characterMovement;
            _possessed = true;

            Debug.Log($"{gameObject.name} possessed {target.name}", target);
        }
        else
        {
            Debug.LogWarning($"{gameObject.name} failed to possess {target.name}", target);

            _characterMovement = null;
            _possessed = false;
        }
    }

    public void Depossess()
    {
        _characterMovement = null;
        _possessed = false;
    }

    public void OnLook(InputValue value)
    {
        if (MenuManager.Instance != null && MenuManager.Instance.IsPaused)
        {
            _lookInput = Vector2.zero;
            return;
        }

        _lookInput = value.Get<Vector2>();
    }

    public void OnMove(InputValue value)
    {
        if (MenuManager.Instance != null && MenuManager.Instance.IsPaused)
        {
            _moveInput = Vector2.zero;
            return;
        }

        _moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (MenuManager.Instance != null && MenuManager.Instance.IsPaused)
            return;

        _characterMovement?.StartJump();
    }

    void Update()
    {
        if (MenuManager.Instance != null && MenuManager.Instance.IsPaused)
        {
            _lookInput = Vector2.zero;
            _moveInput = Vector2.zero;

            if (_characterMovement != null)
                _characterMovement.SetMoveInput(Vector3.zero);

            return;
        }

        if (!_possessed)
            return;

        _yaw += _lookInput.x * _lookSensitivity;
        _pitch = Mathf.Clamp(
            _pitch - _lookInput.y * _lookSensitivity,
            _pitchMin,
            _pitchMax
        );

        Quaternion yawRotation = Quaternion.Euler(0f, _yaw, 0f);

        _cameraHolder.rotation =
            yawRotation * Quaternion.Euler(_pitch, 0f, 0f);

        Vector3 forward = yawRotation * Vector3.forward;
        Vector3 right = yawRotation * Vector3.right;

        Vector3 moveInput =
            forward * _moveInput.y +
            right * _moveInput.x;

        _characterMovement.SetMoveInput(moveInput);
        _characterMovement.SetLookDirection(forward);
    }
}
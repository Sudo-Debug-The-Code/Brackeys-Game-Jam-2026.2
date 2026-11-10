using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshAgent))]
public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private MovementAttributes _movementAttributes;
    [SerializeField] private Transform _orientation;
    [SerializeField] private Transform _raycastTransform;
    [SerializeField] private FootstepController footstepController;
    [SerializeField] private float _impairmentDuration = 8f;
    [SerializeField] private float _slowMultiplier = 0.5f;
    [SerializeField] private float _slowFootstepInterval = 1.2f;
    [SerializeField] private float _boostFootstepInterval = 0.4f;
    [SerializeField] private bool _flipFacing;

    public MovementAttributes MovementAttributes => _movementAttributes;
    public bool IsGrounded { get; private set; } = true;
    public bool IsFudgeGrounded => Time.timeSinceLevelLoad < _lastGroundedTime + MovementAttributes.GroundedFudgeTime;
    public Vector3 GroundNormal { get; private set; } = Vector3.up;
    public Vector3 MoveInput { get; private set; }
    public Vector3 LocalMoveInput { get; private set; }
    public Vector3 LookDirection { get; private set; }
    public bool CanMove { get; set; } = true;
    public float MoveSpeedMultiplier { get; set; } = 1f;
    public float TurnSpeedMultiplier { get; set; } = 1f;
    public float ForcedMovement { get; set; }
    public bool HasMoveInput => MoveInput.magnitude > 0.2f;
    public Vector2 RawMoveInput;

    private Rigidbody _rigidbody;
    private NavMeshAgent _navMeshAgent;
    private float _lastGroundedTime = -Mathf.Infinity;
    private bool _invertControl;
    private bool _isTouchingPlayer;
    private bool _speedBoostActive;
    private bool _slowImpairmentActive;
    private float _normalFootstepInterval;
    private Coroutine _speedBoostCoroutine;
    private Coroutine _slowImpairmentCoroutine;
    private Coroutine _confuseImpairmentCoroutine;

    public Vector3 Velocity { get => _rigidbody.linearVelocity; private set => _rigidbody.linearVelocity = value; }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
        if (footstepController == null) footstepController = GetComponentInChildren<FootstepController>();
        if (footstepController != null) _normalFootstepInterval = footstepController.stepInterval;
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
        _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        _rigidbody.useGravity = false;
        _movementAttributes.TurnSpeed = 0;

        if (_navMeshAgent != null)
        {
            _navMeshAgent.updatePosition = false;
            _navMeshAgent.updateRotation = false;

            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                _navMeshAgent.Warp(hit.position);
        }

        LookDirection = transform.forward;
    }

    public void SetMoveInput(Vector3 input)
    {
        if (_invertControl) input = -input;
        Vector3 flattened = input.Flatten();
        MoveInput = Vector3.ClampMagnitude(flattened, 1f);
        LocalMoveInput = transform.InverseTransformDirection(MoveInput);
    }

    public void SetLookDirection(Vector3 direction)
    {
        if (direction.magnitude < 0.05f) return;
        LookDirection = direction.Flatten().normalized;
    }

    public void FaceDirection(Vector3 direction)
    {
        Vector3 flat = direction;
        flat.y = 0f;
        if (flat.sqrMagnitude < 0.01f) return;

        LookDirection = flat.normalized;
        Quaternion rot = GetFacingRotation(LookDirection);
        transform.rotation = rot;
        _rigidbody.MoveRotation(rot);
    }

    private Quaternion GetFacingRotation(Vector3 dir)
    {
        Vector3 face = _flipFacing ? -dir : dir;
        if (face.sqrMagnitude < 0.01f) face = transform.forward;
        return Quaternion.LookRotation(face, Vector3.up);
    }

    public bool MoveTo(Vector3 pos)
    {
        if (_navMeshAgent == null || !_navMeshAgent.enabled || !_navMeshAgent.isOnNavMesh)
            return false;

        if (PositionReached(pos)) return true;

        FaceDirection(pos - transform.position);

        if (Vector3.Distance(_navMeshAgent.destination, pos) > 0.1f)
            _navMeshAgent.SetDestination(pos);

        return false;
    }

    public bool PositionReached(Vector3 pos)
    {
        Vector3 myPos = transform.position.Flatten();
        Vector3 targetPos = pos.Flatten();
        return Vector3.Distance(myPos, targetPos) < MovementAttributes.StoppingDistance;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        _isTouchingPlayer = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        _isTouchingPlayer = false;
    }

    public void Stop()
    {
        if (_navMeshAgent != null && _navMeshAgent.isOnNavMesh)
            _navMeshAgent.ResetPath();

        SetMoveInput(Vector3.zero);
    }

    public void SpeedBoost()
    {
        if (_speedBoostCoroutine != null) StopCoroutine(_speedBoostCoroutine);
        _speedBoostCoroutine = StartCoroutine(StartSpeedBoost());
    }

    private IEnumerator StartSpeedBoost()
    {
        _speedBoostActive = true;
        UpdateSpeedMultiplier();
        UpdateFootstepInterval();
        float timer = 0f;
        while (timer < _movementAttributes.SpeedBoostDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        _speedBoostActive = false;
        UpdateSpeedMultiplier();
        UpdateFootstepInterval();
        _speedBoostCoroutine = null;
    }

    private void UpdateSpeedMultiplier()
    {
        float multiplier = 1f;
        if (_speedBoostActive) multiplier *= _movementAttributes.SpeedBoostMultiplier;
        if (_slowImpairmentActive) multiplier *= _slowMultiplier;
        MoveSpeedMultiplier = multiplier;
    }

    private void UpdateFootstepInterval()
    {
        if (footstepController == null) return;
        if (_speedBoostActive) footstepController.stepInterval = _boostFootstepInterval;
        else if (_slowImpairmentActive) footstepController.stepInterval = _slowFootstepInterval;
        else footstepController.stepInterval = _normalFootstepInterval;
    }

    public void StartJump() { }

    private void FixedUpdate()
    {
        bool enemyPathing = _navMeshAgent != null && _navMeshAgent.enabled && _navMeshAgent.isOnNavMesh && _navMeshAgent.hasPath;

        if (enemyPathing)
        {
            if (_navMeshAgent.pathPending && _navMeshAgent.remainingDistance <= MovementAttributes.StoppingDistance)
            {
                Stop();
            }
            else
            {
                Vector3 desiredDir = _navMeshAgent.desiredVelocity;
                desiredDir.y = 0f;

                if (desiredDir.magnitude > 0.15f)
                {
                    Vector3 normalizedDir = desiredDir.normalized;
                    SetMoveInput(normalizedDir);
                    SetLookDirection(normalizedDir);
                }
            }
        }

        if (_navMeshAgent != null && _navMeshAgent.enabled &&
            NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            _navMeshAgent.nextPosition = hit.position;
        }

        if (_isTouchingPlayer)
        {
            Vector3 horizontal = Velocity;
            horizontal.y = 0f;
            Velocity -= horizontal;
        }

        Vector3 input = MoveInput;
        if (ForcedMovement > 0f) input = transform.forward * ForcedMovement;
        Vector3 right = Vector3.Cross(transform.up, input);
        Vector3 forward = Vector3.Cross(right, GroundNormal);
        Vector3 targetVelocity = forward * (MovementAttributes.Speed * MoveSpeedMultiplier);
        Vector3 velocityDiff = targetVelocity.Flatten() - Velocity.Flatten();
        float control = IsGrounded ? 1f : MovementAttributes.AirControl;
        if (!IsGrounded) control *= MoveInput.magnitude;
        Vector3 acceleration = velocityDiff * (MovementAttributes.Acceleration * control);
        acceleration += GroundNormal * MovementAttributes.Gravity;
        _rigidbody.AddForce(acceleration, ForceMode.Acceleration);

        if (IsGrounded || MovementAttributes.AirTurning)
        {
            if (enemyPathing)
            {
                Vector3 walkDir = Velocity;
                walkDir.y = 0f;
                if (walkDir.magnitude > 0.15f)
                    LookDirection = walkDir.normalized;
                else if (MoveInput.magnitude > 0.15f)
                    LookDirection = MoveInput.normalized;

                if (LookDirection.sqrMagnitude > 0.01f)
                    _rigidbody.MoveRotation(GetFacingRotation(LookDirection));
            }
            else if (LookDirection.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(LookDirection);
                Quaternion rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * MovementAttributes.TurnSpeed * TurnSpeedMultiplier);
                _rigidbody.MoveRotation(rotation);
            }
        }
    }

    private void Update()
    {
        IsGrounded = CheckGrounded();
        if (!CanMove)
        {
            SetMoveInput(Vector3.zero);
            SetLookDirection(transform.forward);
        }
    }

    private bool CheckGrounded()
    {
        Vector3 start = _raycastTransform.TransformPoint(MovementAttributes.GroundCheckStart);
        Vector3 end = _raycastTransform.TransformPoint(MovementAttributes.GroundCheckEnd);
        Vector3 diff = end - start;
        Vector3 dir = diff.normalized;
        float distance = diff.magnitude;

        if (Physics.SphereCast(start, MovementAttributes.GroundCheckRadius, dir, out RaycastHit hit, distance, MovementAttributes.GroundMask))
        {
            bool angleValid = Vector3.Angle(Vector3.up, hit.normal) < MovementAttributes.MaxSlopeAngle;
            if (angleValid)
            {
                _lastGroundedTime = Time.timeSinceLevelLoad;
                GroundNormal = hit.normal;
                return true;
            }
        }

        GroundNormal = Vector3.up;
        return false;
    }

    public void OnImpairmentSlow()
    {
        if (_slowImpairmentCoroutine != null) StopCoroutine(_slowImpairmentCoroutine);
        _slowImpairmentCoroutine = StartCoroutine(SlowImpairmentRoutine());
    }

    private IEnumerator SlowImpairmentRoutine()
    {
        _slowImpairmentActive = true;
        UpdateSpeedMultiplier();
        UpdateFootstepInterval();
        yield return new WaitForSeconds(_impairmentDuration);
        _slowImpairmentActive = false;
        UpdateSpeedMultiplier();
        UpdateFootstepInterval();
        _slowImpairmentCoroutine = null;
    }

    public void OnImpairmentConfuse()
    {
        if (_confuseImpairmentCoroutine != null) StopCoroutine(_confuseImpairmentCoroutine);
        _confuseImpairmentCoroutine = StartCoroutine(ConfuseImpairmentRoutine());
    }

    private IEnumerator ConfuseImpairmentRoutine()
    {
        _invertControl = true;
        yield return new WaitForSeconds(_impairmentDuration);
        _invertControl = false;
        _confuseImpairmentCoroutine = null;
    }

    private void OnDrawGizmosSelected()
    {
        if (_orientation != null)
        {
            Gizmos.color = Color.red;
            Vector3 start = _orientation.position + Vector3.up;
            Gizmos.DrawLine(start, start + transform.forward * 5f);
        }

        if (_raycastTransform == null || MovementAttributes == null) return;
        Vector3 sphereStart = _raycastTransform.TransformPoint(MovementAttributes.GroundCheckStart);
        Vector3 sphereEnd = _raycastTransform.TransformPoint(MovementAttributes.GroundCheckEnd);
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(sphereStart, MovementAttributes.GroundCheckRadius);
        Gizmos.DrawWireSphere(sphereEnd, MovementAttributes.GroundCheckRadius);
        Gizmos.DrawLine(sphereStart, sphereEnd);
    }
}
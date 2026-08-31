using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody))]
public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private MovementAttributes _movementAttributes;
    [SerializeField] private Transform _orientation;
    [SerializeField] private Transform _raycastTransform;

    private GameObject _player;

    public MovementAttributes MovementAttributes => _movementAttributes;
    public FootstepController footstepController;
    public bool IsGrounded { get; private set; } = true;
    public bool IsFudgeGrounded => Time.timeSinceLevelLoad < _lastGroundedTime + MovementAttributes.GroundedFudgeTime;
    public Vector3 GroundNormal { get; private set; } = Vector3.up;
    public Vector3 MoveInput { get; private set; }
    public Vector3 LocalMoveInput { get; private set; }
    public Vector3 LookDirection {  get; private set; }

    public bool CanMove { get; set; } = true;
    public float MoveSpeedMultiplier { get; set; } = 1f;
    public float TurnSpeedMultiplier { get; set; } = 1f;
    public float ForcedMovement { get; set; } = 0f;
    public bool HasMoveInput => MoveInput.magnitude > 0.2f;
    public Vector2 RawMoveInput;

    private Rigidbody _rigidbody;
    private NavMeshAgent _navMeshAgent;
    private float _lastGroundedTime = -Mathf.Infinity;

    private float _defaultGravity;
    private bool _didMoveInput = false;
    private bool _invertControl = false;
    private bool _isTouchingPlayer = false;

    private Coroutine _speedBoostCoroutine;

    public Vector3 Velocity
    {
        get => _rigidbody.linearVelocity;
        private set => _rigidbody.linearVelocity = value;
    }

    public void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
        _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        _rigidbody.useGravity = false;

        _navMeshAgent.updatePosition = false;
        _navMeshAgent.updateRotation = false;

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

    public bool MoveTo(Vector3 pos)
    {
        if(PositionReached(pos)) return true;

        if (Vector3.Distance(_navMeshAgent.destination, pos) > 0.1f)
        {
            _navMeshAgent.SetDestination(pos);
        }
        return false;
    }

    public bool PositionReached(Vector3 pos)
    {
        Vector3 myPos = transform.position.Flatten();
        return Vector3.Distance(myPos, pos) < MovementAttributes.StoppingDistance;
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
        _navMeshAgent.ResetPath();
        SetMoveInput(Vector3.zero);
    }


    public void SpeedBoost()
    {
        if(_speedBoostCoroutine != null) StopCoroutine(_speedBoostCoroutine);
        _speedBoostCoroutine = StartCoroutine(StartSpeedBoost());
    }

    private IEnumerator StartSpeedBoost()
    {
        float defaultSpeed = MoveSpeedMultiplier;
        float timer = 0f;

        MoveSpeedMultiplier *= _movementAttributes.SpeedBoostMultiplier;

        while (timer < _movementAttributes.SpeedBoostDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        MoveSpeedMultiplier = defaultSpeed;
    }

    public void StartJump()
    {
        if(CanMove && IsGrounded)
        {
            Jump();
        }
    }

    private void Jump()
    {
        float jumpVelocity = Mathf.Sqrt(2f * -MovementAttributes.Gravity * MovementAttributes.JumpHeight);
        Velocity = new Vector3(Velocity.x, jumpVelocity, Velocity.z);

    }

    private void FixedUpdate()
    {
        if (_navMeshAgent.hasPath)
        {
            Vector3 desiredDir = _navMeshAgent.desiredVelocity;
            desiredDir.y = 0f;

            if (desiredDir.magnitude > 0.3f)
            {
                Vector3 normalizedDir = desiredDir.normalized;
                SetMoveInput(normalizedDir);
                SetLookDirection(normalizedDir);
            }


            if (PositionReached(_navMeshAgent.destination)) Stop();
        }

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 1f, NavMesh.AllAreas))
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
        if(!IsGrounded) control *= MoveInput.magnitude;
        Vector3 acceleration = velocityDiff * (MovementAttributes.Acceleration * control);
        acceleration += GroundNormal * MovementAttributes.Gravity;
        Debug.DrawRay(transform.position, GroundNormal);
        Debug.DrawRay(transform.position, forward);
        _rigidbody.AddForce(acceleration, ForceMode.Acceleration);

        if(IsGrounded || MovementAttributes.AirTurning)
        {
            Quaternion targetRotation = Quaternion.LookRotation(LookDirection);
            Quaternion rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * MovementAttributes.TurnSpeed * TurnSpeedMultiplier);
            _rigidbody.MoveRotation(rotation);
        }

    }


    void Update()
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
        if(Physics.SphereCast(start, MovementAttributes.GroundCheckRadius, dir, out RaycastHit hit, distance, MovementAttributes.GroundMask))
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
        footstepController.stepInterval = 1.2f;
        MoveSpeedMultiplier = 0.5f;
        Debug.Log("Impairment One");
    }

    public void OnImpairmentConfuse()
    {
        _invertControl = true;
        Debug.Log("Impairment Two");
    }

    private void OnDrawGizmosSelected()
    {
        float lineLength = 5f;
        Gizmos.color = Color.red;
        Vector3 start = _orientation.position + Vector3.up * 1f;
        Vector3 end = start + transform.forward * lineLength;

        Gizmos.DrawLine(start, end);

        if (_raycastTransform == null || MovementAttributes == null) return;

        Vector3 sphereStart = _raycastTransform.TransformPoint(MovementAttributes.GroundCheckStart);
        Vector3 sphereEnd = _raycastTransform.TransformPoint(MovementAttributes.GroundCheckEnd);

        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(sphereStart, MovementAttributes.GroundCheckRadius);
        Gizmos.DrawWireSphere(sphereEnd, MovementAttributes.GroundCheckRadius);
        Gizmos.DrawLine(sphereStart, sphereEnd);

    }
}

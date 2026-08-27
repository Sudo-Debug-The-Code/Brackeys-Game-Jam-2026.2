using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private enum State
    {
        Idle,
        Search,
        Chase
    }

    [Header("Targeting")]
    [SerializeField] private string _targetTag = "Player";
    [SerializeField] private float _chaseDistance = 2f;
    [SerializeField] private float _viewDistance = 10f;
    [SerializeField] private float _viewHalfAngle = 30f;
    [SerializeField] private AnimationCurve _detectionDistanceMultiplier = new AnimationCurve(new Keyframe[] { new Keyframe(0f, 0f), new Keyframe(1f, 1f) });

    [Header("Line of Sight")]
    [SerializeField] private Transform _head;
    [SerializeField] private Vector3 _lookOffset = new Vector3(0f, 1f, 0f);
    [SerializeField] private LayerMask _occlusionMask;

    [Header("States")]
    [SerializeField] private State _state = State.Idle;

    [Header("Idle")]
    [SerializeField] private float _detectionTime = 1f;

    [Header("Searching")]
    [SerializeField] private float _searchThreshold = 0.25f;
    [SerializeField] private float _searchTime = 5f;

    private GameObject _target;
    private CharacterMovement _characterMovement;
    private Coroutine _currentState;
    private Light _headLight;
    private float _detectionTimer;
    private Vector3 _lastSeenPos;

    private float DetectionValue => Mathf.Clamp01(_detectionTimer / _detectionTime);

    private void Awake()
    {
        _target = GameObject.FindWithTag(_targetTag);
        _characterMovement = GetComponentInChildren<CharacterMovement>();
        _headLight = GetComponentInChildren<Light>();
    }


    void Start()
    {
        NextState(IdleState());
    }

    private void NextState(IEnumerator nextState)
    {
        if(_currentState != null) StopCoroutine(_currentState);
        _currentState = StartCoroutine(nextState);
    }

    private IEnumerator IdleState()
    {
        _state = State.Idle;
        _headLight.color = Color.green;
        Debug.Log("1");

        yield return null;
    }

    private IEnumerator SearchState()
    {
        _state = State.Search;
        float timer = 0f;
        _headLight.color = Color.yellow;

        Debug.Log("2");

        while (true)
        {
            _characterMovement.MoveTo(_lastSeenPos);

            timer += Time.deltaTime;

            if (DetectionValue <= 0f && timer > _searchTime) NextState(IdleState());
            else if (DetectionValue >= 1f) NextState(ChaseState());

            yield return null;
        }
    }

    private IEnumerator ChaseState()
    {
        _state = State.Chase;
        _characterMovement.MoveSpeedMultiplier = 1f;
        _headLight.color = Color.red;

        Debug.Log("3");

        while (true)
        {
            _characterMovement.MoveTo(_target.transform.position);

            yield return null;
        }
    }
    
    void Update()
    {
        Vector3 targetPos = _target.transform.position;
        Vector3 myPos = transform.position;
        float distance = Vector3.Distance(targetPos, myPos);

        bool isVisible = TestVisibility(targetPos);

        if (isVisible) _lastSeenPos = targetPos;
        if (isVisible) _detectionTimer += Time.deltaTime * _detectionDistanceMultiplier.Evaluate(distance);
        else _detectionTimer -= Time.deltaTime;
        _detectionTimer = Mathf.Clamp(_detectionTimer, 0f, _detectionTime);

        if (_state == State.Idle && DetectionValue >= _searchThreshold) NextState(SearchState());
    }

    private bool TestVisibility(Vector3 point)
    {
        Debug.DrawLine(_head.position, point, Color.red);

        float distance = Vector3.Distance(point, _head.position);
        if (distance > _viewDistance) return false;

        float angle = Vector3.Angle(_head.forward, (point - _head.position).normalized);
        if (angle > _viewHalfAngle) return false;

        Vector3 direction = (point - _head.position).normalized;
        Ray viewRay = new Ray(_head.position, direction);
        if (Physics.Raycast(viewRay, distance, _occlusionMask)) return false;

        Debug.DrawLine(_head.position, point, Color.green);
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (_head == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_head.position, _viewDistance);
        Ray viewRay = new Ray(_head.position, _head.forward);
        Gizmos.DrawRay(viewRay);
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EnemyController : MonoBehaviour
{
    private enum State
    {
        Idle,
        Search,
        Chase
    }

    [SerializeField] private EnemyAttributes _enemyAttributes;
    [SerializeField] private State _state = State.Idle;
    [SerializeField] private Transform _head;

    [SerializeField] private UnityEvent _onDamageEvent;

    private GameObject _target;
    private CharacterMovement _characterMovement;
    private Coroutine _currentState;
    private Light _headLight;
    private float _detectionTimer;
    private Vector3 _lastSeenPos;

    private float DetectionValue => Mathf.Clamp01(_detectionTimer / _enemyAttributes.DetectionTime);

    private void Awake()
    {
        _target = GameObject.FindWithTag(_enemyAttributes.TargetTag);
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

        yield return null;
    }

    private IEnumerator SearchState()
    {
        _state = State.Search;
        _characterMovement.MoveSpeedMultiplier = _enemyAttributes.SearchSpeedMultiplier;
        float timer = 0f;
        _headLight.color = Color.yellow;


        while (true)
        {
            _characterMovement.MoveTo(_lastSeenPos);

            timer += Time.deltaTime;

            if (DetectionValue <= 0f && timer > _enemyAttributes.SearchTime) NextState(IdleState());
            else if (DetectionValue >= 1f) NextState(ChaseState());

            yield return null;
        }
    }

    private IEnumerator ChaseState()
    {
        _state = State.Chase;
        _characterMovement.MoveSpeedMultiplier = _enemyAttributes.ChaseSpeedMultiplier;
        _headLight.color = Color.red;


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
        if (isVisible) _detectionTimer += Time.deltaTime * _enemyAttributes.DetectionDistanceMultiplier.Evaluate(distance);
        else _detectionTimer -= Time.deltaTime;
        _detectionTimer = Mathf.Clamp(_detectionTimer, 0f, _enemyAttributes.DetectionTime);

        if (_state == State.Idle && DetectionValue >= _enemyAttributes.SearchThreshold) NextState(SearchState());
    }

    private bool TestVisibility(Vector3 point)
    {

        float distance = Vector3.Distance(point, _head.position);
        if (distance > _enemyAttributes.ViewDistance) return false;

        float angle = Vector3.Angle(_head.forward, (point - _head.position).normalized);
        if (angle > _enemyAttributes.ViewHalfAngle) return false;

        Vector3 direction = (point - _head.position).normalized;
        Ray viewRay = new Ray(_head.position, direction);
        if (Physics.Raycast(viewRay, distance, _enemyAttributes.OcclusionMask)) return false;

        return true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(_enemyAttributes.TargetTag)) return;

        _onDamageEvent?.Invoke();
        
    }

    private void OnDrawGizmosSelected()
    {
        if (_head == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_head.position, _enemyAttributes.ViewDistance);

        Gizmos.color = Color.red;
        Vector3 right = Quaternion.Euler(0f, _enemyAttributes.ViewHalfAngle, 0f) * _head.forward;
        Vector3 left = Quaternion.Euler(0f, -_enemyAttributes.ViewHalfAngle, 0f) * _head.forward;
        Gizmos.DrawRay(_head.position, right * _enemyAttributes.ViewDistance);
        Gizmos.DrawRay(_head.position, left * _enemyAttributes.ViewDistance);
    }
}

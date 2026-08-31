using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EnemyController : MonoBehaviour
{
    private enum State
    {
        Idle,
        Search,
        Chase,
        Attack
    }

    [SerializeField] private EnemyAttributes _enemyAttributes;
    [SerializeField] private State _state = State.Idle;
    [SerializeField] private Transform _head;
    [SerializeField] private UnityEvent _onDamageEvent;

    private GameObject _target;
    private CharacterMovement _characterMovement;
    private Coroutine _currentState;
    private float _detectionTimer;
    private Vector3 _lastSeenPos;
    private Vector3 _homePos;
    private bool _isVisible;

    private float DetectionValue => Mathf.Clamp01(_detectionTimer / _enemyAttributes.DetectionTime);

    private void Awake()
    {
        _target = GameObject.FindWithTag(_enemyAttributes.TargetTag);
        _characterMovement = GetComponentInChildren<CharacterMovement>();
        _homePos = transform.position;
    }

    private void Start()
    {
        NextState(IdleState());
    }

    private void NextState(IEnumerator nextState)
    {
        if (_currentState != null) StopCoroutine(_currentState);
        _currentState = StartCoroutine(nextState);
    }

    private IEnumerator IdleState()
    {
        _state = State.Idle;
        _detectionTimer = 0f;
        _characterMovement.Stop();

        while (true)
        {
            if (!_characterMovement.PositionReached(_homePos))
                _characterMovement.MoveTo(_homePos);
            else
                _characterMovement.Stop();

            yield return null;
        }
    }

    private IEnumerator SearchState()
    {
        _state = State.Search;
        _characterMovement.MoveSpeedMultiplier = _enemyAttributes.SearchSpeedMultiplier;
        float timer = 0f;

        while (true)
        {
            _characterMovement.MoveTo(_lastSeenPos);
            timer += Time.deltaTime;

            if (DetectionValue >= 1f && _isVisible)
            {
                NextState(ChaseState());
                yield break;
            }

            if (timer > _enemyAttributes.SearchTime || _characterMovement.PositionReached(_lastSeenPos))
            {
                NextState(IdleState());
                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator ChaseState()
    {
        _state = State.Chase;
        _characterMovement.MoveSpeedMultiplier = _enemyAttributes.ChaseSpeedMultiplier;
        float timer = 0f;

        while (true)
        {
            _characterMovement.MoveTo(_target.transform.position);
            timer += Time.deltaTime;

            float distance = Vector3.Distance(_target.transform.position, transform.position);

            // Lost sight or left view range long enough -> search, then go home
            if ((!_isVisible || distance > _enemyAttributes.ViewDistance) &&
                timer > _enemyAttributes.ChaseTime)
            {
                NextState(SearchState());
                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator AttackState()
    {
        _state = State.Attack;

        _characterMovement.Stop();
        GetComponent<EnemyAnimationLegacy>()?.PlayAttack();
        _onDamageEvent?.Invoke();

        yield return new WaitForSeconds(_enemyAttributes.AttackCoolDown);

        float distance = Vector3.Distance(_target.transform.position, transform.position);
        if (_isVisible && distance <= _enemyAttributes.ViewDistance)
            NextState(ChaseState());
        else
            NextState(SearchState());
    }

    private void Update()
    {
        if (_target == null) return;

        Vector3 targetPos = _target.transform.position;
        float distance = Vector3.Distance(targetPos, transform.position);

        _isVisible = TestVisibility(targetPos);
        if (_isVisible) _lastSeenPos = targetPos;

        if (_isVisible)
            _detectionTimer += Time.deltaTime * _enemyAttributes.DetectionDistanceMultiplier.Evaluate(distance);
        else
            _detectionTimer -= Time.deltaTime * 2f;

        _detectionTimer = Mathf.Clamp(_detectionTimer, 0f, _enemyAttributes.DetectionTime);

        if (_state == State.Idle && DetectionValue >= _enemyAttributes.SearchThreshold)
            NextState(SearchState());

        if (_state == State.Chase && distance < _enemyAttributes.AttackRange)
            NextState(AttackState());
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

        Gizmos.DrawWireSphere(transform.position, _enemyAttributes.AttackRange);
    }
}
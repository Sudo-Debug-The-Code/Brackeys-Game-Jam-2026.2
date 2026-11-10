using System.Collections;
//using System.Drawing;
using UnityEngine;
using UnityEngine.Events;

public class EnemyController : MonoBehaviour
{
    private enum State
    {
        Idle,
        Search,
        Chase,
        Attack,
        Return
    }

    [SerializeField] private EnemyAttributes _enemyAttributes;
    [SerializeField] private State _state = State.Idle;
    [SerializeField] private Transform _head;
    [SerializeField] private UnityEvent _onDamageEvent;

    private GameObject _target;
    private CharacterMovement _characterMovement;
    private MonsterAudio _monsterAudio;
    private Coroutine _currentState;
    private float _detectionTimer;
    private Vector3 _lastSeenPos;
    private Vector3 _homePos;
    private bool _isVisible;
    private float _distance;

    private float DetectionValue => Mathf.Clamp01(_detectionTimer / _enemyAttributes.DetectionTime);

    private void Awake()
    {
        _characterMovement = GetComponentInChildren<CharacterMovement>();
        _monsterAudio = GetComponentInChildren<MonsterAudio>();
        _homePos = transform.position;
        _lastSeenPos = transform.position;
    }

    private void Start()
    {
        _target = GameObject.FindWithTag(_enemyAttributes.TargetTag);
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
        _characterMovement.Stop();

        float timer = 0f;
        while (timer < _enemyAttributes.ReturnHomeDelay)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (!_characterMovement.PositionReached(_homePos))
            NextState(ReturnHomeState());
    }

    private IEnumerator ReturnHomeState()
    {
        _state = State.Return;
        _characterMovement.FaceDirection(_homePos - transform.position);
        _characterMovement.MoveSpeedMultiplier = _enemyAttributes.SearchSpeedMultiplier;

        while (!_characterMovement.PositionReached(_homePos))
        {
            _characterMovement.MoveTo(_homePos);
            yield return null;
        }

        NextState(IdleState());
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

            if (_isVisible && DetectionValue >= 1f)
            {
                NextState(ChaseState());
                yield break;
            }

            if (!_isVisible && (timer > _enemyAttributes.SearchTime || _characterMovement.PositionReached(_lastSeenPos)))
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
        AudioManager.Instance.PlayMusic(AudioManager.Instance.ChaseMusic);
        _monsterAudio?.PlayGrowl();
        _characterMovement.MoveSpeedMultiplier = _enemyAttributes.ChaseSpeedMultiplier;
        float unseenTimer = 0f;

        while (true)
        {
            if (_target == null)
            {
                NextState(IdleState());
                yield break;
            }

            if (_isVisible)
            {
                unseenTimer = 0f;
                _characterMovement.MoveTo(_target.transform.position);
            }
            else
            {
                unseenTimer += Time.deltaTime;
                _characterMovement.MoveTo(_lastSeenPos);

                if (unseenTimer > _enemyAttributes.ChaseTime)
                {
                    NextState(SearchState());
                    yield break;
                }
            }

            yield return null;
        }
    }

    private IEnumerator AttackState()
    {
        _state = State.Attack;

        _characterMovement.Stop();
        GetComponentInChildren<EnemyAnimationLegacy>()?.PlayAttack();
        _monsterAudio?.PlayAttack();

        yield return new WaitForSeconds(_enemyAttributes.AttackTime);

        _onDamageEvent?.Invoke();

        yield return new WaitForSeconds(_enemyAttributes.AttackCoolDown);

        if (_isVisible)
            NextState(ChaseState());
        else
            NextState(SearchState());
    }

    private void Update()
    {
        if (_target == null)
            _target = GameObject.FindWithTag(_enemyAttributes.TargetTag);

        if (_target == null || _head == null) return;

        Vector3 targetPos = _target.transform.position;
        float distance = Vector3.Distance(targetPos, transform.position);

        _isVisible = TestVisibility(targetPos);
        if (_isVisible) _lastSeenPos = targetPos;

        if (_isVisible)
            _detectionTimer += Time.deltaTime * _enemyAttributes.DetectionDistanceMultiplier.Evaluate(distance);
        else
            _detectionTimer -= Time.deltaTime * 2f;

        _detectionTimer = Mathf.Clamp(_detectionTimer, 0f, _enemyAttributes.DetectionTime);

        if (_state == State.Idle && _isVisible && DetectionValue >= _enemyAttributes.SearchThreshold)
            NextState(SearchState());

        if (_state == State.Chase && _isVisible && distance < _enemyAttributes.AttackRange)
            NextState(AttackState());
    }

    private bool TestVisibility(Vector3 point)
    {
        float distance = Vector3.Distance(point, _head.position);

        _distance = distance;
        
        if (distance > _enemyAttributes.ViewDistance) return false;

        float angle = Vector3.Angle(_head.forward, (point - _head.position).normalized);
        if (angle > _enemyAttributes.ViewHalfAngle) return false;

        Vector3 direction = (point - _head.position).normalized;
        if (Physics.Raycast(new Ray(_head.position, direction), distance, _enemyAttributes.OcclusionMask))
            return false;

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (_head == null || _enemyAttributes == null) return;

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
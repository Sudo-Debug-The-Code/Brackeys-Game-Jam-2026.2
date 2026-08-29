using System.Collections;
using System.Threading;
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
    //[SerializeField] private Transform _hand;

    [SerializeField] private UnityEvent _onDamageEvent;

    private GameObject _target;
    private CharacterMovement _characterMovement;
    private Coroutine _currentState;
    private Light _headLight;
    private float _detectionTimer;
    private Vector3 _lastSeenPos;
    private bool _isVisible;
    private Coroutine _attackCoroutine;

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

        float timer = 0f;


        while (true)
        {
            _characterMovement.MoveTo(_target.transform.position);

            timer += Time.deltaTime;

            if (DetectionValue <= 0f && !_isVisible && timer > _enemyAttributes.ChaseTime) NextState(SearchState());

            

            yield return null;
        }
    }

    private IEnumerator AttackState()
    {
        _state = State.Attack;
        Debug.Log("Attack");
        _onDamageEvent?.Invoke();

        yield return new WaitForSeconds(_enemyAttributes.AttackCoolDown);

        NextState(ChaseState());
    }
    
    
    void Update()
    {
        Vector3 targetPos = _target.transform.position;
        Vector3 myPos = transform.position;
        float distance = Vector3.Distance(targetPos, myPos);

        bool isVisible = TestVisibility(targetPos);
        _isVisible = isVisible;

        if (isVisible) _lastSeenPos = targetPos;
        if (isVisible) _detectionTimer += Time.deltaTime * _enemyAttributes.DetectionDistanceMultiplier.Evaluate(distance);
        else _detectionTimer -= Time.deltaTime;
        _detectionTimer = Mathf.Clamp(_detectionTimer, 0f, _enemyAttributes.DetectionTime);

        if (_state == State.Idle && DetectionValue >= _enemyAttributes.SearchThreshold) NextState(SearchState());

        if(_state == State.Chase && distance < _enemyAttributes.AttackRange)
        {
            NextState(AttackState());
        }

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

    //private void OnGUI()
    //{
    //    if (_head == null) return;

    //    Vector3 screenPos = Camera.main.WorldToScreenPoint(_head.position + Vector3.up * 0.5f);
    //    if (screenPos.z < 0) return;

    //    float barWidth = 200f;
    //    float barHeight = 10f;
    //    float x = screenPos.x - barWidth / 2f;
    //    float y = Screen.height - screenPos.y;

    //    GUI.color = Color.black;
    //    GUI.DrawTexture(new Rect(x, y, barWidth, barHeight), Texture2D.whiteTexture);

    //    GUI.color = Color.red;
    //    GUI.DrawTexture(new Rect(x, y, barWidth * DetectionValue, barHeight), Texture2D.whiteTexture);

    //    GUI.color = Color.white;
    //}
}

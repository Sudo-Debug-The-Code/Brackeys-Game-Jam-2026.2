using UnityEngine;

public class EnemyAnimationLegacy : MonoBehaviour
{
    [SerializeField] private Animation _animation;
    [SerializeField] private CharacterMovement _movement;

    [SerializeField] private string idleClip = "iiDLE";
    [SerializeField] private string runClip = "Running";
    [SerializeField] private string attackClip = "Attacking";

    private string _current;

    private void Awake()
    {
        if (_animation == null)
            _animation = GetComponentInChildren<Animation>();

        if (_movement == null)
            _movement = GetComponent<CharacterMovement>();

        Play(idleClip, true);
    }

    private void Update()
    {
        if (_animation == null || _movement == null)
            return;

        if (_animation.IsPlaying(attackClip))
            return;

        if (_movement.HasMoveInput)
            Play(runClip, true);
        else
            Play(idleClip, true);
    }

    public void PlayAttack()
    {
        Play(attackClip, false);
    }

    private void Play(string clipName, bool loop)
    {
        if (_animation.GetClip(clipName) == null)
            return;

        if (_current == clipName && _animation.IsPlaying(clipName))
            return;

        _animation[clipName].wrapMode = loop ? WrapMode.Loop : WrapMode.Once;
        _animation.CrossFade(clipName, 0.1f);
        _current = clipName;
    }
}
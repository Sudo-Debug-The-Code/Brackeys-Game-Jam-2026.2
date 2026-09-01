using UnityEngine;

public class MonsterAudio : MonoBehaviour
{
    [SerializeField] private AudioSource _source;
    [SerializeField] private Transform _player;

    [SerializeField] private AudioClip _idleClip;
    [SerializeField] private AudioClip _growlClip;
    [SerializeField] private AudioClip _attackClip;

    [SerializeField] private float _idleInterval = 20f;
    [SerializeField] private float _hearDistance = 18f;

    private float _idleTimer;

    private void Awake()
    {
        if (_source == null) _source = GetComponent<AudioSource>();
        if (_player == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null) _player = player.transform;
        }
        _idleTimer = _idleInterval;
    }

    private void Update()
    {
        if (_source == null || _idleClip == null || _player == null) return;

        _idleTimer += Time.deltaTime;
        if (_idleTimer < _idleInterval) return;

        float distance = Vector3.Distance(transform.position, _player.position);
        if (distance > _hearDistance) return;

        _source.PlayOneShot(_idleClip);
        _idleTimer = 0f;
    }

    public void PlayGrowl()
    {
        if (_source == null || _growlClip == null) return;
        _source.PlayOneShot(_growlClip);
    }

    public void PlayAttack()
    {
        if (_source == null || _attackClip == null) return;
        _source.PlayOneShot(_attackClip);
    }
}
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FootstepController : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip[] footsteps;

    [Header("Movement")]
    [SerializeField] private float minimumSpeed = 0.1f;
    [SerializeField] private float stepInterval = 0.5f;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 1.2f;

    [Header("Sound")]
    [SerializeField] private float volume = 0.6f;
    [SerializeField] private float minPitch = 0.95f;
    [SerializeField] private float maxPitch = 1.05f;

    private AudioSource audioSource;
    private Vector3 previousPosition;
    private float timer;
    private int previousClip = -1;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        previousPosition = transform.position;
    }

    private void Update()
    {
        Vector3 movement = transform.position - previousPosition;
        movement.y = 0f;

        float speed = movement.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        previousPosition = transform.position;

        bool isMoving = speed > minimumSpeed;
        bool isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, groundCheckDistance);

        if (!isMoving || !isGrounded)
        {
            timer = 0f;
            return;
        }

        timer += Time.deltaTime;

        if (timer >= stepInterval)
        {
            PlayFootstep();
            timer = 0f;
        }
    }

    private void PlayFootstep()
    {
        if (footsteps == null || footsteps.Length == 0) return;

        int index = Random.Range(0, footsteps.Length);

        if (footsteps.Length > 1)
        {
            while (index == previousClip)
                index = Random.Range(0, footsteps.Length);
        }

        previousClip = index;

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(footsteps[index], volume);
    }
}
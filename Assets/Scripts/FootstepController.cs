using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class FootstepController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 1.1f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Audio")]
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private float stepInterval = 0.5f;
    [SerializeField] private float volume = 0.6f;

    [Header("Pitch")]
    [SerializeField] private float minPitch = 0.95f;
    [SerializeField] private float maxPitch = 1.05f;

    private AudioSource audioSource;
    private float timer;
    private int previousClip = -1;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();

        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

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
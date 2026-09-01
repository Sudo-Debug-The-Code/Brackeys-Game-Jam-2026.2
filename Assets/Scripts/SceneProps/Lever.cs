using System.Collections;
using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    private bool isLeverDown;

    [SerializeField] private Transform Gate;
    [SerializeField] private Transform LeverKnob;

    private float initialY;

    private void Start()
    {
        initialY = Gate.localPosition.y;
    }
    public void Interact()
    {
        RotateLever();
        RiseGate();
        isLeverDown = !isLeverDown;
    }

    private void RotateLever()
    {
        float from = isLeverDown ? 90f : 0f;
        float to = isLeverDown ? 0f : 90f;
        StartCoroutine(RotateRoutine(LeverKnob, from, to, 1f));
    }

    private void RiseGate()
    {
        float from = isLeverDown ? initialY + 3f : initialY;
        float to = isLeverDown ? initialY : initialY + 3f;
        StartCoroutine(RiseRoutine(Gate, from, to, 1f));
        AudioManager.Instance.PlaySFX(isLeverDown ? AudioManager.Instance.GateDown : AudioManager.Instance.GateUp);
    }

    private IEnumerator RotateRoutine(Transform target, float fromAngle, float toAngle, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            target.localRotation = Quaternion.Euler(
                0f,
                0f,
                Mathf.Lerp(fromAngle, toAngle, t)
            );

            yield return null;
        }

        target.localRotation = Quaternion.Euler(0f, 0f, toAngle);
    }

    private IEnumerator RiseRoutine(Transform target, float fromHeight, float toHeight, float duration)
    {
        float elapsed = 0f;
        Vector3 position = target.localPosition;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            target.localPosition = new Vector3(
                position.x,
                Mathf.Lerp(fromHeight, toHeight, t),
                position.z
            );

            yield return null;
        }

        target.localPosition = new Vector3(position.x, toHeight, position.z);
    }
}

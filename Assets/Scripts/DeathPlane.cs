using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    private bool _triggered;

    private void OnTriggerEnter(Collider other)
    {
        Kill(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Kill(collision.collider);
    }

    private void Kill(Collider other)
    {
        if (_triggered) return;

        Health health = other.GetComponentInParent<Health>();

        if (health == null)
            health = other.GetComponentInChildren<Health>();

        if (health == null) return;

        _triggered = true;
        health.Die();
    }
}
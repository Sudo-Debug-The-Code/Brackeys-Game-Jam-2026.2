using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private HealthStats _healthStats;
    [SerializeField] private CharacterMovement _characterMovement;

    private bool _dead;

    private void Awake()
    {
        _healthStats.CurrentHealth = _healthStats.MaxHealth;

        if (_characterMovement == null) _characterMovement = GetComponent<CharacterMovement>();
        if (_characterMovement == null) _characterMovement = GetComponentInChildren<CharacterMovement>();
        if (_characterMovement == null) _characterMovement = GetComponentInParent<CharacterMovement>();
    }

    public void OnDamageTaken(int damage)
    {
        if (_dead) return;

        _healthStats.CurrentHealth -= damage;

        if (_healthStats.CurrentHealth <= 0)
        {
            _healthStats.CurrentHealth = 0;
            Die();
            return;
        }

        if (_characterMovement != null)
            _characterMovement.SpeedBoost();
    }

    public void Die()
    {
        if (_dead) return;

        _dead = true;
        _healthStats.CurrentHealth = 0;

        if (MenuManager.Instance != null)
            MenuManager.Instance.LoseGame();
    }
}
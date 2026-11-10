using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image _healthBar;
    [SerializeField] private HealthStats _healthStats;

    private void Start()
    {
        _healthBar.type = Image.Type.Filled;
        _healthBar.fillMethod = Image.FillMethod.Horizontal;
        _healthBar.fillAmount = 1f;
    }

    private void Update()
    {
        _healthBar.fillAmount = Mathf.Clamp01(_healthStats.CurrentHealth / _healthStats.MaxHealth);
    }
}
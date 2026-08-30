using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image _healthBar;
    [SerializeField] private HealthStats _healthStats;

    void Awake()
    {
        
    }

    public void Start()
    {
        HealthBarFiller();
    }

    void Update()
    {
        
    }

    public void HealthBarFiller()
    {
        float value = _healthStats.CurrentHealth / _healthStats.MaxHealth;
        _healthBar.fillAmount = value;
        //switch (value)
        //{
        //    case >= 1f:
        //        _healthBar.color = Color.green;
        //        break;
        //    case >= 0.75f and < 1f:
        //        _healthBar.color = Color.yellow;
        //        break;
        //    case >= 0.5f and < 0.75f:
        //        _healthBar.color = Color.orange;
        //        break;
        //    case >= 0.25f and < 0.5f:
        //        _healthBar.color = Color.red;
        //        break;
        //    default:
        //        _healthBar.color = Color.red;
        //        break;

        //}
        
    }
}

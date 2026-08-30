using UnityEngine;

public class Health : MonoBehaviour
{

    [SerializeField] private HealthStats _healthStats;


    

    public void Awake()
    {
        _healthStats.CurrentHealth = _healthStats.MaxHealth;
    }

    public void OnDamageTaken(int damage)
    {
        _healthStats.CurrentHealth -= damage;
        if (_healthStats.CurrentHealth < 0)
        {
            _healthStats.CurrentHealth = 0;
            //death
        }
    }



    void Start()
    {
        
    }

    void Update()
    {
        
    }
}

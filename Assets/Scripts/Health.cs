using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int health = 100;

    public void OnDamageTaken(int damage)
    {
        health -= damage;
        if (health < 0)
        {
            health = 0;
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

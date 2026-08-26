using System;
using UnityEngine;

public class PhoneTrigger : MonoBehaviour
{
    [SerializeField] private string _message;
    public static Action<string> OnPhoneTriggerEnter;
    
    private void OnTriggerEnter(Collider collider)
    {
        if (!collider.CompareTag("Player"))
        {
            return;
        }
        
        OnPhoneTriggerEnter.Invoke(_message);
        
        gameObject.SetActive(false);
    }
}

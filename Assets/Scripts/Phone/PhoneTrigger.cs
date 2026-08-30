using System;
using UnityEngine;

public class PhoneTrigger : MonoBehaviour
{
    [SerializeField] private string _message;
    public static Action<string> OnPhoneTriggerEnter;
    
    private void OnTriggerEnter(Collider collider)
    {
        Debug.Log($"Player Entered {collider.tag}");
        if (!collider.CompareTag("Player") || !GameStateManager.Instance.State.HasPhone)
        {
            return;
        }
        OnPhoneTriggerEnter?.Invoke(_message);
        
        gameObject.SetActive(false);
    }
}

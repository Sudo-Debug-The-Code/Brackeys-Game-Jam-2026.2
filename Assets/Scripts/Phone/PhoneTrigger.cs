using System;
using UnityEngine;

public class PhoneTrigger : MonoBehaviour
{
    [SerializeField] private string _message;
    [SerializeField] private string _messenger;
    
    public static Action<string, string> OnPhoneTriggerEnter;
    
    private void OnTriggerEnter(Collider collider)
    {
        Debug.Log($"Player Entered {collider.tag}");
        if (!collider.CompareTag("Player")) //|| !GameStateManager.Instance.State.HasPhone)
        {
            return;
        }
        OnPhoneTriggerEnter?.Invoke(_message, _messenger);
        
        gameObject.SetActive(false);
    }
}

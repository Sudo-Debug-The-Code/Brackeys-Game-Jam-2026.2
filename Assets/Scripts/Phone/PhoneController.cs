using System;
using TMPro;
using UnityEngine;

public class PhoneController : MonoBehaviour, IInteractable
{
    private string _message;
    private string _messenger;

    [SerializeField] private TextMeshProUGUI _phoneMessageArea;
    [SerializeField] private TextMeshProUGUI _phoneMessengerArea;

    private void Start()
    {
        PhoneTrigger.OnPhoneTriggerEnter += SetMessage;
        Ring();
    }

    public void Interact()
    {
        PickupPhone();
    }

    private void PickupPhone()
    {
        GameStateManager.Instance.State.HasPhone = true;
        GameStateManager.Instance.SaveState();
        
        Destroy(gameObject);
    }
    

    private void Ring()
    {
        
    }

    private void SetMessage(string message, string messenger)
    {
        Debug.Log($"Should get triggered with message: {message}");
        _message = message;
        _messenger = messenger;
        
        _phoneMessageArea.text = _message;
        _phoneMessengerArea.text = _messenger;

        //AudioManager.Instance.PlaySFX(AudioManager.Instance.Phone_Message);
    }


    private void OnDestroy()
    {
        PhoneTrigger.OnPhoneTriggerEnter -= SetMessage;
    }
}

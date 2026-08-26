using System;
using TMPro;
using UnityEngine;

public class PhoneController : MonoBehaviour, IInteractable
{
    private string _message;

    [SerializeField] private TextMeshProUGUI _phoneMessageArea;

    private void Start()
    {
        PhoneTrigger.OnPhoneTriggerEnter += SetMessage;
    }

    public void Interact()
    {
        MovePhoneToFront();
    }

    public void Ring()
    {
        
    }

    private void SetMessage(string message)
    {
        _message = message;
        _phoneMessageArea.text = _message;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.Phone_Message);
    }

    private void MovePhoneToFront()
    {
        // Hand Movement to set the phone
    }

    private void OnDestroy()
    {
        PhoneTrigger.OnPhoneTriggerEnter -= SetMessage;
    }
}

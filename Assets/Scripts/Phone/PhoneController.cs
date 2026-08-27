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
        PlayerInteraction.OnCheckPhoneInput += MovePhone;
    }

    public void Interact()
    {
        PickupPhone();
    }

    private void PickupPhone()
    {
        GameStateManager.Instance.State.HasPhone = true;
        GameStateManager.Instance.SaveState();
    }
    

    public void Ring()
    {
        
    }

    private void SetMessage(string message)
    {
        Debug.Log($"Should get triggered with message: {message}");
        _message = message;
        _phoneMessageArea.text = _message;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.Phone_Message);
    }

    private void MovePhone(bool isPhonePicked)
    {
        // Hand Movement to set the phone
    }

    private void OnDestroy()
    {
        PhoneTrigger.OnPhoneTriggerEnter -= SetMessage;
    }
}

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

    private void SetMessage(string message)
    {
        Debug.Log($"Should get triggered with message: {message}");
        _message = message;
        _phoneMessageArea.text = _message;
        
        //AudioManager.Instance.PlaySFX(AudioManager.Instance.Phone_Message);
    }


    private void OnDestroy()
    {
        PhoneTrigger.OnPhoneTriggerEnter -= SetMessage;
    }
}

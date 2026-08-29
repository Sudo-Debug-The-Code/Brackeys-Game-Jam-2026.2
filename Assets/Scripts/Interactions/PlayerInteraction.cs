using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float _interactionDistance = 5f;
    [SerializeField] private LayerMask _interactionMask;
    [SerializeField] private GameObject PhoneHand;
    [SerializeField] private Transform CameraTransform;

    private bool hasHeldPhone;
    
    public void OnInteract(InputValue value)
    {
        TryInteracting();
    }

    public void OnCheckPhone(InputValue value)
    {
        if(GameStateManager.Instance.State.HasPhone)
        {
            hasHeldPhone = !hasHeldPhone;
            MovePhone(hasHeldPhone);
        }
    }
    
    
    private void MovePhone(bool isPhonePicked)
    {
        // Hand Movement to set the phone
        PhoneHand.SetActive(isPhonePicked);
        Debug.Log($"3 {isPhonePicked}");
    }

    private void TryInteracting()
    {
        Debug.Log("Trying");
        Ray ray = new Ray(CameraTransform.position, CameraTransform.forward);
        
        Debug.DrawRay(
            ray.origin,
            ray.direction * _interactionDistance,
            Color.red,
            5f
        );

        if (Physics.Raycast(ray, out RaycastHit hit, _interactionDistance, _interactionMask))
        {
            Debug.Log($"Hit: {hit.collider.name}");
            
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            
            interactable?.Interact();
        }
    }
}
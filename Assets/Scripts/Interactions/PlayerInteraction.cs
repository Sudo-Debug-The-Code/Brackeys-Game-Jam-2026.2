using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float _interactionDistance = 3f;
    [SerializeField] private LayerMask _interactionMask;

    public static Action<bool> OnCheckPhoneInput;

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
            OnCheckPhoneInput.Invoke(!hasHeldPhone);
        }
    }

    private void TryInteracting()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, _interactionDistance, _interactionMask))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            
            interactable?.Interact();
        }
    }
}
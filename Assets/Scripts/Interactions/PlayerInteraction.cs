using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float _interactionDistance = 3f;
    [SerializeField] private LayerMask _interactionMask;
    
    public void OnInteract(InputValue value)
    {
        TryInteracting();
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
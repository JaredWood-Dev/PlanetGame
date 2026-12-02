using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    /*
     * This script allows the player to interact with interactible objects.
     */

    public IInteractable nearInteractable;
    private InputAction _interactAction;


    private void Start()
    {
        _interactAction = InputSystem.actions.FindAction("Interact");
    }

    void Update()
    {
        if (_interactAction.WasPressedThisFrame())
        {
            if (nearInteractable != null)
            {
                nearInteractable.Interact(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Interactable"))
        {
            if (other.gameObject.GetComponent<IInteractable>() != null)
            {
                nearInteractable = other.gameObject.GetComponent<IInteractable>();
                nearInteractable.ShowIcon();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<IInteractable>() == nearInteractable)
        {
            if (nearInteractable != null)
            {
                nearInteractable.HideIcon();
                nearInteractable = null;
            }
        }
    }
}

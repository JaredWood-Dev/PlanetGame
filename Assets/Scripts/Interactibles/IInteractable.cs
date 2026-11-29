using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable
{
    /*
     * This component allows an object to be interacted with when a plaver is close enough an presses an interact key on the object.
     * Specific implementations will inherit from this component for various objects:
     * - Doors
     * - Buttons
     * - Teleporters
     * - Shops
     */

    void Interact([CanBeNull] GameObject player = null);

    void FinishInteraction()
    {
        Console.WriteLine("No Finish Interaction Behavoir Provided");    
    }

    public void ShowIcon()
    {
        Console.WriteLine("No Icon Provided");
    }

    public void HideIcon()
    {
        Console.WriteLine("Icon Hidden");
    }
}

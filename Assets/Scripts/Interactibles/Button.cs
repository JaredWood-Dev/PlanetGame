using UnityEngine;

public class Button : MonoBehaviour, IInteractable
{
   //A button is an object the player can simply interact

   public TriggerObject targetObject;
   public bool onePress;
   public Sprite pressedSprite;
   
   public void Interact(GameObject player = null)
   {
       targetObject.Trigger();
       GetComponent<SpriteRenderer>().sprite = pressedSprite;
       
       //TODO: IMPLEMENT MORE ROBUST USAGE
       //DefaultSprite = pressedSprite;
   }
}

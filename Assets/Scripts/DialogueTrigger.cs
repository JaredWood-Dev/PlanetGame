using System.Collections;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour, IInteractable
{
    public Dialogue dialogue;
    public CameraFunctions cameraFunctions;
    
    public void Interact(GameObject player = null)
    {
        StartCoroutine(InteractSequence());
    }

    IEnumerator InteractSequence()
    {
        StartCoroutine(cameraFunctions.Zoom(5, 0.5f));

        yield return new WaitForSeconds(0.5f);
        
        FindFirstObjectByType<DialogueManager>().StartDialogue(dialogue);

        cameraFunctions.ResetZoom();
    }
}

using System.Collections;
using UnityEngine;

public class RepairDialogue : Repairable
{
    /*
     * This implementation of Repairable object that triggers a Dialogue when completed
     */

    public Dialogue repairedDialogue;
    public CameraFunctions cameraFunctions;

    public override void CompleteRepairs()
    {
        base.CompleteRepairs();

        StartCoroutine(InteractSequence());
    }
    
    IEnumerator InteractSequence()
    {
        StartCoroutine(cameraFunctions.Zoom(5, 0.5f));

        yield return new WaitForSeconds(0.5f);
        
        FindFirstObjectByType<DialogueManager>().StartDialogue(repairedDialogue);

        cameraFunctions.ResetZoom();
    }
}

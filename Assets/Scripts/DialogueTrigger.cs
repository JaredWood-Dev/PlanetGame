using System.Collections;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour, IInteractable
{
    public Dialogue dialogue;
    public CameraFunctions cameraFunctions;
    public Sprite Icon;
    private GameObject _iconObject;
    
    public void Interact(GameObject player = null)
    {
        StartCoroutine(InteractSequence());
    }
    
    public void ShowIcon()
    {
        _iconObject = new GameObject();
        SpriteRenderer renderer = _iconObject.AddComponent<SpriteRenderer>();
        renderer.sprite = Icon;
        _iconObject.transform.position = gameObject.transform.position + 2f * transform.up;
        _iconObject.transform.rotation = gameObject.transform.rotation;
        _iconObject.transform.localScale = new Vector3(0.5f, 0.5f, 1);
    }

    public void HideIcon()
    {
        Destroy(_iconObject);
    }

    IEnumerator InteractSequence()
    {
        StartCoroutine(cameraFunctions.Zoom(5, 0.5f));

        yield return new WaitForSeconds(0.5f);
        
        FindFirstObjectByType<DialogueManager>().StartDialogue(dialogue);

        cameraFunctions.ResetZoom();
    }
}

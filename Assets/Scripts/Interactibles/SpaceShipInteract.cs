using System;
using System.Collections;
using UnityEngine;

public class SpaceShipInteract : MonoBehaviour, IInteractable
{
    /*
     * When interacted with, this Space Ship triggers a cutscene of the ship leaving, a fade to black, then loads the map.
     */

    private Animator _an;
    public Fade cameraFade;

    private void Start()
    {
        _an = GetComponent<Animator>();
    }

    public void Interact(GameObject plr)
    {
        _an.SetTrigger("leave");
        plr.SetActive(false);
        StartCoroutine(SpaceshipLeaveSequence());
    }

    IEnumerator SpaceshipLeaveSequence()
    {
        yield return new WaitForSeconds(1);

        StartCoroutine(cameraFade.DoFade(0, 1, 1f));

        yield return new WaitForSeconds(1);
        
        //load map scene
    }
}

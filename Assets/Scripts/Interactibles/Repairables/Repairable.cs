using UnityEngine;

public class Repairable : MonoBehaviour, IInteractable
{
    [Tooltip("How many star bits are needed for repairs")]
    public int bitsForRepair = 5;
    [Tooltip("How many bits have already been invested in repairs")]
    public int bitsRepaired = 0;

    public GameManager gameManager;
    public bool repaired = false;
    public ParticleSystem particles;
    public virtual void Interact(GameObject plr)
    {
        if (!repaired)
            Repair();
    }

    public void Repair()
    {
        int difference = bitsForRepair - bitsRepaired;
        if (gameManager.starbits - difference < 1)
        {
            bitsRepaired += gameManager.starbits;
            gameManager.starbits = 0;
            gameManager.starbitCounter.text = gameManager.starbits.ToString();
            if (bitsRepaired == bitsForRepair)
            {
                CompleteRepairs();
            }
        }
        else
        {
            bitsRepaired = bitsForRepair;
            gameManager.starbits -= difference;
            gameManager.starbitCounter.text = gameManager.starbits.ToString();
            if (bitsRepaired == bitsForRepair)
            {
                CompleteRepairs();
            }
        }

        if (particles)
        {
            ParticleSystem p = Instantiate(particles);
            p.transform.position = gameObject.transform.position;
            p.Play();
        }
    }

    public virtual void CompleteRepairs()
    {
        print("repairs complete!");
        repaired = true;
    }
}

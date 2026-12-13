using System.Collections.Generic;
using UnityEngine;

public class PrerequisiteRepair : Repairable
{
    //every repairable in this list needs to be repaired before this game-object can be
    public List<Repairable> requiredRepairables;

    public override void Interact(GameObject plr)
    {
        foreach (var r in requiredRepairables)
        {
            if (r.repaired == false)
            {
                print("everything not repaired yet!");
                return;
            }
        }
        
        //if we made it here everything has been repaired
        base.Interact(plr);
    }
    
    public override void CompleteRepairs()
    {
        print("spaceship repaired!");
        base.CompleteRepairs();
    }
}

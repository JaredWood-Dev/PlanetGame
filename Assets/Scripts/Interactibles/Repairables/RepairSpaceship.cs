using UnityEngine;

public class RepairSpaceship : PrerequisiteRepair
{
    public GameObject repairedSpaceShipPrefab;
    public Vector2 positionOffset;
    public override void CompleteRepairs()
    {
        
        print("spawning new space ship");
        var ship = Instantiate(repairedSpaceShipPrefab);
        ship.transform.position = gameObject.transform.position + (Vector3)positionOffset;
        ship.transform.rotation = gameObject.transform.rotation;
        print("deactivating old space ship");
        gameObject.SetActive(false);
        base.CompleteRepairs();
    }
}

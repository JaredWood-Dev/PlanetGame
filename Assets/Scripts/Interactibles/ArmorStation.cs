using UnityEngine;

public class ArmorStation : MonoBehaviour, IInteractable
{
    /*
     * The armor station allows the player to exhange Starbits to repair their armor.
     */

    public int amount;
    private ParticleSystemController _system;
    public Sprite Icon;
    private GameObject _iconObject;

    void Start()
    {
        _system = GetComponent<ParticleSystemController>();
        //DefaultSprite = highlight;
    }
    public void Interact(GameObject player)
    {
        if (player)
        {
            player.GetComponent<Armor>().RestoreArmor(amount);
            _system.StartSystem();
        }
    }

    public void ShowIcon()
    {
        _iconObject = new GameObject();
        SpriteRenderer renderer = _iconObject.AddComponent<SpriteRenderer>();
        renderer.sprite = Icon;
        _iconObject.transform.position = gameObject.transform.position + 2 * transform.up;
        _iconObject.transform.rotation = gameObject.transform.rotation;
        _iconObject.transform.localScale = new Vector3(0.5f, 0.5f, 1);
    }

    public void HideIcon()
    {
        Destroy(_iconObject);
    }
}

using UnityEngine;

[CreateAssetMenu(menuName = "Items/ Item")]
public class ItemData : ScriptableObject
{
    public int id;
    public string itemName;
    public ItemType itemType;
    public Sprite icon;

    public GameObject itemPrefab;
    public GameObject helditemPrefab;
}

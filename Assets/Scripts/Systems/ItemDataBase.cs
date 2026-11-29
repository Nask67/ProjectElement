using System.Collections.Generic;
using UnityEngine;

public class ItemDataBase : MonoBehaviour
{
    private Dictionary<int, ItemData> itemsById;

    public static ItemDataBase Instance { get; private set; }

    private void Awake()
    {
    
        if (Instance)
        {
            DestroyImmediate(gameObject);
            return;
        }

        Instance = this;
    
        itemsById = new Dictionary<int, ItemData>();



        ItemData[] items = Resources.LoadAll<ItemData>("Items");

        foreach (ItemData item in items)
        {
            if (item == null)
                continue;

            if (itemsById.ContainsKey(item.id))
            {
                Debug.LogError($"Duplicate item ID: {item.id}");
                continue;
            }

            itemsById.Add(item.id, item);
        }
    }

    public ItemData GetItemById(int id)
    {
        if (itemsById.TryGetValue(id, out ItemData item))
        {
            return item;
        }

        Debug.LogWarning($"Item with ID {id} was not found.");
        return null;
    }
}

using UnityEngine;

public class DropItemOnDestroy : MonoBehaviour
{
    [SerializeField] private int ItemId;

    private bool isQuitting;

    void OnApplicationQuit()
    {
        isQuitting = true;
    }

    void OnDestroy()
    {
        if (isQuitting || !gameObject.scene.isLoaded) return;

        ItemData itemToDrop = ItemDataBase.Instance.GetItemById(ItemId);
        Instantiate(itemToDrop.itemPrefab, transform.position, Quaternion.identity);
    }
}
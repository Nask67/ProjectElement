using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool hovering;
    public ItemType slotType;
    private ItemData heldItem;
    private Image iconImage;

    public KeyCode keybind;

    private void Awake()
    {
        iconImage = transform.GetChild(0).GetComponent<Image>();
    }


    public ItemData GetItem()
    {
        return heldItem;
    }

    public void TrySetItem(ItemData item)
    {
        if(slotType == item.itemType)
        {
            heldItem = item;
        }
        else
        {
            return;
        }

        UpdateSlot();
    }

    public void UpdateSlot()
    {
        if(iconImage == null)
        {
            iconImage = transform.GetChild(0).GetComponent<Image>();
        }

        if (heldItem != null)
        {
            iconImage.enabled = true;
            iconImage.sprite = heldItem.icon;
        }
        else
        {
            iconImage.enabled = false;
        }
    }

    public void ClearSlot()
    {
        heldItem = null;
        UpdateSlot();
    }

    public bool HasItem()
    {
        return heldItem != null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
    }
}

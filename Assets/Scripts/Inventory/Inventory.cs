using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class Inventory : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] private AudioClip equipItemSound;
    [SerializeField, Range(0f, 1f)] private float equipItemSoundVolume;

    public ItemData helmetItem;
    public ItemData weaponItem;


    public GameObject hotbarObj;
    public GameObject armorSlotParent;


    public Image dragIcon;

    public float pickupRange = 3f;
    [SerializeField] private GameObject pickupIndicator;

    private Renderer lookedAtRenderer = null;

    private int equippedHotbarIndex = 0;
    public float equippedOpacity = 0.9f;
    public float normalOpacity = 0.5f;




    [SerializeField] private Transform handPos;

    [SerializeField] private SkinnedMeshRenderer headSkinMesh;
    [SerializeField] private SkinnedMeshRenderer torsoSkinMesh;

    [SerializeField] private SkinnedMeshRenderer legsSkinMesh;
    [SerializeField] private SkinnedMeshRenderer feetSkinMesh;

    [SerializeField] private Transform rootBone;

    private GameObject currentHandItem;

    private GameObject currentHeadItem;
    private GameObject currentTorsoItem;
    public GameObject currentLegsItem;  
    private GameObject currentFeetItem;


    private List<Slot> armorSlots = new List<Slot>();
    private List<Slot> hotbarSlots = new List<Slot>();
    private List<Slot> allSlots = new List<Slot>();

    private Slot draggedSlot = null;
    private bool isDragging = false;

    public static event Action<bool> OnWeaponEquiped;

    private void Awake()
    {
        //Make lists of all the slots we have as children
        armorSlots.AddRange(armorSlotParent.GetComponentsInChildren<Slot>());
        hotbarSlots.AddRange(hotbarObj.GetComponentsInChildren<Slot>());

        allSlots.AddRange(armorSlots);
        allSlots.AddRange(hotbarSlots);
    }

    private void Update()
    {
        if(Input.GetKeyUp(KeyCode.P))
        {
            AddItem(helmetItem);
        }
        if (Input.GetKeyUp(KeyCode.L))
        {
            AddItem(weaponItem);
        }

        HandleHotbarSelection();
        UpdateHotbarOpacity();
        

        if(GameManager.isInventoryOpened)
        {
            StartDrag();
            UpdateDragItemPosition();
            EndDrag();
            HandleInventoryMouseDrop();
        }
        else if(!GameManager.isInventoryOpened)
        {
            DetectLookedAtItem();
            SwapPickUp();
            HandleDropEquippedItem();
        }

    }

    public void AddItem(ItemData itemToAdd)
    {
        //Cycle through all slots
        foreach(Slot slot in allSlots)
        {
            //if the slot type doesnt match with the item type continue to the next slot
            if (slot.slotType != itemToAdd.itemType)
                continue;

            //If the slot has an item that is the same as the item we want to add continue to the next slot
            if (slot.HasItem())
            {
                if (slot.GetItem() == itemToAdd)
                {
                    Debug.Log($"You already have {itemToAdd.itemName}");
                    continue;
                }
            }
            else//If the slot is empty try to set it
            {
                slot.TrySetItem(itemToAdd);
                return;
            }
        }


        Debug.Log($"Inventory is full, could not add {itemToAdd.itemName}");
    }

    public void AddItemById(int id)
    {
        ItemData itemToAdd = ItemDataBase.Instance.GetItemById(id);

        //Cycle through all slots
        foreach (Slot slot in allSlots)
        {
            //if the slot type doesnt match with the item type continue to the next slot
            if (slot.slotType != itemToAdd.itemType)
                continue;

            //If the slot has an item that is the same as the item we want to add continue to the next slot
            if (slot.HasItem())
            {
                if (slot.GetItem() == itemToAdd)
                {
                    Debug.Log($"You already have {itemToAdd.itemName}");
                    continue;
                }
            }
            else//If the slot is empty try to set it
            {
                slot.TrySetItem(itemToAdd);

                EquipHandItem();
                EquipArmorItems();
                return;
            }
        }

        Debug.Log($"Inventory is full, could not add {itemToAdd.itemName}");

    }


    void StartDrag()
    {
        //If we are holding the left mouse button, check if we are hovering a slot that has an item and if we are set the dragged slot to the hovered slot and set the drag icon
        if (Input.GetMouseButtonDown(0))
        {
            Slot hovered = GetHoveredSlot();

            if(hovered != null && hovered.HasItem())
            {
                draggedSlot = hovered;
                isDragging = true;

                dragIcon.sprite = hovered.GetItem().icon;
                dragIcon.color = new Color(1, 1, 1, 0.5f);
                dragIcon.enabled = true;
            }
        }
    }

    private void EndDrag()
    { 
        //If we are holding the left mouse button and the dragged slot is not null, get the hovered slot and if its not null, handle the drop
        if (Input.GetMouseButtonUp(0))
        {
            if(draggedSlot != null)
            {
                Slot hovered = GetHoveredSlot();

                if (hovered != null)
                {
                    HandleDrop(draggedSlot, hovered);

                    dragIcon.enabled = false;
                    draggedSlot = null;
                    isDragging = false;
                }
                else
                {
                    DropItem(draggedSlot.GetItem());

                    draggedSlot.ClearSlot();

                    EquipHandItem();
                    EquipArmorItems();

                    dragIcon.enabled = false;
                    draggedSlot = null;
                    isDragging = false;
                }
            } 
        }
    }

    //Returns the slot that the player is hovering
    private Slot GetHoveredSlot()
    {
        foreach (Slot slot in allSlots)
        {
            if(slot.hovering)
                return slot;
        }

        return null;
    }

    private void HandleDrop(Slot from, Slot to)
    {
        //If we drop the item to the same slot retunr
        if (from == to)
            return;


        //Different Item
        //If the "to" slot has an item and has the same slot type, switch their positons
        if(to.HasItem() && from.slotType == to.slotType)
        {
            ItemData tempItem = to.GetItem();

            to.TrySetItem(from.GetItem());
            from.TrySetItem(tempItem);
            return;
        }

        //Empty
        //If the "to" slot is empty and matches the slot type, move the item and clear the previous slot
        if(from.slotType == to.slotType)
        {
            to.TrySetItem(from.GetItem());
            from.ClearSlot();
        }

    }

    //Update the postion of the drag icon to the mouse position
    private void UpdateDragItemPosition()
    {
        if(isDragging)
        {
            dragIcon.transform.position = Input.mousePosition;
        }
    }

    void PickUp()
    {
        if(lookedAtRenderer != null && Input.GetKeyDown(KeyCode.E))
        {
            Item item = lookedAtRenderer.GetComponent<Item>();

            if(item != null)
            {
                AddItem(item.ItemData);
                Destroy(item.gameObject);
                EquipHandItem();
            }
        }
    }

    void SwapPickUp()
    {
        if (lookedAtRenderer != null && Input.GetKeyDown(KeyCode.E))
        {
            Item item = lookedAtRenderer.GetComponent<Item>();

            if (item == null)
                return;

            ItemType type = item.ItemData.itemType;


            foreach (Slot slot in allSlots)
            {
                if (slot.slotType != type)
                    continue;

                if (!slot.HasItem())
                {
                    PlaceInSlot(slot,item);
                    return;
                }
            }

            //If the type is weapon set the target to the equiped hotbar index, else set it to the first found slot with matching type
            Slot target = (type == ItemType.Weapon)
                ? hotbarSlots[equippedHotbarIndex]
                : allSlots.Find(slot => slot.slotType == type);

            if (target == null)
                return;

            DropItem(target.GetItem());

            target.ClearSlot();

            PlaceInSlot(target, item);

        }


        //foreach (Slot slot in allSlots)
        //{
        //    if (slot.slotType != item.ItemData.itemType)
        //        continue;


        //    if (item.ItemData.itemType != ItemType.Weapon)
        //    {
        //        DropItem(slot.GetItem());
        //        slot.ClearSlot();

        //        PlaceInSlot(slot, item);
        //        return;
        //    }
        //    else
        //    {
        //        DropItem(hotbarSlots[equippedHotbarIndex].GetItem());
        //        hotbarSlots[equippedHotbarIndex].ClearSlot();

        //        PlaceInSlot(hotbarSlots[equippedHotbarIndex], item);
        //        return;
        //    }
        //}
    }

    void PlaceInSlot(Slot slot, Item item)
    {
        slot.TrySetItem(item.ItemData);
        Destroy(item.gameObject);
        EquipHandItem();
        EquipArmorItems();
    }


    void DetectLookedAtItem()
    {
        if (lookedAtRenderer != null)
        {
            lookedAtRenderer = null;
            pickupIndicator.SetActive(false);
        }

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        Debug.DrawRay(ray.origin, pickupRange * ray.direction, Color.red);

        RaycastHit[] hits = Physics.RaycastAll(ray.origin,ray.direction,pickupRange);

        foreach(RaycastHit hit in hits )
        {
            Item item = hit.collider.GetComponent<Item>();
            if (item != null)
            {
                Renderer rend = item.GetComponent<Renderer>();
                if (rend != null)
                {
                    lookedAtRenderer = rend;
                    pickupIndicator.SetActive(true);
                    //Debug.Log("Looking at " + item.ItemData.itemName);
                }
            }
            else
            {
                pickupIndicator.SetActive(false);
            }
        }

        //if (Physics.Raycast(ray, out RaycastHit hit, pickupRange))
        //{
        //    Item item = hit.collider.GetComponent<Item>();
        //    if (item != null)
        //    {
        //        Renderer rend = item.GetComponent<Renderer>();
        //        if (rend != null)
        //        {
        //            lookedAtRenderer = rend;
        //            Debug.Log("Looking at " + item.ItemData.itemName);
        //        }
        //    }
        //}
    }

    private void UpdateHotbarOpacity()
    {
        for (int i = 0; i < hotbarSlots.Count; i++)
        {
            Image icon = hotbarSlots[i].GetComponent<Image>();
            if (icon != null)
            {
                icon.color = (i == equippedHotbarIndex) ? new Color(1, 1, 1, equippedOpacity) : new Color(1, 1, 1, normalOpacity);
            }
        }
    }   

    private void HandleHotbarSelection()
    {
        for(int i = 0; i < 3; i++)
        { 
            if(Input.GetKeyDown((i + 1).ToString()))
            {
                equippedHotbarIndex = i;
                UpdateHotbarOpacity();
                EquipHandItem();
            }                 
        }
    }

    private void HandleDropEquippedItem()
    {
        if (!Input.GetKeyDown(KeyCode.Q))
            return;

        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];

        if (!equippedSlot.HasItem())
            return;

        ItemData itemData = equippedSlot.GetItem();

        GameObject prefab = itemData.itemPrefab;

        if (prefab == null)
            return;



        Ray ray = new Ray(Camera.main.transform.position, pickupRange * Camera.main.transform.forward);

        Vector3 dropPosition = ray.GetPoint(pickupRange-1);

        GameObject droppedItem = Instantiate(prefab, dropPosition, Quaternion.identity);

        Item item = droppedItem.GetComponent<Item>();
        item.ItemData = itemData;

        equippedSlot.ClearSlot();


        EquipHandItem();
    }

    
    void EquipHandItem()
    {
        if (currentHandItem != null)
            Destroy(currentHandItem);

        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];

        if (!equippedSlot.HasItem())
        {
            OnWeaponEquiped?.Invoke(false);

            if (equipItemSound != null)
            {
                SoundFxManager.instance.PlaySoundEffect(equipItemSound, transform, equipItemSoundVolume, Random.Range(1.7f, 2f));
            }
            return;
        }
            

        if (equippedSlot.GetItem().itemType != ItemType.Weapon)
            return;

        ItemData item = equippedSlot.GetItem();

        if (item.helditemPrefab == null)
            return;

        currentHandItem = Instantiate(item.helditemPrefab, handPos);

        currentHandItem.transform.localPosition = Vector3.zero;

        OnWeaponEquiped?.Invoke(true);



        Debug.Log("Weapon equiped");

        if (equipItemSound != null)
        {
            SoundFxManager.instance.PlaySoundEffect(equipItemSound, transform, equipItemSoundVolume, Random.Range(1.7f, 2f));
        }
        //currentHandItem.transform.localRotation = Quaternion.identity;

    }

    void EquipArmorItems()
    {
        if (currentHeadItem != null)
        {
            Destroy(currentHeadItem);
            headSkinMesh.gameObject.SetActive(true);
        }

        if (currentTorsoItem != null)
        {
            Destroy(currentTorsoItem);
            torsoSkinMesh.gameObject.SetActive(true);
        }
         
        if (currentLegsItem != null)
        {
            Destroy(currentLegsItem);
            legsSkinMesh.gameObject.SetActive(true);
        }
            
        if (currentFeetItem != null)
        {
            Destroy(currentFeetItem);
            feetSkinMesh.gameObject.SetActive(true);
        }


        foreach (Slot slot in armorSlots)
        {
            if (!slot.HasItem())
                continue;

            ItemData item = slot.GetItem();


            if (item.helditemPrefab == null)
            {
                Debug.Log("The item does not contain a helditemPrefab");
                break;
            }

            if (item.helditemPrefab.GetComponentInChildren<SkinnedMeshRenderer>() == null)
            {
                Debug.Log("The armor piece does not have a SkinnedMeshRendered in its children. Set up in blender");
                break;
            }
            else
            {

                SkinnedMeshRenderer prefabRenderer = item.helditemPrefab.GetComponentInChildren<SkinnedMeshRenderer>();

                switch (item.itemType)
                {
                    case ItemType.Helmet:
                        if (headSkinMesh == null)
                        {
                            Debug.Log("Assign head skin mesh in editor");
                            continue;
                        }
                            

                        SwapBones(ref currentHeadItem, headSkinMesh, prefabRenderer, rootBone);

                        break;
                    case ItemType.ChestPlate:
                        if (torsoSkinMesh == null)
                        {
                            Debug.Log("Assign torso skin mesh in editor");
                            continue;
                        }

                        SwapBones(ref currentTorsoItem, torsoSkinMesh, prefabRenderer, rootBone);

                        break;

                    case ItemType.Leggings:
                        if (legsSkinMesh == null)
                        {
                            Debug.Log("Assign legs skin mesh in editor");
                            continue;
                        }

                        SwapBones(ref currentLegsItem, legsSkinMesh, prefabRenderer, rootBone);

                        break;

                    case ItemType.Boots:

                        if (feetSkinMesh == null)
                        {
                            Debug.Log("Assign feet skin mesh in editor");
                            continue;
                        }


                        SwapBones(ref currentFeetItem, feetSkinMesh, prefabRenderer, rootBone);

                        //currentFeetItem = Instantiate(item.helditemPrefab, feetPos);
                        //currentFeetItem.transform.localPosition = Vector3.zero;
                        break;

                    default:

                        break;
                }
            }
        }
    }

    void SwapBones(ref GameObject bodyPartItem, SkinnedMeshRenderer original, SkinnedMeshRenderer prefab, Transform rootBone)
    {
        SkinnedMeshRenderer spawnedSkinMeshRenderer = Instantiate(prefab, rootBone);
        spawnedSkinMeshRenderer.bones = original.bones;
        spawnedSkinMeshRenderer.rootBone = rootBone;

        original.gameObject.SetActive(false);

        bodyPartItem = spawnedSkinMeshRenderer.gameObject;

    }

    void HandleInventoryMouseDrop()
    {
        if (!GameManager.isInventoryOpened)
            return;

        Slot hoveredSlot = GetHoveredSlot();

        if (hoveredSlot == null)
            return;

        if (!hoveredSlot.HasItem())
            return;


        ItemData itemData = hoveredSlot.GetItem();

        GameObject prefab = itemData.itemPrefab;

        if (prefab == null)
            return;

        if(Input.GetKeyDown(KeyCode.Q))
        {

            Ray ray = new Ray(Camera.main.transform.position, pickupRange * Camera.main.transform.forward);

            Vector3 dropPosition = ray.GetPoint(pickupRange - 1);

            GameObject droppedItem = Instantiate(prefab, dropPosition, Quaternion.identity);

            Item item = droppedItem.GetComponent<Item>();
            item.ItemData = itemData;

            hoveredSlot.ClearSlot();

            dragIcon.enabled = false;
            draggedSlot = null;
            isDragging = false;



            EquipHandItem();
            EquipArmorItems();
        }
    }

    void DropItem(ItemData itemToDrop)
    {
        GameObject prefab = itemToDrop.itemPrefab;

        if (prefab == null)
            return;


        Ray ray = new Ray(Camera.main.transform.position, pickupRange * Camera.main.transform.forward);

        Vector3 dropPosition = ray.GetPoint(pickupRange - 1);

        GameObject droppedItem = Instantiate(prefab, dropPosition, Quaternion.identity);

        Item item = droppedItem.GetComponent<Item>();
        item.ItemData = itemToDrop;



        EquipHandItem();
        EquipArmorItems();

    }

    public List<Slot> GetAllSlots()
    {
        return allSlots;
    }

    public void ClearInventory()
    {
        foreach (Slot slot in allSlots)
        {
            slot.ClearSlot();
        }

        EquipHandItem();
        EquipArmorItems();
    }
}

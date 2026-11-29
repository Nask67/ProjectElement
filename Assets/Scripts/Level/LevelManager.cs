using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public Transform[] checkpointTransforms = new Transform[0];
    public Inventory inventory;
    public PlayerHealth playerHealth;
    private string saveFilePath;


    private void Awake()
    {
        //The save file is different for each level. Each level on awake gets its scene name and makes a save for it

#if UNITY_EDITOR
    saveFilePath = Path.Combine(Application.dataPath,"Saves",$"{SceneManager.GetActiveScene().name}Save.sav");

#elif UNITY_STANDALONE
        saveFilePath = Path.Combine(Application.persistentDataPath,"Saves",$"{SceneManager.GetActiveScene().name}Save.sav");

        Directory.CreateDirectory(Path.GetDirectoryName(saveFilePath));
#endif
        
        Debug.Log(saveFilePath);
    }

    void Start()
    {
        //Debug.Log(SceneLoader.isNewGame);
        if(!SceneLoader.isNewGame)
        {
            LoadGame();
        }  
    }

    void OnEnable()
    {
        Checkpoint.OnCheckpointReached += SaveGame;
    }

    void OnDisable()
    {
        Checkpoint.OnCheckpointReached -= SaveGame;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            LoadGame();
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            DeleteSave();
        }
    }

    [Serializable]
    public class MainSaveObject
    {
        public int currentCheckpointIndex;
        public int[] itemsAtCheckpoint;
        public float payerHealthAtCheckpoint;
    }

    void SaveGame(int checkpointIndex)
    {
        //Take into accout the bonus health that the armor gives because the game saves the player with the bonus health,clears the inventory and adds the armor back that gives health a second time
        //If the health without the bonus is above 0, save it without the bonus
        //If the health with the bonus is bellow 0, save with the bonus
        //float healthToSave = playerHealth.health;

        //if(healthToSave - playerHealth.bonusHealth > 0)
        //{
        //    healthToSave-=playerHealth.bonusHealth;
        //}


        //Set the mainSaveObject parameters
        MainSaveObject mainSaveObject = new MainSaveObject
        {
            currentCheckpointIndex = checkpointIndex,               //The value we got when the event was fired
            payerHealthAtCheckpoint = playerHealth.health - playerHealth.bonusHealth,          //The player health on checkpoint entered
            itemsAtCheckpoint = ExtractInventoryItemIds(),          //The player items in the inventory on checkpoint entered
        };

        string json = JsonUtility.ToJson(mainSaveObject);

        Debug.Log(json);

        File.WriteAllText(saveFilePath, json);
    }

    public void LoadGame()
    {
        if (File.Exists(saveFilePath))
        {
            //Read all the text from the json file
            string json = File.ReadAllText(saveFilePath);

            //Transfer the data from the json file to the mainSaveObject with the FromJson
            MainSaveObject mainSaveObject = JsonUtility.FromJson<MainSaveObject>(json);

            //Load Player Position to the current checkpoint
            playerHealth.gameObject.transform.position = checkpointTransforms[mainSaveObject.currentCheckpointIndex].position;

            //Set the player health to the one saved when hitting the checkpoint
            playerHealth.health = mainSaveObject.payerHealthAtCheckpoint;

            //Clear the inventory before adding in the items
            inventory.ClearInventory();

            //Add all the items that the player had back to the inventory
            foreach (int id in mainSaveObject.itemsAtCheckpoint)
            {
                inventory.AddItemById(id);
            }
        }
        else
            Debug.Log("No saves to load");
    }

    private void DeleteSave()
    {

        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
            Debug.Log("Save file deleted!");
        }
        else
        {
            Debug.Log("No save file exists.");
        }
    }





    //Looks through all the slots of the inventory. If the slot has an item, it gets its id and adds it to the list.
    private int[] ExtractInventoryItemIds()
    {
        List<int> ids = new List<int>();

        foreach (Slot slot in inventory.GetAllSlots())
        {
            if (slot.GetItem() != null)
            {
                ids.Add(slot.GetItem().id);
            }
        }

        //Debug.Log(ids);

        return ids.ToArray();
    }
}



//public int currentCheckpointIndex;
//public List<int> itemsAtCheckpoint = new List<int>();
//public float payerHealthAtCheckpoint;


//void SaveValuesOnCheckpointReached(int checkpointIndex)
//{
//    currentCheckpointIndex = checkpointIndex;
//    payerHealthAtCheckpoint = playerHealth.health;


//    itemsAtCheckpoint.Clear();

//    foreach(Slot slot in inventory.GetAllSlots())
//    {
//        if (slot.GetItem() != null)
//        {
//            itemsAtCheckpoint.Add(slot.GetItem().id);
//        }
//    }
//}
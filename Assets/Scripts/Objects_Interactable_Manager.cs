using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using TMPro;


public class Objects_Interactable_Manager : MonoBehaviour
{
    public GameObject prefab;
    private GameObject currentObject;
    private Base_Object_System currentObjectStatistics;
    private float TTKObject;
    private Camera _mainCamera;
    [SerializeField] int minHealthValue;
    [SerializeField] int maxHealthValue;
    [SerializeField] int minLifetime;
    [SerializeField] int maxLifetime;
    private bool shouldSpawn;
    [SerializeField] float timeToSpawn;
    public bool shouldThisEvenWork = true;
    [SerializeField] TMP_Text objectHealth;

    private ScoreManager scoreManager;


    //For respawn calculations
    private float currentSpawnTime;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //Essentially just checks to see if there's pre-existing values for health and lifetime, as well as setting the default launch stuff


    private void Start()
    {
        scoreManager = GetComponent<ScoreManager>();
        _mainCamera = Camera.main;
        if (minHealthValue <= 0 || maxHealthValue <=0)
        {
            minHealthValue = 100;
            maxHealthValue = minHealthValue * 10;
        }
        if (minLifetime <= 0 || maxLifetime <= 0)
        {
            minLifetime = 5;
            maxLifetime = minLifetime * 5;
        }
        shouldSpawn = false;
        currentSpawnTime = timeToSpawn;
    }

    //Public method (accessible outside of just the class) that controls whether or not the Object Interactable Object Manager should be spawning something 
    public void setShouldThisEvenWork(bool value)
    {
        shouldThisEvenWork = value;
        Debug.Log("Will this make objects: " + value);
    }

    //Private return method that checks whether or not Object Manager should be spawning something
    private bool checkShouldWork()
    {
        return shouldThisEvenWork;
    }

    //Spawns a new object
    private void SpawnObject()
    {
        if (prefab)
        {
            FileManager tempFileManager = GetComponent<FileManager>();
            SaveData tempSaveData = tempFileManager.playerData;
            currentObject = Instantiate(prefab);
            currentObjectStatistics = currentObject.GetComponent<Base_Object_System>();
            currentObjectStatistics.setHealth(Random.Range(minHealthValue, maxHealthValue));
            int timeValue = Random.Range(minLifetime, maxLifetime);
            currentObjectStatistics.setTimeAmount(timeValue + tempSaveData.m_PlayerData.TTKBonus);
            currentObjectStatistics.SetInteract(true);
            TTKObject = currentObjectStatistics.checkTimeLeft();
            shouldSpawn = false;
            currentSpawnTime = timeToSpawn;
            objectHealth.text = currentObject.GetComponent<Base_Object_System>().getHealth().ToString();


        }

    }

    //Returns the current object that the Object Interactable Manager spawned
    public Base_Object_System ReturnCurrentStats()
    {
        if(currentObjectStatistics)
            return currentObjectStatistics;

        return null;
    }

    private void Update()
    {
        //Check to see if the Manager currently has an object that's been stored
        if (currentObject)
        {
            //Checks to see if the player should even be able to interact with the object
            if(currentObjectStatistics.InteractionStatus())
            {
                objectHealth.text = currentObject.GetComponent<Base_Object_System>().getHealth().ToString();
                scoreManager.AdjustTimeTill(TTKObject);
                TTKObject -= Time.deltaTime;
                currentObjectStatistics.setTimeAmount(Mathf.Clamp(TTKObject, 0, TTKObject));
                CheckCurrentObjectStatus();
            }
        }
        //Assuming there is no object the Manager is controlling, runs a check if the Manager should spawn something now
        else if(shouldSpawn)
        {
            SpawnObject();
            GetComponent<PlayerInputs>().resetAttackState();
        }
        //Checks to see if the Manager should even be worried about spawning something.
        else if (checkShouldWork())
        {
            currentSpawnTime -= Time.deltaTime;
            if(currentSpawnTime <= 0)
            {
                shouldSpawn = true;
            }
            
        }
    }
    
    //Just checks the current object's status
    private void CheckCurrentObjectStatus()
    {

        if (!currentObjectStatistics) return;


            if (currentObjectStatistics.getHealth() <= 0)
            {
                currentObjectStatistics.SetInteract(false);
                InvokeDeath(true);

            }
            else if (currentObjectStatistics.checkTimeLeft() <= 0)
            {
                currentObjectStatistics.SetInteract(false);
                InvokeDeath(false);
        }

    }

    //Kills the current object the Object Manager is holding
    private void InvokeDeath(bool succsessfulDeath)
    {
        FileManager tempFileManager = GetComponent<FileManager>();
        SaveData tempSaveData = tempFileManager.playerData;
        if(succsessfulDeath)
        {
            int objectPoints = currentObjectStatistics.returnPoints();
            if (tempSaveData != null)
            {
                tempSaveData.addPoints(objectPoints);
                FileManager.WriteToFile("PlayerSave01", tempSaveData.toJson());
                Debug.Log(tempSaveData.toJson());
            }
            scoreManager.addPoints(objectPoints);
        }
        else
        {
            scoreManager.addFailedItem();

        }
        if(currentObject.GetComponent<Base_Object_System>().returnAudio())
        {
            currentObject.GetComponent<Base_Object_System>().returnAudio().Play();
                
        }
        scoreManager.AdjustTimeTill(0);
        Destroy(currentObject);
        currentObjectStatistics = null;
        currentObject = null;
        TTKObject = 0;
        objectHealth.text = "";

    }

}

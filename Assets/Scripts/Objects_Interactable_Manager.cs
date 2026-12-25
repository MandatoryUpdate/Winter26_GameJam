using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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


    //For respawn calculations
    private float currentSpawnTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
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
    public void setShouldThisEvenWork(bool value)
    {
        shouldThisEvenWork = value;
    }

    private bool checkShouldWork()
    {
        return shouldThisEvenWork;
    }


    private void SpawnObject()
    {
        if (prefab)
        {
            currentObject = Instantiate(prefab);
            currentObjectStatistics = currentObject.GetComponent<Base_Object_System>();
            currentObjectStatistics.setHealth(Random.Range(minHealthValue, maxHealthValue));
            currentObjectStatistics.setTimeAmount(Random.Range(minLifetime, maxLifetime));
            currentObjectStatistics.SetInteract(true);
            TTKObject = currentObjectStatistics.checkTimeLeft();
            shouldSpawn = false;
            currentSpawnTime = timeToSpawn;

        }

    }

    public Base_Object_System ReturnCurrentStats()
    {
        if(currentObjectStatistics)
            return currentObjectStatistics;

        return null;
    }

    private void Update()
    {
        if (currentObject)
        {
            if(currentObjectStatistics.InteractionStatus())
            {
                ScoreManager.instance.AdjustTimeTill(TTKObject);
                TTKObject -= Time.deltaTime;
                currentObjectStatistics.setTimeAmount(Mathf.Clamp(TTKObject, 0, TTKObject));
                CheckCurrentObjectStatus();
            }
        }
        else if(shouldSpawn)
        {
            SpawnObject();
        }
        else if (checkShouldWork())
        {
            currentSpawnTime -= Time.deltaTime;
            if(currentSpawnTime <= 0)
            {
                shouldSpawn = true;
            }
            
        }
    }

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

    private void InvokeDeath(bool succsessfulDeath)
    {
        if(succsessfulDeath)
        {
            ScoreManager.instance.addPoints(currentObjectStatistics.returnPoints());
        }
        else
        {
         ScoreManager.instance.addFailedItem();

        }
        ScoreManager.instance.AdjustTimeTill(0);
        Destroy(currentObject);
        currentObjectStatistics = null;
        currentObject = null;
        TTKObject = 0;
    }

}

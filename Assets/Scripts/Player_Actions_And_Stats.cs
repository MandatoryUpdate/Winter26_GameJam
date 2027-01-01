using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerInputs : MonoBehaviour
{
    private Camera _mainCamera;
    [SerializeField] int playerDamage;
    private bool canAttack;
    [SerializeField] float AttackPerSecond;
    private float timeTillAttack;
    private InventoryObjectBehavior currentItem;
    public GameObject InventoryPrefab;
    public GameObject inventoryPosition;
    private List<ItemData> inventoryReference;
    private List<GameObject> inventory;

    private void Start()
    {
        FileManager tempFileReference = GetComponent<FileManager>(); ;
        SaveData tempSaveReference = tempFileReference.playerData;
        inventory = new List<GameObject>();
        _mainCamera = Camera.main;
        if (playerDamage <= 0)
        {
            playerDamage = 10;
        }
        if(AttackPerSecond <=0)
        {
            AttackPerSecond = 50;
        }
        playerDamage = playerDamage + tempSaveReference.m_PlayerData.attackBonus;
        timeTillAttack = Mathf.Clamp((AttackPerSecond - tempSaveReference.m_PlayerData.ClickPerSecondBonus), 0, timeTillAttack);
        canAttack = true;
        inventoryReference = tempSaveReference.playerInventory;

        Transform currentPosition = inventoryPosition.transform;
        float positionXDeformer = 0;

        for (int i = 0; i < inventoryReference.Count; i++)
        {
            if(i == 0)
            {
            GameObject firstReference = Instantiate(InventoryPrefab);
            firstReference.transform.position = currentPosition.position;
            firstReference.GetComponent<InventoryObjectBehavior>().itemData = inventoryReference[i];
            positionXDeformer = firstReference.GetComponent<SpriteRenderer>().bounds.size.x;
            Debug.Log(firstReference.transform.position);
            inventory.Add(firstReference);

            }
            else
            {
                currentPosition.position = new Vector3(currentPosition.position.x + positionXDeformer + 5, currentPosition.position.y, currentPosition.position.z);
                GameObject tempReference = Instantiate(InventoryPrefab);
                tempReference.transform.position = currentPosition.position;
                tempReference.GetComponent<InventoryObjectBehavior>().itemData = inventoryReference[i];
                Debug.Log(tempReference.transform.position);
                inventory.Add(tempReference);

            }

        }
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        //Checks to see if the proper Input Action was called. If not, the method closes
        if (!context.started) return;
        
        //Create a Ray based off the mouse position and check to see if it overlaps/interacts with a Physics2D Collider
        var rayHit = Physics2D.GetRayIntersection(_mainCamera.ScreenPointToRay(pos: (Vector3)Mouse.current.position.ReadValue()));
        
        //Check to see if there was an output, if not, the method closes
        if (!rayHit.collider) return;

        //Check to see if the referenced object has the Base_Object_Health component

        var referencedObjectHealth = rayHit.collider.gameObject.GetComponent<Base_Object_System>();

        if (referencedObjectHealth != null)
         {
          if(canAttack)
           {
                if(currentItem)
                {
                    referencedObjectHealth.takeDamage(playerDamage + currentItem.returnDamageBonus());
                }
                else
                {
                    referencedObjectHealth.takeDamage(playerDamage);

                }
                canAttack = false;

           }
                
         }
        else
        {
            //Check if the object that was interacted with was something from your inventory
            var isInventoryObject = rayHit.collider.gameObject.GetComponent<InventoryObjectBehavior>();

            if (isInventoryObject && isInventoryObject == currentItem)
            {
                currentItem = null;
            }
            else if(isInventoryObject)
            {
                Debug.Log("This is a thing");
                currentItem = isInventoryObject;
                Debug.Log(playerDamage + currentItem.returnDamageBonus());
            }
        }
         

    }

    public void resetAttackState()
    {
        canAttack = true;
        if (currentItem)
        {
            setTTA(AttackPerSecond * currentItem.returnTimeEffect());
        }
        else
        {
            setTTA(timeTillAttack = AttackPerSecond);
        }
    }    

    private float returnTTA()
    {
        return timeTillAttack;
    }

    private void setTTA(float value)
    {
        timeTillAttack = value;
    }

    private void Update()
    {
        if(!canAttack && timeTillAttack <= 0)
        {
            canAttack = true;
            resetAttackState();
            
        }
        else if(!canAttack && timeTillAttack >=0)
        {
            timeTillAttack -= Time.deltaTime;
           
        }
    }

    public void deleteInventory()
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            Destroy(inventory[i]);
        }
    }
}

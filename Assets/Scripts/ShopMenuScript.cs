using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;



public class ShopMenuScript : MonoBehaviour
{
    FileManager tempFileReference;
    SaveData tempSaveReference;
    [SerializeField] TMP_Text playerPoints;
    [SerializeField] TMP_Text dmgBonusValue;
    [SerializeField] TMP_Text dmgBonusPrice;
    [SerializeField] TMP_Text TTKBonusValue;
    [SerializeField] TMP_Text TTKBonusPrice;
    [SerializeField] TMP_Text CPSBonusValue;
    [SerializeField] TMP_Text CPSBonusPrice;
    [SerializeField] int basePrice;
    [SerializeField] int item1Price;
    [SerializeField] int item2Price;
    [SerializeField] int item3Price;
    [SerializeField] List<ItemData> listofItems;
    [SerializeField] TMP_Text itemOneText;
    [SerializeField] TMP_Text itemTwoText;
    [SerializeField] TMP_Text itemThreeText;


    private List<bool> itemBuyStates;
    private MenuManager menuManager;



    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        itemBuyStates = new List<bool>();
        if (basePrice <= 0)
        {
            basePrice = 10;
        }
        for (int i = 0; i < listofItems.Count; i++)
        {
            itemBuyStates.Add(true);
            Debug.Log(itemBuyStates);
        }
        cleanStartUp();
        menuManager = GetComponent<MenuManager>();


    }

    //Method that checks whether or not the player can afford to purchase an item. addCPS and addTTK do the exact same functionality, just for different buttons
    public void addDamageBonus()
    {
        tempFileReference = GetComponent<FileManager>();
        tempSaveReference = tempFileReference.playerData;
        string pathResult;
        FileManager.LoadFromFile("PlayerSave01", out pathResult);
        tempSaveReference.LoadFromJson(pathResult);
        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
        dmgBonusValue.text = "Dmg Value: " + tempSaveReference.m_PlayerData.attackBonus;
        dmgBonusPrice.text = "Dmg Price: " + (basePrice * (tempSaveReference.m_PlayerData.attackBonus) + basePrice);
        /*First, a check to see if the player has actually bought anything from here yet. Because the price scaling is based off
         * the player's current statistics, basePrice * 0 of a bonus means they purchase it for free
        */
        if (tempSaveReference.m_PlayerData.attackBonus > 0)
        {
            if (tempSaveReference.m_PlayerData.totalPoints >= basePrice * (tempSaveReference.m_PlayerData.attackBonus) +basePrice)
            {
                tempSaveReference.addDamageBonus(1);
                tempSaveReference.addPoints(-1 * (int)(basePrice * (tempSaveReference.m_PlayerData.attackBonus)));

                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempFileReference.playerData.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;

            }
        }
        else
        {
            if (tempSaveReference.m_PlayerData.totalPoints >= basePrice)
            {
                tempSaveReference.addDamageBonus(1);
                tempSaveReference.addPoints(-1 * (int)(basePrice));

                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempFileReference.playerData.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;

            }

        }

        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
        dmgBonusValue.text = "Dmg Value: " + tempSaveReference.m_PlayerData.attackBonus;
        dmgBonusPrice.text = "Dmg Price: " + (basePrice * (tempSaveReference.m_PlayerData.attackBonus) + basePrice);

    }

    public void addTTKBonus()
    {
        tempFileReference = GetComponent<FileManager>();
        tempSaveReference = tempFileReference.playerData;
        string pathResult;
        FileManager.LoadFromFile("PlayerSave01", out pathResult);
        tempSaveReference.LoadFromJson(pathResult);
        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
        dmgBonusValue.text = "Dmg Value: " + tempSaveReference.m_PlayerData.attackBonus;
        dmgBonusPrice.text = "Dmg Price: " + (basePrice * (tempSaveReference.m_PlayerData.attackBonus) + basePrice);

        if (tempSaveReference.m_PlayerData.TTKBonus > 0)
        {
            if (tempSaveReference.m_PlayerData.totalPoints >= basePrice * (tempSaveReference.m_PlayerData.TTKBonus) + basePrice)
            {
                tempSaveReference.addTTKBonus(1);
                tempSaveReference.addPoints(-1 * (int)(basePrice * (tempSaveReference.m_PlayerData.TTKBonus)));

                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempFileReference.playerData.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;

            }
        }
        else
        {
            if (tempSaveReference.m_PlayerData.totalPoints >= basePrice)
            {
                tempSaveReference.addTTKBonus(1);
                tempSaveReference.addPoints(-1 * (int)(basePrice));

                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempFileReference.playerData.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;
            }

        }

        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
        TTKBonusValue.text = "TTK Value: " + tempSaveReference.m_PlayerData.TTKBonus;
        TTKBonusPrice.text = "TTK Price: " + (basePrice * (tempSaveReference.m_PlayerData.TTKBonus) + basePrice);



    }

    public void addCPSBonus()
    {
        tempFileReference = GetComponent<FileManager>();
        tempSaveReference = tempFileReference.playerData;
        string pathResult;
        FileManager.LoadFromFile("PlayerSave01", out pathResult);
        tempSaveReference.LoadFromJson(pathResult);
        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
        dmgBonusValue.text = "Dmg Value: " + tempSaveReference.m_PlayerData.attackBonus;
        dmgBonusPrice.text = "Dmg Price: " + (basePrice * (tempSaveReference.m_PlayerData.attackBonus) + basePrice);
        if (tempSaveReference.m_PlayerData.ClickPerSecondBonus > 0)
        {
            if (tempSaveReference.m_PlayerData.totalPoints >= basePrice * ((10*tempSaveReference.m_PlayerData.ClickPerSecondBonus)) + basePrice)
            {
                tempSaveReference.addClickBonus(0.1f);
                tempSaveReference.addPoints(-1 * (int)(basePrice * (10 * tempSaveReference.m_PlayerData.ClickPerSecondBonus)));
                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempFileReference.playerData.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;


            }
        }
        else
        {
            if (tempSaveReference.m_PlayerData.totalPoints >= basePrice)
            {
                tempSaveReference.addClickBonus(0.1f);
                tempSaveReference.addPoints(-1 * (int)(basePrice));
                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempFileReference.playerData.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;


            }

        }

        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
        CPSBonusPrice.text = "CPS Price: " + (basePrice * ((10 * tempSaveReference.m_PlayerData.ClickPerSecondBonus)) + basePrice);
        CPSBonusValue.text = "CPS Value: " + tempSaveReference.m_PlayerData.ClickPerSecondBonus;

    }

    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void mainMenu()
    {
        tempFileReference = GetComponent<FileManager>();
        string pathResult;
        FileManager.LoadFromFile("PlayerSave01", out pathResult);
        tempFileReference.playerData.LoadFromJson(pathResult);
        MainMenuScripts shopMenuScript = GetComponent<MainMenuScripts>();
        shopMenuScript.showPlayerPoints();
        menuManager.setPlayMenu();
    }

    //Just a cleanup method in case the Shop Menu needs to be pulled up. It's just so that the player statistics are shown the most accurate
    public void cleanStartUp()
    {

        tempFileReference = GetComponent<FileManager>();
        string pathresult = "";
        FileManager.LoadFromFile("PlayerSave01", out pathresult);
        tempSaveReference = tempFileReference.playerData;
        tempSaveReference.LoadFromJson(pathresult);
        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
        dmgBonusValue.text = "Dmg Value: " + tempSaveReference.m_PlayerData.attackBonus;
        TTKBonusValue.text = "TTK Value: " + tempSaveReference.m_PlayerData.TTKBonus;
        CPSBonusValue.text = "CPS Value: " + tempSaveReference.m_PlayerData.ClickPerSecondBonus;
        if (tempSaveReference.m_PlayerData.attackBonus <= 0)
        {
            dmgBonusPrice.text = "Dmg Price: " + basePrice;
        }
        else
        {
            dmgBonusPrice.text = "Dmg Price: " + (basePrice * (tempSaveReference.m_PlayerData.attackBonus) + basePrice);

        }

        if(tempSaveReference.m_PlayerData.TTKBonus <= 0)
        {
            TTKBonusPrice.text = "TTK Price: " + basePrice;
        }
        else
        {
            TTKBonusPrice.text = "TTK Price: " + (basePrice * (tempSaveReference.m_PlayerData.TTKBonus) + basePrice);

        }

        if (tempSaveReference.m_PlayerData.ClickPerSecondBonus <= 0)
        {
            CPSBonusPrice.text = "CPS Price: " + basePrice;
        }
        else
        {
            CPSBonusPrice.text = "CPS Price: " + (basePrice * ((10 * tempSaveReference.m_PlayerData.ClickPerSecondBonus)) + basePrice);
        }

        if(tempSaveReference.playerInventory.Count > 0 && checkPurchaseStates(listofItems[0]))
        {
            itemOneText.text = "Purchased";
        }
        else
        {
            itemOneText.text = "Item 1 price: " + item1Price;
        }
        if (tempSaveReference.playerInventory.Count > 0 && checkPurchaseStates(listofItems[1]))
        {
            itemTwoText.text = "Purchased";
        }
        else
        {
            itemTwoText.text = "Item 2 price: " + item2Price;
        }
        if (tempSaveReference.playerInventory.Count > 0 && checkPurchaseStates(listofItems[2]))
        {
            itemThreeText.text = "Purchased";
        }
        else
        {
            itemThreeText.text = "Item 3 price: " + item3Price;
        }

    }

    public void buyItem1()
    {
        tempFileReference = GetComponent<FileManager>();
        string pathResult = "";
        FileManager.LoadFromFile("PlayerSave01", out pathResult);
        tempSaveReference.LoadFromJson(pathResult);
        tempSaveReference = tempFileReference.playerData;

        if (checkPurchaseStates(listofItems[0]))
        {
            Debug.Log("You can purchase this");
            if(tempSaveReference.m_PlayerData.totalPoints > item1Price)
            {
                tempSaveReference.addItem(listofItems[0]);
                tempSaveReference.addPoints(-1 * (item1Price));
                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempSaveReference.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;
                itemOneText.text = "Purchased";
            }

        }
        else
        {
            Debug.Log("You canNOT purchase this");
        }
        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;


    }

    public void buyItem2()
    {
        tempFileReference = GetComponent<FileManager>();
        string pathResult = "";
        FileManager.LoadFromFile("PlayerSave01", out pathResult);
        tempSaveReference.LoadFromJson(pathResult);
        tempSaveReference = tempFileReference.playerData;

        if (checkPurchaseStates(listofItems[1]))
        {
            Debug.Log("You can purchase this");
            if (tempSaveReference.m_PlayerData.totalPoints > item2Price)
            {
                tempSaveReference.addItem(listofItems[0]);
                tempSaveReference.addPoints(-1 * (item2Price));
                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempSaveReference.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;
                itemTwoText.text = "Purchased";
            }

        }
        else
        {
            Debug.Log("You canNOT purchase this");
        }
        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;

    }

    public void buyItem3()
    {
        tempFileReference = GetComponent<FileManager>();
        string pathResult = "";
        FileManager.LoadFromFile("PlayerSave01", out pathResult);
        tempSaveReference.LoadFromJson(pathResult);
        tempSaveReference = tempFileReference.playerData;
        if (checkPurchaseStates(listofItems[2]))
        {
            Debug.Log("You can purchase this");
            if (tempSaveReference.m_PlayerData.totalPoints > item2Price)
            {
                tempSaveReference.addItem(listofItems[2]);
                tempSaveReference.addPoints(-1 * (item2Price));
                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempSaveReference.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;
                itemThreeText.text = "Purchased";
            }

        }
        else
        {
            Debug.Log("You canNOT purchase this");
        }
        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;

    }

    public bool checkPurchaseStates(ItemData checkedValue)
    {
        tempFileReference = GetComponent<FileManager>();
        string pathresult = "";
        FileManager.LoadFromFile("PlayerSave01", out pathresult);
        tempFileReference.playerData.LoadFromJson(pathresult);
        tempSaveReference = tempFileReference.playerData;
        List<ItemData> playerInventory = tempSaveReference.playerInventory;

        for (int i = 0; i < playerInventory.Count; i++)
        {
            if (checkedValue == playerInventory[i])
            {
                return false;
            }
        }
        Debug.Log(tempSaveReference.toJson());
        return true;
    }
}

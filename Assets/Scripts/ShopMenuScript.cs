using UnityEngine;
using UnityEngine.SceneManagement;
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

    private MenuManager menuManager;



    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        if (basePrice <= 0)
        {
            basePrice = 10;
        }
        cleanStartUp();
        menuManager = FindAnyObjectByType<MenuManager>();

    }


    public void addDamageBonus()
    {
        tempFileReference = FindAnyObjectByType<FileManager>();
        tempSaveReference = tempFileReference.playerData;
        string pathResult;
        if (basePrice * (tempSaveReference.m_PlayerData.attackBonus) > 0)
        {
            if (tempSaveReference.m_PlayerData.totalPoints > basePrice * (tempSaveReference.m_PlayerData.attackBonus) + basePrice)
            {
                tempSaveReference.addDamageBonus(1);
                tempSaveReference.addPoints(-1 * (int)(basePrice * (tempSaveReference.m_PlayerData.attackBonus) + basePrice));

                string saveJSON = tempSaveReference.toJson();
                FileManager.WriteToFile("PlayerSave01", saveJSON);
                FileManager.LoadFromFile("PlayerSave01", out pathResult);
                tempFileReference.playerData.LoadFromJson(pathResult);
                tempSaveReference = tempFileReference.playerData;
            }
        }
        else
        {
            if (tempSaveReference.m_PlayerData.totalPoints > basePrice)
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
        tempFileReference = FindAnyObjectByType<FileManager>();
        tempSaveReference = tempFileReference.playerData;
        string pathResult;

        if (basePrice * (tempSaveReference.m_PlayerData.TTKBonus) > 0)
        {
            if (tempSaveReference.m_PlayerData.totalPoints >= basePrice * (tempSaveReference.m_PlayerData.TTKBonus) + basePrice)
            {
                tempSaveReference.addTTKBonus(1);
                tempSaveReference.addPoints(-1 * (int)(basePrice * (tempSaveReference.m_PlayerData.TTKBonus) + basePrice));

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
        tempFileReference = FindAnyObjectByType<FileManager>();
        tempSaveReference = tempFileReference.playerData;
        string pathResult;

        if (basePrice * (tempSaveReference.m_PlayerData.ClickPerSecondBonus) > 0)
        {
            if (tempSaveReference.m_PlayerData.totalPoints >= basePrice * ((10*tempSaveReference.m_PlayerData.ClickPerSecondBonus) + basePrice))
            {
                tempSaveReference.addClickBonus(0.1f);
                tempSaveReference.addPoints(-1 * (int)(basePrice * (10 * tempSaveReference.m_PlayerData.ClickPerSecondBonus) + basePrice));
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
        tempFileReference = FindAnyObjectByType<FileManager>();
        string pathResult;
        FileManager.LoadFromFile("PlayerSave01", out pathResult);
        tempFileReference.playerData.LoadFromJson(pathResult);
        MainMenuScripts shopMenuScript = FindAnyObjectByType<MainMenuScripts>();
        shopMenuScript.showPlayerPoints();
        menuManager.setPlayMenu();
    }

    public void cleanStartUp()
    {

        tempFileReference = FindAnyObjectByType<FileManager>();
        tempSaveReference = tempFileReference.playerData;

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
            CPSBonusPrice.text = "CPS Price: " + (basePrice * ((10 * tempSaveReference.m_PlayerData.ClickPerSecondBonus) + basePrice));
        }
        
    }
}

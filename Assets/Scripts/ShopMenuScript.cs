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
        tempFileReference = FindAnyObjectByType<FileManager>();
        tempSaveReference = tempFileReference.playerData;

        playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
        dmgBonusValue.text = "Dmg Value: " + tempSaveReference.m_PlayerData.attackBonus;
        TTKBonusValue.text = "TTK Value: " + tempSaveReference.m_PlayerData.TTKBonus;
        CPSBonusValue.text = "CPS Value: " + tempSaveReference.m_PlayerData.ClickPerSecondBonus;
        dmgBonusPrice.text = "Dmg Price: " + basePrice * (tempSaveReference.m_PlayerData.attackBonus);
        TTKBonusPrice.text = "TTK Price: " + basePrice * (tempSaveReference.m_PlayerData.TTKBonus);
        CPSBonusPrice.text = "CPS Price: " + basePrice * (tempSaveReference.m_PlayerData.ClickPerSecondBonus);
        menuManager = FindAnyObjectByType<MenuManager>();

    }


    public void addDamageBonus()
    {
        tempFileReference = FindAnyObjectByType<FileManager>();
        tempSaveReference = tempFileReference.playerData;
        if (tempSaveReference.m_PlayerData.totalPoints > basePrice * (tempSaveReference.m_PlayerData.attackBonus))
        {
            tempSaveReference.addDamageBonus(1);
            tempSaveReference.addPoints(-1 * (int)(basePrice * (tempSaveReference.m_PlayerData.attackBonus)));

            string saveJSON = tempSaveReference.toJson();
            FileManager.WriteToFile("PlayerSave01", saveJSON);
            if (saveJSON == "")
            {
                Debug.Log("There is no data");
            }
            else
            {
                Debug.Log(saveJSON);
            }
            playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
            dmgBonusValue.text = "Dmg Value: " + tempSaveReference.m_PlayerData.attackBonus;
            dmgBonusPrice.text = "Dmg Price: " + basePrice * (tempSaveReference.m_PlayerData.attackBonus);
        }
        
    }

    public void addTTKBonus()
    {
        tempFileReference = FindAnyObjectByType<FileManager>();
        tempSaveReference = tempFileReference.playerData;

        if (tempSaveReference.m_PlayerData.totalPoints > basePrice * (tempSaveReference.m_PlayerData.TTKBonus))
        {
            tempSaveReference.addTTKBonus(1);
            tempSaveReference.addPoints(-1 * (int)(basePrice * (tempSaveReference.m_PlayerData.TTKBonus)));

            string saveJSON = tempSaveReference.toJson();
            FileManager.WriteToFile("PlayerSave01", saveJSON);
            if (saveJSON == "")
            {
                Debug.Log("There is no data");
            }
            else
            {
                Debug.Log(saveJSON);
            }
            playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
            TTKBonusValue.text = "TTK Value: " + tempSaveReference.m_PlayerData.TTKBonus;
            TTKBonusPrice.text = "TTK Price: " + basePrice * (tempSaveReference.m_PlayerData.TTKBonus);
        }
        
    }

    public void addCPSBonus()
    {
        tempFileReference = FindAnyObjectByType<FileManager>();
        tempSaveReference = tempFileReference.playerData;
        if (tempSaveReference.m_PlayerData.totalPoints > basePrice * (tempSaveReference.m_PlayerData.ClickPerSecondBonus))
        {
            tempSaveReference.addClickBonus(0.1f);
            tempSaveReference.addPoints(-1 * (int)(basePrice * (tempSaveReference.m_PlayerData.ClickPerSecondBonus)));
            string saveJSON = tempSaveReference.toJson();
            FileManager.WriteToFile("PlayerSave01", saveJSON);
            if (saveJSON == "")
            {
                Debug.Log("There is no data");
            }
            else
            {
                Debug.Log(saveJSON);
            }
            playerPoints.text = "Points: " + tempSaveReference.m_PlayerData.totalPoints;
            CPSBonusPrice.text = "CPS Price: " + basePrice * (tempSaveReference.m_PlayerData.ClickPerSecondBonus);
            CPSBonusValue.text = "CPS Value: " + tempSaveReference.m_PlayerData.ClickPerSecondBonus;


        }

    }

    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void mainMenu()
    {
        menuManager.setPlayMenu();
    }
}

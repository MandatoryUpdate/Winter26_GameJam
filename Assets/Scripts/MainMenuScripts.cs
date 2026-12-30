using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuScripts : MonoBehaviour
{
    [SerializeField] TMP_Text pointText;
    private MenuManager menuManager;


    private void Start()
    {
        showPlayerPoints();
        menuManager = GetComponent<MenuManager>();

    }
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void quitGame()
    {
        Application.Quit();
    }

    public void showPlayerPoints()
    {
        FileManager tempData = GetComponent<FileManager>();
        SaveData tempDataSave = tempData.playerData;
        if(tempDataSave != null)
        {
            pointText.text = "Total Points: " + tempDataSave.m_PlayerData.totalPoints;
            Debug.Log(tempDataSave.toJson());
        }
        else
        {
            pointText.text = "Total Points: ";
        }
    }


    public void resetPlayerData()
    {
        SaveData tempData = new SaveData();
        FileManager.WriteToFile("PlayerSave01", tempData.toJson());
        pointText.text = "Total Points: 0";
    }
    public void openShop()
    {
        FileManager tempFileReference = GetComponent<FileManager>();
        string pathResult;
        FileManager.LoadFromFile("PlayerSave01", out pathResult);
        tempFileReference.playerData.LoadFromJson(pathResult);

        ShopMenuScript shopMenuScript = GetComponent<ShopMenuScript>();
        shopMenuScript.cleanStartUp();
        MenuManager menuManager = GetComponent<MenuManager>();
        menuManager.setLoseMenu(0);
    }
}

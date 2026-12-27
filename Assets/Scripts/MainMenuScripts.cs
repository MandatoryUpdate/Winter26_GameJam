using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuScripts : MonoBehaviour
{
    [SerializeField] TMP_Text pointText;

    private void Start()
    {
        showPlayerPoints();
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
        FileManager tempData = FindAnyObjectByType<FileManager>();
        SaveData tempDataSave = tempData.returnPlayerData();
        if(tempDataSave != null)
        {
            pointText.text = "Total Points: " + tempDataSave.m_PlayerData.totalPoints;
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
        Application.Quit();
    }
}

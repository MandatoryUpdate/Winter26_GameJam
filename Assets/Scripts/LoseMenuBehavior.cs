using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoseMenuBehavior : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;

    public void setPoints(int points)
    {
        scoreText.text = "Points Earned: " + points.ToString();
    }


    public void RestartGame()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    public void MainMenu()
    {
        FileManager tempManagerReference = GetComponent<FileManager>();
        SceneManager.LoadScene("MainMenuScene");
    }
}

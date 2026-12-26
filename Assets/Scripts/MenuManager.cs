using UnityEngine;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [SerializeField] CanvasGroup gameMenu;
    [SerializeField] CanvasGroup loseMenu;

    private void Awake()
    {
        setPlayMenu();
    }

    public void setPlayMenu()
    {
        loseMenu.alpha = 0f;
        loseMenu.interactable = false;
        loseMenu.blocksRaycasts = false;

        gameMenu.alpha = 1f;
        gameMenu.interactable = true;
        gameMenu.blocksRaycasts = true;
    }


    public void setLoseMenu(int pointsEarned)
    {
        gameMenu.alpha = 0f;
        gameMenu.interactable = false;
        gameMenu.blocksRaycasts = false;

        loseMenu.alpha = 1f;
        loseMenu.interactable = true;
        loseMenu.blocksRaycasts = true;

        if(loseMenu.GetComponent<LoseMenuBehavior>())
        {
            loseMenu.GetComponent<LoseMenuBehavior>().setPoints(pointsEarned);
        }
    }
}

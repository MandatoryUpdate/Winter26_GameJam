using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{

    public TMP_Text scoreText;
    public TMP_Text failedItemsText;
    public TMP_Text TimeTillText;
    [SerializeField] int maxAllowedLost;
    private MenuManager menuManager;
    private Objects_Interactable_Manager objectManager;

    int points = 0;
    int failedItems = 0;


    private void Start()
    {
        menuManager = GetComponent<MenuManager>();
        objectManager = GetComponent<Objects_Interactable_Manager>();
        scoreText.text = points.ToString() + " POINTS";
        TimeTillText.text = "Time Till Death: ";
        failedItemsText.text = failedItems.ToString() + "/" + maxAllowedLost.ToString() + " failed items";
        if (maxAllowedLost <= 0)
        {
            maxAllowedLost = 3;
        }
    }

    public void addPoints(int pointsToAdd)
    {
        points += pointsToAdd;
        scoreText.text = points.ToString() + " POINTS";
    }

    

    public void addFailedItem()
    {
        failedItems++;
        failedItemsText.text = failedItems.ToString() + "/" + maxAllowedLost.ToString() + " failed items";
        checkLossStatus();

    }

    public void AdjustTimeTill(float TimeTill)
    {
        if(!Mathf.Approximately(TimeTill, 0))
        {
            TimeTillText.text = "Time Till Death: "  + Mathf.RoundToInt(TimeTill).ToString();

        }
        else
        {
          TimeTillText.text = "Time Till Death: ";
        }
    }

    private void checkLossStatus()
    {
        if(failedItems >= maxAllowedLost)
        {
            objectManager.setShouldThisEvenWork(false);
            PlayerInputs playerReference = GetComponent<PlayerInputs>();
            playerReference.deleteInventory();
            menuManager.setLoseMenu(points);
        }
    }
}

using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public TMP_Text scoreText;
    public TMP_Text failedItemsText;
    public TMP_Text TimeTillText;

    int points = 0;
    int failedItems = 0;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        scoreText.text = points.ToString() + " POINTS";
        TimeTillText.text = "Time Till Death: ";
        failedItemsText.text = failedItems.ToString() + " failed items";
    }

    public void addPoints(int pointsToAdd)
    {
        points += pointsToAdd;
        scoreText.text = points.ToString() + " POINTS";
    }

    

    public void addFailedItem()
    {
        failedItems++;
        failedItemsText.text = failedItems.ToString() + " failed items";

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
}

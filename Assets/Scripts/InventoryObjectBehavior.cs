using UnityEngine;

public class InventoryObjectBehavior : MonoBehaviour
{
    public ItemData itemData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(itemData)
        {
            SpriteRenderer icon = GetComponent<SpriteRenderer>();
            if (icon != null)
            {
                icon.sprite = itemData.icon;
            }

        }
        Debug.Log("I exist");

    }


    public bool returnEventTrigger()
    {
        return itemData.triggerEvent;
    }

    public string returnItemName()
    {
        return itemData.itemName;
    }

    public void setSprite(Sprite sprite)
    {
        itemData.icon = sprite;
    }

    public int returnDamageBonus()
    {
        return itemData.damageBonus;
    }

    public int returnTimeEffect()
    {
        return (int)itemData.clickTimeEffect;
    }
}

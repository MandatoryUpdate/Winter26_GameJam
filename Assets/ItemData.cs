using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public Sprite icon;
    public string itemName;
    public float clickTimeBonus;
    public int damageBonus;


    public int returnDamageBonus()
    {
        return damageBonus;
    }

    public float returnClickTimeBonus()
    {
        return clickTimeBonus;
    }
}

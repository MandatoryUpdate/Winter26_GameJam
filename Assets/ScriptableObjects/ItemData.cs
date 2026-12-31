using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public Sprite icon;
    public string itemName;
    public float clickTimeEffect;
    public int damageBonus;
    public bool triggerEvent;


}

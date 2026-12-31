using UnityEngine;
using System.Collections.Generic;
using System.IO;

[System.Serializable]
public class SaveData
{
    [System.Serializable]
    public struct PlayerData
    {
        public float ClickPerSecondBonus;
        public int totalPoints;
        public int attackBonus;
        public float TTKBonus;
    }

    public PlayerData m_PlayerData;
    public List<ItemData> playerInventory;

    //Converts a given string into a Json file to be saved.
    public string toJson()
    {
        return JsonUtility.ToJson(this);
    }

    //Converts the JsonUtility Save file into a string that the File Manager can read
    public void LoadFromJson(string a_Json)
    {
        JsonUtility.FromJsonOverwrite(a_Json, this);
    }

    public void addPoints(int value)
    {
        m_PlayerData.totalPoints += value;
    }

    public void addDamageBonus(int value)
    {
        m_PlayerData.attackBonus += value;
    }

    public void addTTKBonus(int value)
    {
        m_PlayerData.TTKBonus += value;
    }

    public void addClickBonus(float value)
    {
        m_PlayerData.ClickPerSecondBonus += value;
    }

    public void addItem(ItemData value)
    {
        playerInventory.Add(value);
    }


    //This interface is useless.
    public interface ISaveable
    {
        void PopulateSaveData(SaveData a_SaveData);
        void LoadFromSaveData(SaveData a_SaveData);
    }
}

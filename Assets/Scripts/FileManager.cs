using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.IO;

public class FileManager : MonoBehaviour
{
    private SaveData playerData;
    private string pathResult;

    private void Awake()
    {
        playerData = new SaveData();

        LoadFromFile("PlayerSave01", out pathResult);

        if(pathResult != "")
        {
            playerData.LoadFromJson(pathResult);
        }
        else
        {
            WriteToFile("PlayerSave01", playerData.toJson());
            playerData.LoadFromJson(pathResult);
        }
    }

    
    public static bool WriteToFile(string a_FileName, string a_FileContents)
    {
        var fullPath = Path.Combine(Application.persistentDataPath, a_FileName);

        try
        {
            File.WriteAllText(fullPath, a_FileContents);
            return true;
        }
        catch (IOException e)
        {
            Debug.LogError($"failed to write to {fullPath} with exception {e}");
        }
        return false;
    }

    public static bool LoadFromFile(string a_FileName, out string result)
    {
        var fullPath = Path.Combine(Application.persistentDataPath, a_FileName);
        try
        {
            result = File.ReadAllText(fullPath);
            return true;
        }
        catch (IOException e)
        {
            Debug.LogError($"failed to read from {fullPath} with exception {e}");
            result = "";
            return false;
        }
    }

    public SaveData returnPlayerData()
    {
        return playerData;
    }

}

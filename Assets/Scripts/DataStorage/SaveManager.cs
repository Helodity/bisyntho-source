using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class SaveManager : PersistentSingleton<SaveManager>
{
    #region static
    static bool HasLoadedFile = false;
    static GameSave CurSave;

    public static void SetFloat(string key, float value) {
        if(CurSave.SavedFloats.ContainsKey(key))
            CurSave.SavedFloats[key] = value;
        else
            CurSave.SavedFloats.TryAdd(key, value);
    }
    public static void SetInt(string key, int value) {
        if(CurSave.SavedInts.ContainsKey(key))
            CurSave.SavedInts[key] = value;
        else
            CurSave.SavedInts.TryAdd(key, value);
    }
    public static void SetBool(string key, bool value) {
        if(CurSave.SavedBools.ContainsKey(key))
            CurSave.SavedBools[key] = value;
        else
            CurSave.SavedBools.TryAdd(key, value);
    }
    public static void SetString(string key, string value) {
        if(CurSave.SavedStrings.ContainsKey(key))
            CurSave.SavedStrings[key] = value;
        else
            CurSave.SavedStrings.TryAdd(key, value);
    }

    public static string GetString(string key, string defValue = "") {
        LoadFileIfNeeded();
        if(CurSave.SavedStrings.TryGetValue(key, out string value)) {
            return value;
        }
        return defValue;
    }
    public static float GetFloat (string key, float defValue = 0) {
        LoadFileIfNeeded();
        if(CurSave.SavedFloats.TryGetValue(key, out float value)) {
            return value;
        }
        return defValue;
    }
    public static int GetInt(string key, int defValue = 0) {
        LoadFileIfNeeded();
        if(CurSave.SavedInts.TryGetValue(key, out int value)) {
            return value;
        }
        return defValue;
    }
    public static bool GetBool(string key, bool defValue = false) {
        LoadFileIfNeeded();
        if(CurSave.SavedBools.TryGetValue(key, out bool value)) { 
            return value;
        }
        return defValue;
    }

    static void LoadFileIfNeeded() {
        if(HasLoadedFile)
            return;
        LoadGameSave();
    }

    public static void LoadGameSave() {
        if(File.Exists(GetFilePath())) {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream stream = new FileStream(GetFilePath(), FileMode.Open);

            CurSave = (GameSave)bf.Deserialize(stream);
            stream.Close();
        } else {
            //If no file exists, create a new blank save.
            CurSave = new GameSave();
        }
        HasLoadedFile = true;
    }

    public static void DeleteSave() {
        CurSave = new GameSave();
        Save();
    }
    public static void Save() {
        if(!HasLoadedFile)
            return;
        BinaryFormatter bf = new BinaryFormatter();
        FileStream stream = new FileStream(GetFilePath(), FileMode.Create);

        bf.Serialize(stream, CurSave);
        stream.Close();
    }
    static string GetFilePath() {
        return Application.persistentDataPath + "/GameSave.sav";
    }
    #endregion

#if UNITY_ANDROID
    private void OnApplicationFocus(bool focus) {
        if(!focus) {
            Save();
        }
    }
#endif

    private void OnApplicationQuit() {
        Save();
    }
}

[Serializable]
public class GameSave {
    public Dictionary<string, float> SavedFloats = new Dictionary<string, float>();
    public Dictionary<string, int> SavedInts = new Dictionary<string, int>();
    public Dictionary<string, string> SavedStrings = new Dictionary<string, string>();
    public Dictionary<string, bool> SavedBools = new Dictionary<string, bool>();
}


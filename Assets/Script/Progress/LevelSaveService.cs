
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LevelSaveService
{
    private const string FileName = "level_Progress.json";

    public static string SavePath//存储位置
    {
        get { return Path.Combine(Application.persistentDataPath, FileName); }
    }

    public static LevelProgressData Load()
    {
        if (!File.Exists(SavePath))
        {
            return new LevelProgressData();
        }

        try
        {
            string json = File.ReadAllText(SavePath);
          
            LevelProgressData data = JsonUtility.FromJson<LevelProgressData>(json);

            if (data == null) data = new LevelProgressData();
            if (data.levels == null) data.levels = new List<LevelProgressRecord>();

            return data;
        }
        catch(Exception e)
        {
            Debug.LogWarning("读取关卡进度数据失败：" + e.Message);
            return new LevelProgressData();
        }
    }

    public static void Save(LevelProgressData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
        }
        catch(Exception e)
        {
            Debug.Log("保存关卡进度数据失败：" + e.Message);
        }

    }

    public static void Delete()
    {
        try
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("删除关卡进度失败：" + e.Message);
        }
    }

}

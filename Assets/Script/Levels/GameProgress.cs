
using UnityEngine;

public class GameProgress : MonoBehaviour//关卡进度，存储要改JSON
{
    private const int MaxLevel = 4;
    private const string UnlockedKey = "Demo1_UnlockedLevel";
   

    public static int UnlockedLevel//最近没解锁关
    {
        get { return PlayerPrefs.GetInt(UnlockedKey, 1); }
        private set { PlayerPrefs.SetInt(UnlockedKey, Mathf.Clamp(value, 1, MaxLevel)); }
    }

    public static bool IsLevelUnlocked(int levelId)//此关是否解锁
    {
        if (levelId == 1)
        {
            return true;
        }
        LevelProgressData data = LevelSaveService.Load();
        LevelProgressRecord record = FindRecord(data, levelId);

        return record != null && record.unlocked;
    }
    public static void MarkLevelCleared(int levelId, int apples,int nextLevelId)//此关结算
    {
        LevelProgressData data = LevelSaveService.Load();
        LevelProgressRecord record = GetOrCreateRecord(data, levelId);
        record.unlocked = true;

        if (record.bestApples < apples)
        {
            record.bestApples = apples;
        }
        //最后一关，通关传0
        if (nextLevelId > 0)
        {
            LevelProgressRecord next = GetOrCreateRecord(data, nextLevelId);
            next.unlocked = true;
        }

        LevelSaveService.Save(data);
    }

    public static int GetBestApples(int levelId)
    {
        LevelProgressData data = LevelSaveService.Load();
        LevelProgressRecord record = FindRecord(data, levelId);
        return record != null ? record.bestApples : 0;
    }
    private static string GetBestApplesKey(int level)
    {
        return "Demo1_BestApples_Level" + level;
    }


    // 测试用：清空本游戏的进度
    public static void ResetProgress()
    {
        LevelSaveService.Delete();
    }


    //私有区
    private static LevelProgressRecord FindRecord(LevelProgressData data, int levelId)
    {
        foreach (LevelProgressRecord record in data.levels)
        {
            if (record.id == levelId)
            {
                return record;
            }
        }
        return null;
    }

    private static LevelProgressRecord GetOrCreateRecord(LevelProgressData data, int levelId)
    {
        LevelProgressRecord record = FindRecord(data, levelId);

        if (record == null)
        {
            record = new LevelProgressRecord();
            record.id = levelId;
            data.levels.Add(record);
        }

        return record;
    }
}

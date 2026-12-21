
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="LevelCatalog",menuName = "Game/Level Catalog")]
public class LevelCatalog : ScriptableObject
{
    //维护一个关卡levelEntry类的数组
    [SerializeField] private List<LevelEntry> levels = new List<LevelEntry>();

    //提供一些方法
    //添加元素：手动拉取加入。
    //获取元素、遍历数组。获取长度,根据下标获取元素，或反过来，还有获取后一个元素
    public int Count => levels.Count;

    public LevelEntry GetByIndex(int index)
    {
        if (index < 0 || index >= levels.Count) return null;

        return levels[index];

    }

    public LevelEntry GetById(int id)
    {
        foreach(LevelEntry entry in levels){
            if (entry.id == id) return entry;
        }
        return null;
    }

    public LevelEntry GetBySceneName(string name)
    {
        //string s = SceneManager.GetActiveScene().name;
        foreach(LevelEntry entry in levels)
        {
            if (name == entry.sceneName) return entry;

        }

        return null;
    }

    //下一关//感觉就是getById
    public LevelEntry GetNext(int id)
    {
        for (int i = 0; i < levels.Count; i++)
        {
            if (levels[i].id == id)
            {
                if (i + 1 < levels.Count)
                    return levels[i + 1];

                return null;
            }
        }
        return null;
    }

}

using System;
using System.Collections.Generic;

[Serializable]
public class LevelProgressRecord//´Ë¹Ø¼ÇÂ¼
{
    public int id;
    public bool unlocked;
    public int bestApples;

}

public class LevelProgressData
{
    public int version=1;
    public List<LevelProgressRecord> levels = new List<LevelProgressRecord>();
}
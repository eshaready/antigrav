using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelCompleteEvent
{
    public string level;

    public LevelCompleteEvent(string _level)
    {
        level = _level;
    }
}
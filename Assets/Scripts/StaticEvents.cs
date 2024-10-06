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

public class GravityChangingEvent
{
    public bool done_changing;

    public GravityChangingEvent(bool _done_changing)
    {
        done_changing = _done_changing;
    }
}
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

public class DiedEvent { }

public class GravityChangingEvent
{
    public bool done_changing;

    public GravityChangingEvent(bool _done_changing)
    {
        done_changing = _done_changing;
    }
}

public class JumpEvent
{
    public bool currently_jumping;

    public JumpEvent(bool _currently_jumping)
    {
        currently_jumping = _currently_jumping;
    }
}

public class StarSpawnEvent { }

public class CollectedEvent { }

public class MenuEvent { }
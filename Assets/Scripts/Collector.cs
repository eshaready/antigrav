using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collector : MonoBehaviour
{
    static int totalStars;
    int levelStars;
    Subscription<LevelCompleteEvent> goalreached;
    Subscription<DiedEvent> died;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this);
        goalreached = EventBus.Subscribe<LevelCompleteEvent>(AddLevelStarsToTotal);
        died = EventBus.Subscribe<DiedEvent>(DiedResetStars);
        totalStars = 0;
        levelStars = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void AddLevelStarsToTotal (LevelCompleteEvent e)
    {
        totalStars += levelStars;
        levelStars = 0;
    }

    private void DiedResetStars (DiedEvent e)
    {
        levelStars = 0;
    }

    public void collectStar()
    {
        levelStars++;
    }

    public int getStarNum()
    {
        return totalStars + levelStars;
    }
}

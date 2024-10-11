using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collector : MonoBehaviour
{
    private static Collector _instance;

    static int totalStars;
    int levelStars;
    Subscription<LevelCompleteEvent> goalreached;
    Subscription<DiedEvent> died;
    Subscription<MenuEvent> menu;


    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this);
        goalreached = EventBus.Subscribe<LevelCompleteEvent>(AddLevelStarsToTotal);
        died = EventBus.Subscribe<DiedEvent>(DiedResetStars);
        menu = EventBus.Subscribe<MenuEvent>(MenuResetStars);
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

    private void MenuResetStars (MenuEvent e)
    {
        levelStars = 0;
    }

    public void collectStar()
    {
        EventBus.Publish<CollectedEvent>(new CollectedEvent());
        levelStars++;
    }

    public void minusStar()
    {
        totalStars--;
    }

    public int getStarNum()
    {
        return totalStars + levelStars;
    }
}

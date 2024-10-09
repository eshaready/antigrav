using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectHandler : MonoBehaviour
{
    AudioSource audioSource;
    public AudioClip hitGroundSound;
    public AudioClip deadSound;
    public AudioClip changingGravitySound;
    public AudioClip levelCompleteSound;
    public AudioClip collectionSound;
    public AudioClip starSpawnSound;

    Subscription<LevelCompleteEvent> levelComplete;
    Subscription<DiedEvent> died;
    Subscription<GravityChangingEvent> gravityChanging;
    Subscription<JumpEvent> jumping;
    Subscription<CollectedEvent> collected;
    Subscription<StarSpawnEvent> starSpawned;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        levelComplete = EventBus.Subscribe<LevelCompleteEvent>(LevelComplete);
        died = EventBus.Subscribe<DiedEvent>(Died);
        gravityChanging = EventBus.Subscribe<GravityChangingEvent>(GravityChanged);
        jumping = EventBus.Subscribe<JumpEvent>(Jumped);
        collected = EventBus.Subscribe<CollectedEvent>(Collected);
        starSpawned = EventBus.Subscribe<StarSpawnEvent>(StarSpawned);
    }

    void LevelComplete(LevelCompleteEvent e)
    {
        audioSource.PlayOneShot(levelCompleteSound);
    }

    void Died(DiedEvent e)
    {
        audioSource.PlayOneShot(deadSound);
    }

    void GravityChanged(GravityChangingEvent e)
    {
        if (e.done_changing)
        {
            audioSource.PlayOneShot(hitGroundSound);
        } else
        {
            audioSource.PlayOneShot(changingGravitySound);
        }
    }

    void Jumped(JumpEvent e)
    {
        if (!e.currently_jumping)
        {
            audioSource.PlayOneShot(hitGroundSound);
        }
    }

    void Collected(CollectedEvent e)
    {
        audioSource.PlayOneShot(collectionSound);
    }

    void StarSpawned(StarSpawnEvent e)
    {
        audioSource.PlayOneShot(starSpawnSound);
    }
}

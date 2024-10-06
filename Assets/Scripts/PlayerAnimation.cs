using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    Rigidbody rb;
    SpriteRenderer sr;
    Subscription<GravityChangingEvent> gravityChangingEvent;

    public List<Sprite> rightNormalSprites;
    public List<Sprite> leftNormalSprites;
    public List<Sprite> rightReverseSprites;
    public List<Sprite> leftReverseSprites;
    public List<Sprite> ballSprites;
    List<Sprite> currentSprites;

    bool changing_gravity;
    Coroutine animate;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        sr = GetComponent<SpriteRenderer>();
        changing_gravity = false;
        currentSprites = rightNormalSprites;
        gravityChangingEvent = EventBus.Subscribe<GravityChangingEvent>(GravityChangeAnimations);
        animate = StartCoroutine(Animate());
    }

    // Update is called once per frame
    void Update()
    {
        if (!changing_gravity)
        {
            if (rb.velocity.x >= 0 && !AntiGravity.reverse_gravity)
            {
                currentSprites = rightNormalSprites;
            }
            else if (rb.velocity.x < 0 && !AntiGravity.reverse_gravity)
            {
                currentSprites = leftNormalSprites;
            }
            else if (rb.velocity.x >= 0 && AntiGravity.reverse_gravity)
            {
                currentSprites = rightReverseSprites;
            }
            else if (rb.velocity.x < 0 && AntiGravity.reverse_gravity)
            {
                currentSprites = leftReverseSprites;
            }
        }
    }

    IEnumerator Animate()
    {
        while (true)
        {
            for (int i = 0; i < currentSprites.Count; i++)
            {
                sr.sprite = currentSprites[i];
                yield return new WaitForSeconds(0.25f);
            }
        }
    }

    void GravityChangeAnimations(GravityChangingEvent e)
    {
        if (!e.done_changing)
        {
            changing_gravity = true;
            currentSprites = ballSprites;
        } else
        {
            changing_gravity = false;
        }
    }
}

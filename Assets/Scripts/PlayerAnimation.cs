using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    Rigidbody rb;
    SpriteRenderer sr;
    Subscription<GravityChangingEvent> gravityChangingEvent;
    Subscription<JumpEvent> jumpEvent;

    public List<Sprite> rightNormalSprites;
    public List<Sprite> leftNormalSprites;
    public List<Sprite> rightReverseSprites;
    public List<Sprite> leftReverseSprites;
    public List<Sprite> ballSprites;
    public List<Sprite> rightNormalJump;
    public List<Sprite> leftNormalJump;
    public List<Sprite> rightReverseJump;
    public List<Sprite> leftReverseJump;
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
        jumpEvent = EventBus.Subscribe<JumpEvent>(JumpAnimations);
        animate = StartCoroutine(Animate());
    }

    // Update is called once per frame
    void Update()
    {
        if (!changing_gravity)
        {
            if (!AntiGravity.reverse_gravity)
            {
                if (rb.velocity.x > 0)
                {
                    currentSprites = rightNormalSprites;
                }
                else if (rb.velocity.x < -0)
                {
                    currentSprites = leftNormalSprites;
                }
                else
                {
                    currentSprites = new List<Sprite>() { currentSprites[0] };
                }
            } else
            {
                if (rb.velocity.x > 0)
                {
                    currentSprites = rightReverseSprites;
                } else if (rb.velocity.x < 0)
                {
                    currentSprites = leftReverseSprites;
                } else
                {
                    currentSprites = new List<Sprite>() { currentSprites[0] };
                }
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

    void JumpAnimations(JumpEvent e)
    {
        if (e.currently_jumping)
        {
            if (rb.velocity.x >= 0 && !AntiGravity.reverse_gravity)
            {
                currentSprites = rightNormalJump;
            }
            else if (rb.velocity.x < 0 && !AntiGravity.reverse_gravity)
            {
                currentSprites = leftNormalJump;
            }
            else if (rb.velocity.x >= 0 && AntiGravity.reverse_gravity)
            {
                currentSprites = rightReverseJump;
            }
            else if (rb.velocity.x < 0 && AntiGravity.reverse_gravity)
            {
                currentSprites = leftReverseJump;
            }
        } else
        {
            if (!AntiGravity.reverse_gravity)
            {
                if (rb.velocity.x > 0)
                {
                    currentSprites = rightNormalSprites;
                }
                else if (rb.velocity.x < -0)
                {
                    currentSprites = leftNormalSprites;
                }
                else
                {
                    currentSprites = new List<Sprite>() { currentSprites[0] };
                }
            }
            else
            {
                if (rb.velocity.x > 0)
                {
                    currentSprites = rightReverseSprites;
                }
                else if (rb.velocity.x < 0)
                {
                    currentSprites = leftReverseSprites;
                }
                else
                {
                    currentSprites = new List<Sprite>() { currentSprites[0] };
                }
            }
        }
    }
}

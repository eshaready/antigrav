using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowKeyMovement : MonoBehaviour
{
    Rigidbody rb;
    public float movementSpeed = 3f;
    public float jumpSpeed = 1f;
    bool currently_jumping;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHorizontal();
        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) && !currently_jumping)
        {
            Jump();
        }
    }

    void UpdateHorizontal()
    {
        float horizontal_input = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(horizontal_input * movementSpeed, rb.velocity.y);
    }

    void Jump()
    {
        currently_jumping = true;
        if (AntiGravity.reverse_gravity)
        {
            //Debug.Log("Trying to jump down!");
            rb.velocity = new Vector2(rb.velocity.x, -jumpSpeed);
        } else
        {
            //Debug.Log("Trying to jump up!");
            rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Ground"))
        {
            currently_jumping = false;
        }
    }
}

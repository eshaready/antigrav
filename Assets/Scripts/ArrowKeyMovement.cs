using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowKeyMovement : MonoBehaviour
{
    Rigidbody rb;
    public float movementSpeed = 3f;
    public float jumpSpeed = 1f;
    public float maxSpeed = 5f;
    bool currently_jumping;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Arrow key movement starting up");
        currently_jumping = false;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHorizontal();
        if (Input.GetKeyDown(KeyCode.Space) && !currently_jumping)
        {
            Jump();
        }
    }

    void UpdateHorizontal()
    {
        float horizontal_input = Input.GetAxisRaw("Horizontal");
        float horizontal_velocity = rb.velocity.x + horizontal_input * movementSpeed;
        if (horizontal_velocity > maxSpeed)
        {
            horizontal_velocity = maxSpeed;
        } else if (horizontal_velocity < maxSpeed * -1)
        {
            horizontal_velocity = maxSpeed * -1;
        }
        rb.velocity = new Vector2(horizontal_velocity, rb.velocity.y);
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
        //Debug.Log("Player ran into " + collision.gameObject);
        if (collision.transform.CompareTag("Ground"))
        {
            currently_jumping = false;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ArrowKeyMovement : MonoBehaviour
{
    Rigidbody rb;
    public float movementSpeed = 3f;
    public float jumpSpeed = 1f;
    public float maxSpeed = 5f;
    public bool on_ground;
    bool jumping;
    bool stopjumping;
    public float horizontalInAirDampening = 0.9f;

    private void Awake()
    {
        on_ground = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        on_ground = false;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHorizontal();
        if (Input.GetKeyDown(KeyCode.Space) && on_ground)
        {
            EventBus.Publish<JumpEvent>(new JumpEvent(true));
            jumping = true;
        }
        if (Input.GetKeyUp(KeyCode.Space) && !on_ground)
        {
            stopjumping = true;
        }
        if (Input.GetKeyDown(KeyCode.Escape) && SceneManager.GetActiveScene().name != "Menu")
        {
            EventBus.Publish<MenuEvent>(new MenuEvent());
            SceneManager.LoadScene("Menu");
        }
    }

    private void FixedUpdate()
    {
        if (jumping)
        {
            if (AntiGravity.reverse_gravity)
            {
                rb.velocity = new Vector2(rb.velocity.x, -jumpSpeed);
            }
            else
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
            }
            jumping = false;
        } else if (stopjumping)
        {
            if (AntiGravity.reverse_gravity)
            {
                if (rb.velocity.y < -jumpSpeed/3)
                {
                    rb.velocity = new Vector2(rb.velocity.x, -jumpSpeed / 3);
                }
            }
            else
            {
                if (rb.velocity.y > jumpSpeed/3)
                {
                    rb.velocity = new Vector2(rb.velocity.x, jumpSpeed / 3);
                }
            }
            stopjumping = false;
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
        if (!on_ground)
        {
            horizontal_velocity *= horizontalInAirDampening;
        }
        rb.velocity = new Vector2(horizontal_velocity, rb.velocity.y);
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("Player ran into " + collision.gameObject);
        if (collision.transform.CompareTag("Ground"))
        {
            EventBus.Publish<JumpEvent>(new JumpEvent(false));
            on_ground = true;
            jumping = false;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.CompareTag("Ground"))
        {
            on_ground = false;
        }
    }
}

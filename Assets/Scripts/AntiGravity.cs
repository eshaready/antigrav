using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AntiGravity : MonoBehaviour
{
    Rigidbody rb;
    Vector3 current_gravity;
    public static bool reverse_gravity = false;
    bool currently_changing_gravity;

    private void Awake()
    {
        Physics.gravity = new Vector3(0, -20, 0);
        current_gravity = Physics.gravity;
        reverse_gravity = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        current_gravity = Physics.gravity;
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)) && !currently_changing_gravity && transform.CompareTag("Player"))
        {
            if (!currently_changing_gravity)
            {
                EventBus.Publish<GravityChangingEvent>(new GravityChangingEvent(false));
            }
            currently_changing_gravity = true;
            Physics.gravity = -current_gravity;
            current_gravity = -current_gravity;
            reverse_gravity = !reverse_gravity;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Ground") && transform.CompareTag("Player"))
        {
            //Debug.Log("Gravity is no longer changing");
            if (currently_changing_gravity)
            {
                EventBus.Publish<GravityChangingEvent>(new GravityChangingEvent(true));
            }
            currently_changing_gravity = false;
        }
    }
}

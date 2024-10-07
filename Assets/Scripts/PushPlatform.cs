using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//https://stackoverflow.com/questions/24493395/move-a-game-object-between-two-positions-in-a-sin-wave thank you to this guy

public class PushPlatform : MonoBehaviour
{
    Rigidbody rb;
    float elapsedTime;
    Vector3 basePosition;
    bool playerTouched;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        elapsedTime = 0f;
        basePosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerTouched)
        {
            elapsedTime += Time.deltaTime;
            float sineValue = Mathf.Sin(2.0f * Mathf.PI * 1.0f * elapsedTime);
            transform.position = basePosition + (basePosition + new Vector3(0, 0.3f, 0) - basePosition) * 0.5f * sineValue;
        }
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector2.down, out hit, 0.2f))
        {
            if (hit.collider.CompareTag("Enemy"))
            {
                Halt();
            }
        }
    }

    void Halt()
    {
        rb.useGravity = false;
        //rb.velocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        rb.isKinematic = true;
        basePosition = transform.position;

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            playerTouched = true;
            rb.useGravity = true;
        } else if (collision.transform.CompareTag("Enemy"))
        {
            Halt();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Enemy"))
        {
            Halt();
        }
    }
}

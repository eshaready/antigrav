using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushPlatform : MonoBehaviour
{
    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Float());
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Float()
    {
        float t = 0f;
        int dir = 1;
        while(true)
        {
            t += Time.deltaTime;
            Vector3 new_pos = transform.position + new Vector3(0, -0.3f * dir, 0);
            transform.position = Vector3.Lerp(transform.position,new_pos, t/0.3f);
            dir = -dir;
            //yield return new WaitForSeconds(0.3f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
           rb.useGravity = true;
        } else
        {
            rb.useGravity = false;
            rb.velocity = Vector3.zero;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        rb.useGravity = false;
        rb.velocity = Vector3.zero;
    }
}

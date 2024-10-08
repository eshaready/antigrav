using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextTrigger : MonoBehaviour
{
    bool triggered;
    public bool shift;
    public bool wasd;
    bool completed;
    // Start is called before the first frame update
    void Start()
    {
        triggered = false;
        completed = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (triggered && !completed)
        {
            //Debug.Log("Trigger completed " + triggered + " " + completed);
            if (shift)
            {
                if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
                {
                    transform.GetChild(0).gameObject.SetActive(false);
                    completed = true;
                }
            } else if (wasd)
            {
                if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)
                    || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.Space))
                {
                    transform.GetChild(0).gameObject.SetActive(false);
                    completed = true;
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            if (!triggered && !completed)
            {
                triggered = true;
                transform.GetChild(0).gameObject.SetActive(true);
            }
        }
    }
}

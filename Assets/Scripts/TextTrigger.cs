using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextTrigger : MonoBehaviour
{
    bool text_already_triggered;
    // Start is called before the first frame update
    void Start()
    {
        text_already_triggered = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player") && !text_already_triggered)
        {
            text_already_triggered = true;
            StartCoroutine(TriggerText());
        }
    }

    IEnumerator TriggerText()
    {
        transform.GetChild(0).gameObject.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        transform.GetChild(0).gameObject.SetActive(false);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetCollected : MonoBehaviour
{
    bool collected;
    // Start is called before the first frame update
    void Start()
    {
        collected = false;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            collected = true;
            GameObject.FindWithTag("GameController").transform.GetComponent<Collector>().collectStar();
            gameObject.SetActive(false);
        }
    }
}

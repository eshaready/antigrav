using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserFlicker : MonoBehaviour
{
    SpriteRenderer sr;
    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(Animate());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Animate()
    {
        while (true)
        {
            sr.color = new Color(1, 0.33f, 0.33f);
            yield return new WaitForSeconds(0.2f);
            sr.color = Color.red;
            yield return new WaitForSeconds(1f);
        }
    }
}

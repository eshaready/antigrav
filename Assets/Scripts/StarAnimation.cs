using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarAnimation : MonoBehaviour
{
    public List<Sprite> sprites;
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
        while(true)
        {
            sr.sprite = sprites[0];
            sr.color = new Color(1, 0.75f, 0.65f);
            yield return new WaitForSeconds(0.2f);
            sr.sprite = sprites[1];
            sr.color = Color.white;
            yield return new WaitForSeconds(0.2f);
        }
    }
}

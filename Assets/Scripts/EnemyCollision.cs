using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCollision : MonoBehaviour
{
    public List<Sprite> deathSprites;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Enemy"))
        {
            EventBus.Publish<DiedEvent>(new DiedEvent());
            StartCoroutine(GetHitAnimation());
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Enemy"))
        {
            EventBus.Publish<DiedEvent>(new DiedEvent());
            StartCoroutine(GetHitAnimation());
        }
    }

    IEnumerator GetHitAnimation()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;

        for (int i = 0; i < deathSprites.Count; i++)
        {
            yield return new WaitForSeconds(0.05f);
            sr.sprite = deathSprites[i];
        }

        GetComponent<ArrowKeyMovement>().on_ground = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

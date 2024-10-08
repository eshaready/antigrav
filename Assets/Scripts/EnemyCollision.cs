using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCollision : MonoBehaviour
{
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
            StartCoroutine(GetHitAnimation());
            GetComponent<ArrowKeyMovement>().on_ground = false;
            EventBus.Publish<DiedEvent>(new DiedEvent());
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Enemy"))
        {
            StartCoroutine(GetHitAnimation());
            GetComponent<ArrowKeyMovement>().on_ground = false;
            EventBus.Publish<DiedEvent>(new DiedEvent());
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    IEnumerator GetHitAnimation()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }
}

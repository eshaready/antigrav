using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    int numStars;
    Vector2[] dirs = { Vector2.up, (Vector2.up + Vector2.right).normalized, Vector2.right,
                        (Vector2.right + Vector2.down).normalized, Vector2.down,
                        (Vector2.down + Vector2.left).normalized, Vector2.left,
                        (Vector2.left + Vector2.up).normalized};
    public GameObject visualStarPrefab;

    // Start is called before the first frame update
    void Start()
    {
        numStars = GameObject.FindWithTag("GameController").GetComponent<Collector>().getStarNum();
    }

    // Update is called once per frame
    void Update()
    {
        numStars = GameObject.FindWithTag("GameController").GetComponent<Collector>().getStarNum();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            Debug.Log("Player hit star trigger!");
            Debug.Log("Number of stars to spawn: " + numStars);
            StartCoroutine(SpawnStars());
        }
    }

    IEnumerator SpawnStars()
    {
        int totalStars = numStars;
        for (int i = 0; i < totalStars; i++)
        {
            Debug.Log("Spawning a star...");
            GameObject star = Instantiate(visualStarPrefab, transform.position, Quaternion.identity);
            EventBus.Publish<StarSpawnEvent>(new StarSpawnEvent());
            star.GetComponent<Rigidbody>().velocity = dirs[i % 8];
            GameObject.FindWithTag("GameController").GetComponent<Collector>().minusStar();
            yield return new WaitForSeconds(0.2f);
        }
    }
}

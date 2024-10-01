using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal_pos = player.transform.position.x;
        float vertical_pos = player.transform.position.y;
        if (System.Math.Abs(player.transform.position.y - transform.position.y) < 5f)
        {
            vertical_pos = transform.position.y;
        }
        transform.position = new Vector3(horizontal_pos, vertical_pos, -10);
    }
}

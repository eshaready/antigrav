using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SineWaveMovement : MonoBehaviour
{
    public float swaySpeed = 1f;
    public float swayDistance = 5f;
    Vector3 basePosition;
    // Start is called before the first frame update
    void Start()
    {
        basePosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //https://medium.com/@wesley.n.campbell/using-sine-waves-to-move-objects-in-unity-48637cd8156a
        transform.position = new Vector3(Mathf.Sin(Time.time * swaySpeed) * swayDistance + basePosition.x, basePosition.y, basePosition.z);
    }
}

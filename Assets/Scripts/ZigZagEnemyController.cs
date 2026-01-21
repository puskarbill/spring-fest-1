using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZigZagEnemyController : MonoBehaviour
{
    public float speed = 4f;
    public float zigzagAmount = 3f;
    public float zigzagSpeed = 2f;

    private float startX;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        // Zigzag movement
        float newX = startX + Mathf.Sin(Time.time * zigzagSpeed) * zigzagAmount;
        transform.position = new Vector3(newX, transform.position.y, 0);

        // Move down
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
    }
}

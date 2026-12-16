using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemic : MonoBehaviour
{
    public float speed = 2f;
    private float patrolDistance = 1.5f;

    private Rigidbody2D rb;
    private SpriteRenderer sp;
    private float startX;
    private float direction = -1f; // 1 = dreta, -1 = esquerra

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sp = GetComponent<SpriteRenderer>();
        startX = transform.position.x;
    }

    void Update()
    {
        float distanceFromStart = transform.position.x - startX;

        if (distanceFromStart >= patrolDistance)
        {
            direction = -1f;
            sp.flipX = false;
        }
        else if (distanceFromStart <= -patrolDistance)
        {
            direction = 1f;
            sp.flipX = true;
        }

        rb.velocity = new Vector2(speed * direction, rb.velocity.y);
    }
}


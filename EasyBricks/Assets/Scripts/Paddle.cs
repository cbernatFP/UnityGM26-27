using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paddle : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 input;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Llegim les tecles cada frame
        input.x = Input.GetAxisRaw("Horizontal"); // Esquerra/Dreta
        input.y = Input.GetAxisRaw("Vertical"); // Up/Down
    }

    void FixedUpdate()
    {
        // Movem el Rigidbody (física estable)
        rb.velocity = new Vector2(input.x * speed, rb.velocity.y);
    }

}

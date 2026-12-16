using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class BallBehaviour : MonoBehaviour
{
    public int hits = 0;
    private SpriteRenderer dibuixBola;

    void Start()
    {
        dibuixBola = GetComponent<SpriteRenderer>();
        dibuixBola.color = Color.green;
    }

    void Update()
    {

    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Brick") {
            hits++;
            //Destroy(collision.gameObject);
        }
        Debug.Log("Maons trencats: " + hits);
        if (hits == 2) dibuixBola.color = Color.cyan;
        if (hits == 4) dibuixBola.color = Color.red;
        dibuixBola.color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);


    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    int contBalls = 0;
    int contPunts = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Agafem l'objecte amb el que hem col.lisionat
        GameObject objecte2 = collision.gameObject;

        if (objecte2.tag != "Wall") 
        {
            if (objecte2.tag == "Bola1")
            {
                contPunts++;

            }
            if (objecte2.tag == "Bola5")
            {
                contPunts = contPunts + 5;

            }
            Destroy(objecte2);
            Debug.Log("Punts " + contPunts);
        }
    }
}

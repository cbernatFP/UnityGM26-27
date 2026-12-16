using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class prota : MonoBehaviour
{
    public float speed = 5f;
    public float jumpSpeed = 10f;

    private Rigidbody2D rb;
    private SpriteRenderer sp;
    private CapsuleCollider2D cc;

    private Vector2 input;
    private int punts = 0;
    private int vides = 3;

    public TextMeshProUGUI txtPunts;
    public TextMeshProUGUI txtVides;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sp = GetComponent<SpriteRenderer>();
        cc = GetComponent<CapsuleCollider2D>();
        vides = 3;

    }

    void Update()
    {
        // Llegim les tecles cada frame
        input.x = Input.GetAxisRaw("Horizontal"); // Esquerra/Dreta
        input.y = Input.GetAxisRaw("Vertical"); // Up/Down


        if (input.x == -1)   //si va cap a l'esquerra
        {
            sp.flipX = true;
        }
        else if (input.x == 1)   //si va cap a la dreta
        {
            sp.flipX = false;
        }

        // Si premem "Space" i està tocant el Tilemap (que té Layer "Ground")
        if (Input.GetKeyDown(KeyCode.Space) && cc.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            rb.velocity += new Vector2(0f, jumpSpeed);
        }

        rb.velocity = new Vector2(input.x * speed, rb.velocity.y);
    }

    void FixedUpdate()
    {
        // Movem el Rigidbody (física estable)
        rb.velocity = new Vector2(input.x * speed, rb.velocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject objecteCollisionat = collision.gameObject;

        if (objecteCollisionat.tag == "Bronze") {
            Destroy(objecteCollisionat);
            punts++;
        }

        if (objecteCollisionat.tag == "Silver") {
            Destroy(objecteCollisionat);
            punts = punts + 2;
        }

        if (objecteCollisionat.tag == "Gold"){
            Destroy(objecteCollisionat);
            punts = punts + 3;
        } 
        Debug.Log("Punts: " + punts);
        txtPunts.text = "Punts: " + punts;

        // Si xoquem amb un enemic el matem, però perdem una vida.
        // Si no ens quedem vides morim
        if (objecteCollisionat.tag == "Enemy") {
            vides--;
            if (vides == 0) {
                txtVides.text = "Has perdut";  //Ojo....
                Destroy(gameObject); //Destroy del prota
            }
            else
            {
                Destroy(objecteCollisionat);  //DEstroy de l'enemic
            }
        }

        //Spike mata a la primera
        if (objecteCollisionat.tag == "Spike") {
            txtVides.text = "Has perdut";
            Destroy(gameObject); //Destroy del prota
        }

        Debug.Log("Vides: " + vides);
        txtVides.text = "Punts: " + vides;
    }
}

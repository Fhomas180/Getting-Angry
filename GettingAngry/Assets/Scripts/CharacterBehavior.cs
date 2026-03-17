using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//https://youtu.be/9HAZQROH2gM - Using this video to help with making a 2D Side Scoller 
public class CharacterBehavior : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float MovementSpeed;
    [SerializeField] private bool facingRight = true;
    [SerializeField] private float moveDirection;

    [Header("Player Data")]
    [SerializeField] private float angerLimit = 10f;

    private Rigidbody2D rb;
    
    //This Awake is called after all objects are intialized. Called in a random order
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();// Will look for a component on this Game object of
        
    }


    // Update is called once per frame
    void Update()
    {
        //Getting Inputs
        moveDirection = Input.GetAxis("Horizontal");

        //Move
        rb.velocity = new Vector2(moveDirection * MovementSpeed, rb.velocity.y);
        
    }
}

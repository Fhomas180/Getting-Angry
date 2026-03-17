using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/* Objective For Flower Pot 
 * When the flower pot is clicked it should drop on the test characters head to "damage him"
 * After flower pot breaks it gets deleted and reused again. 
 * 
 * 
 */
public class FlowerPotLogic : MonoBehaviour
{
    [Header("Pot Movement")]
    [SerializeField] private float FallingSpeed = 2f;

    [Header("Pot Data")]
    [SerializeField] private float Potdamage = 1f;

    public MouseInputs mouse; 
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        
    }
    public void StartFalling()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        Debug.Log("Flower Pot Is Falling");

    }


    // Update is called once per frame
    void Update()
    {
        
    }
}

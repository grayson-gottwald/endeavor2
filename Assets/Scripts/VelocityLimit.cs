using System.Collections;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;

public class VelocityLimit : MonoBehaviour
{
    float slowAmount;
    private Attractable attractable;
    private Rigidbody2D rb;
    public float maxSpeed=10;
    // Start is called before the first frame update
    void Start()
    {
        attractable= GetComponent<Attractable>();
        
        rb= GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        slowAmount=attractable.slowAmount;
        if (rb.linearVelocity.magnitude>maxSpeed*slowAmount){
           rb.linearVelocity= rb.linearVelocity.normalized*maxSpeed*slowAmount;
        }
    }
}

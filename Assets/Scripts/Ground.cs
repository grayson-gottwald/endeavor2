using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class Ground : MonoBehaviour
{
    public Rigidbody2D playerRb;
    public Transform spot;
    // Start is called before the first frame update
    void Start()
    {
        spot= GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collided) {
            if (collided.gameObject.CompareTag("Player")){
                playerRb=collided.gameObject.GetComponent<Rigidbody2D>();
                //playerRb.GetComponent<Attractable>().Attract(this);
                
            }
        }
}

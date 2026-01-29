using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class screenwrap : MonoBehaviour
{
    public Rigidbody2D rb;
    
    // Start is called before the first frame update
    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        float r= Camera.main.ScreenToWorldPoint(new Vector2(Screen.width,Screen.height)).x;
        float l= Camera.main.ScreenToWorldPoint(new Vector2(0,0)).x;
        float b=Camera.main.ScreenToWorldPoint(new Vector2(0,0)).y;
        float t= Camera.main.ScreenToWorldPoint(new Vector2(Screen.width,Screen.height)).y;
        //Debug.Log(rb.velocity);
        if(screenPos.x<=0&& rb.linearVelocity.x<0){
            transform.position=new Vector2(r,transform.position.y);
        }else if(screenPos.x>=Screen.width&& rb.linearVelocity.x>0){
            transform.position=new Vector2(l,transform.position.y);
        }else if(screenPos.y>=Screen.height&& rb.linearVelocity.y>0){
            transform.position=new Vector2(transform.position.x,b);
        }else if(screenPos.y<=0&& rb.linearVelocity.y<0){
            transform.position=new Vector2(transform.position.x,t);
        }
    }
}

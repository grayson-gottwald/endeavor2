using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using System;
using UnityEngine.Events;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Users;
using UnityEngine.InputSystem.Utilities;
#if UNITY_EDITOR
using UnityEditor;
#endif


public class PlayerController : MonoBehaviour
{
    float slowAmount;
        public SurfaceEffector2D effect;
    private Attractable grounded;
    private PlayerControls input;
    private Vector2 move;
    private Vector2 airmove;
    public Rigidbody2D rb;
    InputAction Jump;
    public bool doub;
    public Vector2 moveDirection;
    
    


    // Start is called before the first frame update
    private void OnEnable() {
        
    }
    private void OnDisable() {
        
    }
    void Start()
    {

       input=new PlayerControls();
       grounded =GetComponent<Attractable>();
       rb = GetComponent<Rigidbody2D>();
       
    }

    // Update is called once per frame
    void Update()
    {
      slowAmount=grounded.slowAmount;  
    }
    private void OnJump(){
        //Debug.Log("jump");
        if( grounded.grounded==true){
            rb.AddForce(transform.up*8*slowAmount, ForceMode2D.Impulse);
            //Debug.Log("jump");
        }else if(doub==true){
            rb.freezeRotation=false;
            //moveDirection = input.basic.move.ReadValue<Vector2>();
            //Debug.Log(moveDirection);
            float targetAngle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, targetAngle+90);
            rb.freezeRotation=true;
            doub=false;
        }
        
    }
    private void OnMove(InputValue inputValue){
        float di = inputValue.Get<Vector2>().x;
        moveDirection=inputValue.Get<Vector2>();
        if (grounded.grounded==true){
            airmove=new Vector2(0,0);
            effect= grounded.currentAttractor.GetComponent<SurfaceEffector2D>();
            effect.speed=di*1.5f*slowAmount;
        }else{
            //rb.velocity+=(RotateVector2(inputValue.Get<Vector2>())*200,ForceMode2D.Force);
            //RotateVector2(airmove);
            if (inputValue.Get<Vector2>()==new Vector2(0,0)){

            }else{
                rb.linearVelocity-=airmove;
            }
            
            airmove = inputValue.Get<Vector2>()*10*slowAmount;
            RotateVector2(airmove);
            airmove.y=airmove.y/2;
            airmove.x=airmove.x/2;
            UndoRotateVector2(airmove);
            //airmove.y=0;
            rb.linearVelocity+=airmove;
        }
            
    } 
    private void OnPowerUp(){
            grounded.UsePowerup();
    }
    public Vector2 RotateVector2(Vector2 vectorToRotate)
    {
        // Get the current rotation of the Rigidbody
        float currentRotation = rb.rotation;

        // Convert the rotation to radians
        float radians = currentRotation * Mathf.Deg2Rad;

        // Calculate the sine and cosine of the rotation angle
        float cosTheta = Mathf.Cos(radians);
        float sinTheta = Mathf.Sin(radians);

        // Apply rotation to the vector using 2D rotation matrix
        float x = vectorToRotate.x * cosTheta - vectorToRotate.y * sinTheta;
        float y = vectorToRotate.x * sinTheta + vectorToRotate.y * cosTheta;

        // Return the rotated vector
        return new Vector2(x, y);
    }
    
    public Vector2 UndoRotateVector2(Vector2 rotatedVector)
    {
        float currentRotation = rb.rotation;
        float radians = currentRotation * Mathf.Deg2Rad;
        float cosTheta = Mathf.Cos(radians);
        float sinTheta = Mathf.Sin(radians);

        float x = rotatedVector.x * cosTheta + rotatedVector.y * sinTheta;
        float y = -rotatedVector.x * sinTheta + rotatedVector.y * cosTheta;

        return new Vector2(x, y);
    }

}
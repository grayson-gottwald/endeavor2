using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Attractable : MonoBehaviour
{
    private Vector2 surfaceNormal;
    public Vector2 gravity;
    public bool hasRotated=false;
    private bool rotateToCenter=true;
    public Vector2 gravityDirection;
    public Vector2 rotatePoint;
    public GameObject currentAttractor;
    public float gravityStrength= 100;
    Transform mtransform;
    Collider2D mcollider;
    Rigidbody2D mrigidbody;
    public bool grounded;
    public Vector2 targetPoint = new Vector2(0,0);
    // Start is called before the first frame update
    void Start()
    {
        mtransform = GetComponent<Transform>();
        mcollider=GetComponent<Collider2D>();
        mrigidbody=GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
       changeGravity();
    }
    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.layer==3){
            currentAttractor=other.gameObject;
            ContactPoint2D contact= other.GetContact(0);
            rotatePoint=contact.point;
            grounded=true;
            
        }
    }
    private void OnCollisionExit2D(Collision2D other) {
        grounded=false;
    }
    void changeGravity(){
        if (grounded==true){
            mrigidbody.freezeRotation=false;
            RotateToCenter();
            RaycastHit2D hit2D;
            hit2D =Physics2D.Raycast(currentAttractor.transform.position, gravityDirection, 0,5);
            surfaceNormal=hit2D.normal;
            Quaternion rotationQuaternion = Quaternion.FromToRotation(Vector2.up, surfaceNormal);

            //mrigidbody.velocity = Vector2.zero;
            mrigidbody.gravityScale=0;
            gravityDirection = -transform.up;
            //Debug.Log(gravityDirection);
            gravity = gravityDirection * gravityStrength;
            //mrigidbody.velocity=Vector2.zero;
            mrigidbody.AddForce(gravity, ForceMode2D.Force);
            
        }else if(grounded==false){
            mrigidbody.freezeRotation=true;
            mrigidbody.AddForce(gravity, ForceMode2D.Force);
        }
    }
    void RotateToCenter(){
            if (currentAttractor != null && !hasRotated) // Check if rotation is allowed
            {
        // Perform a raycast to get the surface normal
                RaycastHit2D hit2D = Physics2D.Raycast(currentAttractor.transform.position, gravityDirection, 0, 5);
                surfaceNormal = hit2D.normal;

                // Calculate surface rotation based on surface normal
                Quaternion surfaceRotation = Quaternion.FromToRotation(transform.up, surfaceNormal) * transform.rotation;

                // Apply the calculated surface rotation to the object
                transform.rotation = surfaceRotation;

                // Set the flag to indicate rotation has been performed
                hasRotated = true;
            }
    }
    private void LateUpdate()
    {
    // Reset the rotation flag at the end of each frame
        hasRotated = false;
    }

}
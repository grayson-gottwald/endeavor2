using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using UnityEditor.SearchService;

public class Attractable : MonoBehaviour
{
    private Vector2 surfaceNormal;
    public Vector2 gravity;
    //private bool rotateToCenter=true;
    public Vector2 gravityDirection;
    public Vector2 rotatePoint;
    public GameObject currentAttractor;
    public float gravityStrength= 100;
    private bool negative;
    Transform mtransform;
    Collider2D mcollider;
    private bool sameDirection;
    Rigidbody2D mrigidbody;
    public bool grounded;
    private float count;
    public Vector2 targetPoint = new Vector2(0,0);
    public PlayerController play;
    public PlayerInput playerInput;
    keep Keep;
    // Start is called before the first frame update
    void Start()
    {
        Keep= GetComponentInChildren<keep>();
        Keep.PlayerPrefab=gameObject;
        mtransform = GetComponent<Transform>();
        mcollider=GetComponent<Collider2D>();
        mrigidbody=GetComponent<Rigidbody2D>();
        play= GetComponent<PlayerController>();
        playerInput= GetComponent<PlayerInput>();
        //DontDestroyOnLoad(gameObject);
        

    }

    // Update is called once per frame
    void Update()
    {
        if(SceneManager.GetActiveScene()!=SceneManager.GetSceneByName("start")){
                playerInput.SwitchCurrentActionMap("basic");
        }
       changeGravity();
    }
    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.layer==3){
            currentAttractor=other.gameObject;
            ContactPoint2D contact= other.GetContact(0);
            mrigidbody.velocity=Vector2.zero;
            rotatePoint=contact.point;
            grounded=true;
            play.doub=true;
        }
    }
    private void OnCollisionExit2D(Collision2D other) {
        grounded=false;
    }
    void changeGravity(){
        if (grounded==true){
            mrigidbody.freezeRotation=false;
            mrigidbody.gravityScale=0;
            /*RaycastHit2D hit2D;
            Vector2 gravityDirection = -transform.up;
            hit2D =Physics2D.Raycast(currentAttractor.transform.position, gravityDirection, 0,5);
            Vector2 surfaceNormal = hit2D.normal;*/
            gravityDirection = currentAttractor.transform.position - transform.position;
            gravityDirection.Normalize();
            mrigidbody.AddForce(gravityDirection * 0.5f, ForceMode2D.Force);
            RotateToCenter();
        }else if(grounded==false){
            mrigidbody.gravityScale=0;
            mrigidbody.freezeRotation=true;
            mrigidbody.AddForce(-transform.up, ForceMode2D.Force);
        }
    }
    void RotateToCenter(){
            if (currentAttractor!=null){
                //transform.rotation=Quaternion.identity;
                Vector2 directionToAttractor = currentAttractor.transform.position - transform.position;
                float angle = Mathf.Atan2(directionToAttractor.y, directionToAttractor.x) * Mathf.Rad2Deg;
                Quaternion targetRotation = Quaternion.AngleAxis(angle+90, Vector3.forward);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1);
                /*
                RaycastHit2D hit2D;
                hit2D =Physics2D.Raycast(transform.position, currentAttractor.transform.position, 0,5);
                Vector2 surfaceNormal = hit2D.normal;
                Quaternion surfaceRotation = Quaternion.FromToRotation(transform.up, surfaceNormal) * transform.rotation;
                transform.rotation = surfaceRotation;*/
                //Debug.Log(surfaceRotation);
                /*float sinAngle = Mathf.Sin(surfaceRotation.eulerAngles.z * Mathf.Deg2Rad);
                float angularVelocitySign = Mathf.Sign(mrigidbody.angularVelocity);
                if (sinAngle > Mathf.PI)
                {
                    negative=true;
                    surfaceRotation = Quaternion.Euler(0, 0, surfaceRotation.eulerAngles.z - 360f);
                }
                if (negative){
                    sameDirection = Mathf.Sign(mrigidbody.angularVelocity) == Mathf.Sign(surfaceRotation.eulerAngles.z-360f);
                }else{
                    sameDirection = Mathf.Sign(mrigidbody.angularVelocity) == Mathf.Sign(surfaceRotation.eulerAngles.z);
                }
                
                Debug.Log(sameDirection);
                Debug.Log(Mathf.Sign(mrigidbody.angularVelocity));
                Debug.Log(Mathf.Sign(surfaceRotation.eulerAngles.z));
                if (!sameDirection)
                {
                    //transform.rotation = surfaceRotation;
                    Debug.Log("rotated");
                }*/
            }
        }
        /*private void FixedUpdate() {
            if (currentAttractor!=null){
                transform.rotation=Quaternion.identity;
            }
        }*/
}
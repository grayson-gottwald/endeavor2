using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using UnityEditor.SearchService;
using UnityEngine.TextCore.Text;
using JetBrains.Annotations;

public class Attractable : MonoBehaviour
{
    public float slowAmount=1;
    public bool hasPowerup=false;
    public SpriteRenderer spriteRender;
    public float Opacity=0.5f;
    public string powType="none";
    public float raycastDistance = 0.5f; // Maximum distance of the raycast
    public int numRaycasts = 100; // Number of raycasts to perform
    public LayerMask layerMask; // Layer mask to filter which colliders are considered
    public string boolTag = "Player"; // Tag to check for the boolean value
    public Attractable taggingScript; // Reference to the TaggingScript component
    public bool tagged=false;
    public GameObject powerupGameObject;
    private Vector2 surfaceNormal;
    public Vector2 gravity;
    //private bool rotateToCenter=true;
    public Vector2 gravityDirection;
    public float boostAmount=2;
    public Vector2 rotatePoint;
    public GameObject currentAttractor;
    public GameObject currentPowup;
    public float gravityStrength= 100;
    private bool negative;
    public bool Ported;
    Transform mtransform;
    public bool i;
    public bool powUsed=false;
    public float sloww=0.5f;
    Collider2D mcollider;
    private bool sameDirection;
    public GameObject Tracker;

    Rigidbody2D mrigidbody;
    //Color trackerCol=Tracker.GetComponent<SpriteRenderer>().color;
    Color spriteColor;
    public bool grounded;
    public List<GameObject> allPlayers=new List<GameObject>();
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
        spriteRender=GetComponent<SpriteRenderer>();

        //DontDestroyOnLoad(gameObject);
        

    }

    // Update is called once per frame
    void Update()
    {
        Tracker=GameObject.FindGameObjectWithTag("character");
        //give();
        if (hasPowerup){
            gameObject.layer=7;
        }else if(hasPowerup==false&&powUsed==false){
            gameObject.layer=6;
        }
        if (i&&tagged==false){
            Color trackerCol=Tracker.GetComponent<SpriteRenderer>().color;
            trackerCol.a=1f;
            Tracker.GetComponent<SpriteRenderer>().color=trackerCol;
        }
        if(SceneManager.GetActiveScene()!=SceneManager.GetSceneByName("start")){
                playerInput.SwitchCurrentActionMap("basic");
        }
       changeGravity();
    }
    private void OnCollisionEnter2D(Collision2D other) {
        GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in playerObjects)
        {
            allPlayers.Add(player);
        }
        if (other.gameObject.layer==3){
            currentAttractor=other.gameObject;
            ContactPoint2D contact= other.GetContact(0);
            mrigidbody.linearVelocity=Vector2.zero;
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
            mrigidbody.AddForce(gravityDirection * 0.5f*slowAmount, ForceMode2D.Force);
            RotateToCenter();
        }else if(grounded==false){
            mrigidbody.gravityScale=0;
            mrigidbody.freezeRotation=true;
            mrigidbody.linearVelocity+=new Vector2(-transform.up.x,-transform.up.y)/40*slowAmount;
            //mrigidbody.AddForce(-transform.up*2, ForceMode2D.Force);
        }
    }
    void RotateToCenter(){
            if (currentAttractor!=null){
                //transform.rotation=Quaternion.identity;
                Vector2 directionToAttractor = currentAttractor.transform.position - transform.position;
                float angle = Mathf.Atan2(directionToAttractor.y, directionToAttractor.x) * Mathf.Rad2Deg;
                Quaternion targetRotation = Quaternion.AngleAxis(angle+90, Vector3.forward);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1);
                
            }
        }
    public void UsePowerup(){
        if(hasPowerup){
            if (powType=="Invis"){
                if (tagged){
                    foreach (var player in allPlayers)
                    {
                        if (player==gameObject){

                        }else if(player!=gameObject){
                            player.GetComponent<Attractable>().Invisible();
                        }
                    }
                }
                Invisible();
                powUsed=true;
                hasPowerup=false;
            }else if(powType=="Slow"){
                foreach (var player in allPlayers)
                {
                    if (player!=gameObject){
                        player.GetComponent<Attractable>().slowMe();
                    }
                    
                }
                StartCoroutine(fakeSlow());
                powUsed=true;
                hasPowerup=false;
            }else if(powType=="Boost"){
                boost();
                powUsed=true;
                hasPowerup=false;
            }else if(powType=="Time"){
                time();
                powUsed=true;
                hasPowerup=false;
            }else if(powType=="Tele"){
                place();
            }
        }
    }
    public void place(){
        if (Ported){
            gameObject.transform.position=powerupGameObject.transform.position;
            hasPowerup=false;
            StartCoroutine(tim());
            powUsed=true;
            Ported=false;
        }else{
            powerupGameObject.GetComponent<PoweUp>().Ported=true;
            powerupGameObject.transform.position=gameObject.transform.position;
            Ported=true;
        }
    }
    public void time(){
        timer timerComponent = GameObject.FindGameObjectWithTag("timer").GetComponent<timer>();
        if (timerComponent != null)
        {
            if (tagged)
            {
                timerComponent.timeLeft += 30f;
            }else{
                timerComponent.timeLeft-=10;
            }
            StartCoroutine(tim());
            powUsed=false;
        }
    }
    public void slowMe(){
        slowAmount=sloww;
        Debug.Log("slow");
        StartCoroutine(slow());
        
    }
    public void boost(){
        slowAmount=boostAmount;
        Debug.Log("boost");
        StartCoroutine(boosted());
    }
    public void Invisible(){
        Debug.Log("invis");
        spriteColor= spriteRender.color;
        StartCoroutine(ShowAfterDelay());
        if (tagged==false){
            spriteColor.a=Opacity;
            spriteRender.color=spriteColor;
        }else if (tagged==true){
            if (Tracker==null){
                Debug.Log("no track");
            }else{
                i=true;
                Color trackerCol=Tracker.GetComponent<SpriteRenderer>().color;
                trackerCol.a=0f;
                Tracker.GetComponent<SpriteRenderer>().color=trackerCol;
                spriteColor.a=Opacity;
                spriteRender.color=spriteColor;
            }
        }
        
    }
    IEnumerator ShowAfterDelay()
    {
    // Wait for 10 seconds
        yield return new WaitForSeconds(10f);
    
    // Call the Visible function after the delay
        powUsed=false;
        
        Visible();
    }
    IEnumerator fakeSlow()
    {
    // Wait for 10 seconds
        yield return new WaitForSeconds(10f);
    
    // Call the Visible function after the delay
        powUsed=false;
    }
    IEnumerator tim()
    {
    // Wait for 10 seconds
        yield return new WaitForSeconds(0.5f);
    
    // Call the Visible function after the delay
        powUsed=false;
        
    }
    void Visible(){
        if (tagged==false){
            spriteColor.a=1;
            spriteRender.color=spriteColor;
        }else if (tagged==true){
            
            if (Tracker==null){
                Debug.Log("no track");
            }else{
                i=false;
                Color trackerCol=Tracker.GetComponent<SpriteRenderer>().color;
                trackerCol.a=1f;
                Tracker.GetComponent<SpriteRenderer>().color=trackerCol;
                spriteColor.a=1;
                spriteRender.color=spriteColor;
            }
        }
    }
    IEnumerator slow()
    {
    // Wait for 10 seconds
        yield return new WaitForSeconds(10f);
    
    // Call the Visible function after the delay
        powUsed=false;
        
        UnSlow();
    }
    void UnSlow(){
        slowAmount=1f;
    }
    IEnumerator boosted()
    {
    // Wait for 10 seconds
        yield return new WaitForSeconds(10f);
    
    // Call the Visible function after the delay
        powUsed=false;
        
        UnBoost();
    }
    void UnBoost(){
        slowAmount=1f;
    }


    void give(){
        // Calculate the angle between each raycast
        float angleStep = 360f / numRaycasts;

        // Perform raycasts in a circular pattern around the GameObject
        for (int i = 0; i < numRaycasts; i++)
        {
            // Calculate the angle for this raycast
            float angle = i * angleStep;

            // Calculate the direction of the raycast based on the angle
            Vector2 direction = Quaternion.Euler(0, 0, angle) * Vector2.right;

            // Perform the raycast
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, raycastDistance, layerMask);
            if (hit.collider != null)
            {
                
                //Debug.Log("first hit");
                // Check if the hit object has the desired tag
                if (hit.collider.CompareTag("Player"))
                {
                    if (hit.collider != GetComponent<Collider2D>())
                    {
                        Debug.Log("player hit");
                        Debug.Log(hit.collider.CompareTag("Player"));
                        // Access the script inside the hit object
                        Attractable script = hit.collider.GetComponent<Attractable>();

                        // Check if the script is found and its own bool is true
                        Attractable ownScript = GetComponent<Attractable>();
                        if (script != null && ownScript != null && ownScript.tagged)
                        {
                            Debug.Log("tagged");
                            script.tagged = true;
                            ownScript.tagged = false;
                        }
                    }
                }
            }
        }

    }
        /*private void FixedUpdate() {
            if (currentAttractor!=null){
                transform.rotation=Quaternion.identity;
            }
        }*/
}
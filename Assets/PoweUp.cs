using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoweUp : MonoBehaviour
{
    private SpriteRenderer sp;
    public powerupSpawner powerupSpawner;
    private GameObject play;
    public Sprite Slow;
    public float shrinkScale=0.3f;
    private Collider2D CC;
    public Sprite Invis;
    public Attractable attractable;
    public float height=0.5f;
    public float width=0.5f;
    
    public bool taken;
    public string po;
    public Dictionary<string, Sprite> spriteDictionary = new Dictionary<string, Sprite>();
    // Start is called before the first frame update
    public void Start()
    {
        //Physics2D.IgnoreCollision(CC,otherLayer);
        powerupSpawner=GameObject.Find("PowerupSpawner").GetComponent<powerupSpawner>();
        sp=gameObject.GetComponent<SpriteRenderer>();
        
        
        CC=gameObject.GetComponent<CircleCollider2D>();
    }
    private void OnDisable() {
        gameObject.transform.localScale=new Vector3(1,1,1);
        CC.enabled=true;
        taken=false;
    }
    private void OnEnable() {
        sp=gameObject.GetComponent<SpriteRenderer>();
        CC=gameObject.GetComponent<CircleCollider2D>();
        AddSprite("Slow",Slow);
        AddSprite("Invis",Invis);
        SetRandomSprite(sp);
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (taken==true){
                gameObject.transform.localScale=new Vector3(shrinkScale,shrinkScale,shrinkScale);
                CC.enabled=false;
                transform.position = new Vector3(play.transform.position.x+width, play.transform.position.y + height, play.transform.position.z);
                if (play.GetComponent<Attractable>().powUsed==true){
                    powerupSpawner.ReturnToPool(gameObject);
                    //gameObject.SetActive(false);
                }
        }
    }
    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.tag=="Player"){
            attractable=other.gameObject.GetComponent<Attractable>();
            if (attractable.hasPowerup==false){
                taken=true;
                play=other.gameObject;
                if (po=="Invis"){
                    attractable.hasPowerup=true;
                    attractable.powType="Invis";
                }else if(po=="Slow"){
                    attractable.hasPowerup=true;
                    attractable.powType="Slow";
                }
            }
            
        }
    }
    public void AddSprite(string key, Sprite sprite)
    {
        // Check if the key already exists in the dictionary
        if (spriteDictionary.ContainsKey(key))
        {
            Debug.LogWarning("Key " + key + " already exists in the dictionary.");
            return;
        }

        // Add the sprite to the dictionary
        spriteDictionary.Add(key, sprite);
    }

    // Method to randomly pick a string key from the dictionary and set the GameObject's SpriteRenderer
    public void SetRandomSprite(SpriteRenderer spriteRenderer)
    {
        // Check if the dictionary is empty
        if (spriteDictionary.Count == 0)
        {
            Debug.LogWarning("Sprite dictionary is empty.");
            return;
        }

        // Generate a random index
        int randomIndex = Random.Range(0, spriteDictionary.Count);
        
        // Get a random key by iterating through the dictionary
        int currentIndex = 0;
        foreach (var key in spriteDictionary.Keys)
        {
            if (currentIndex == randomIndex)
            {
                // Get the sprite corresponding to the random key
                Sprite randomSprite = spriteDictionary[key];
                
                // Set the SpriteRenderer's sprite to the random sprite
                po=key;
                spriteRenderer.sprite = randomSprite;
                break;
            }
            currentIndex++;
        }
    }
}

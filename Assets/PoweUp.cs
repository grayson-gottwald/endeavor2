using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoweUp : MonoBehaviour
{
    private SpriteRenderer sp;
    public powerupSpawner powerupSpawner;
    private GameObject play;
    public bool Ported;
    public Sprite Time;
    public Sprite Slow;
    public Sprite Boost;
    public Sprite Invis;
    public Sprite Tele;
    public float shrinkScale = 0.3f;
    private Collider2D CC;
    public Attractable attractable;
    public float height = 0.5f;
    public float width = 0.5f;

    public bool taken;
    public string po;
    public Dictionary<string, Sprite> spriteDictionary = new Dictionary<string, Sprite>();
    private string otherPowerUpType;

    public void Start()
    {
        powerupSpawner = GameObject.Find("PowerupSpawner").GetComponent<powerupSpawner>();
        sp = gameObject.GetComponent<SpriteRenderer>();
        CC = gameObject.GetComponent<CircleCollider2D>();
    }

    private void OnDisable()
    {
        Ported=false;
        gameObject.transform.localScale = new Vector3(1, 1, 1);
        CC.enabled = true;
        taken = false;
    }

    private void OnEnable()
    {
        sp = gameObject.GetComponent<SpriteRenderer>();
        CC = gameObject.GetComponent<CircleCollider2D>();
        AddSprite("Boost", Boost);
        AddSprite("Slow", Slow);
        AddSprite("Invis", Invis);
        AddSprite("Time", Time);
        AddSprite("Tele",Tele);
        SetRandomSprite(sp);
    }
    void FixedUpdate()
    {
        if (taken == true&&Ported==false)
        {
            gameObject.transform.localScale = new Vector3(shrinkScale, shrinkScale, shrinkScale);
            CC.enabled = false;
            transform.position = new Vector3(play.transform.position.x + width, play.transform.position.y + height, play.transform.position.z);
            if (play.GetComponent<Attractable>().powUsed == true)
            {
                powerupSpawner.ReturnToPool(gameObject);
            }
        }else if(taken&&Ported){
            gameObject.transform.localScale=new Vector3(0.5f,0.5f,0.5f);
            CC.enabled=false;
            if (play.GetComponent<Attractable>().powUsed == true)
            {
                powerupSpawner.ReturnToPool(gameObject);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            attractable = other.gameObject.GetComponent<Attractable>();
            if (attractable.hasPowerup == false)
            {
                taken = true;
                play = other.gameObject;
                attractable.hasPowerup = true;
                attractable.powType = po;
                attractable.powerupGameObject=gameObject;
            }
        }
    }

    public void AddSprite(string key, Sprite sprite)
    {
        if (spriteDictionary.ContainsKey(key))
        {
            Debug.LogWarning("Key " + key + " already exists in the dictionary.");
            return;
        }
        spriteDictionary.Add(key, sprite);
    }

    public void SetRandomSprite(SpriteRenderer spriteRenderer)
{
    if (spriteDictionary.Count == 0)
    {
        Debug.LogWarning("Sprite dictionary is empty.");
        return;
    }

    // Find all active power-ups in the scene
    GameObject[] activePowerUps = GameObject.FindGameObjectsWithTag("PowerUp");
    
    // Determine the other power-up types if they exist
    List<string> otherPowerUpTypes = new List<string>();
    foreach (GameObject powerUp in activePowerUps)
    {
        PoweUp powerUpScript = powerUp.GetComponent<PoweUp>();
        if (powerUpScript != null && powerUpScript != this && powerUpScript.taken==false)
        {
            Debug.Log("added");
            otherPowerUpTypes.Add(powerUpScript.po);
        }
    }

    // Remove the other power-up types from the available options
    List<string> availablePowerUps = new List<string>(spriteDictionary.Keys);
    foreach (string otherType in otherPowerUpTypes)
    {
        if (!string.IsNullOrEmpty(otherType) && availablePowerUps.Contains(otherType))
        {
            availablePowerUps.Remove(otherType);
        }
    }

    // Choose a random power-up from the remaining available types
    if (availablePowerUps.Count > 0)
    {
        int randomIndex = Random.Range(0, availablePowerUps.Count);
        po = availablePowerUps[randomIndex];

        // Get the sprite corresponding to the chosen power-up
        Sprite randomSprite = spriteDictionary[po];

        // Set the SpriteRenderer's sprite to the random sprite
        spriteRenderer.sprite = randomSprite;
    }
    else
    {
        Debug.LogWarning("No available power-up types.");
    }
}
}

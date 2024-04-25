using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class CharacterTracker : MonoBehaviour
{
    
    public float height=0.9f;
    public List<bool> tagger;
    public List<Transform> positions = new List<Transform>(); // List of positions to assign
    public List<GameObject> players = new List<GameObject>(); // List of game objects with a player tag

    void Start()
    {
        GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in playerObjects)
        {
            players.Add(player);
        }
        for (int i = 0; i < players.Count; i++)
        {
            tagger.Add(players[i].GetComponent<Attractable>().tagged);
            Debug.Log(tagger[i]);
        }
        
        
    }
    private void Update() {
        for (int i = 0; i < players.Count; i++)
        {
            tagger[i]=players[i].GetComponent<Attractable>().tagged;
            //Debug.Log(tagger[i]);
            if (tagger[i]==true){
                transform.position = new Vector3(players[i].transform.position.x, players[i].transform.position.y + height, players[i].transform.position.z);
            }
        }
    }
    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
         
        
    }
   
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class CharacterTracker : MonoBehaviour
{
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
        
        
    }
    private void Update() {
        for (int i = 0; i < players.Count; i++)
        {
            tagger.Add(players[i].GetComponent<Attractable>().tagged);
        }
    }
    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
         
        
    }
   
}

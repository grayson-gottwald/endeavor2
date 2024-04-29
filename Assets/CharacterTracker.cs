using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public class CharacterTracker : MonoBehaviour
{
    public float taggingDistance = 0.5f;
    
    public float height=0.9f;
    public List<bool> tagger;
    public List<Transform> positions = new List<Transform>(); // List of positions to assign
    public List<GameObject> players = new List<GameObject>(); // List of game objects with a player tag

    void Start()
    {
        
    }
    private void Update() {
        //Debug.Log("s");
        for (int i = 0; i < players.Count; i++)
        {
            
            tagger[i]=players[i].GetComponent<Attractable>().tagged;
            //Debug.Log(tagger[i]);
            if (tagger[i]==true){
                transform.position = new Vector3(players[i].transform.position.x, players[i].transform.position.y + height, players[i].transform.position.z);
            }
        }
        tagg();

        
    }
    public void does(){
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
    public void tagg(){
        foreach (GameObject player in players)
        {
            player.transform.position=new Vector3(player.transform.position.x,player.transform.position.y,0);
            // Check the distance between this player and all other players
            //lable first:{
                foreach (GameObject otherPlayer in players)
                {
                    if (player != otherPlayer) // Avoid checking distance with self
                    {
                        // Calculate the distance between this player and otherPlayer
                        float distance = Vector3.Distance(player.transform.position, otherPlayer.transform.position);

                        // If the distance is less than the tagging distance and one of them is tagged
                        if (distance < taggingDistance && player.GetComponent<Attractable>().tagged)
                        {
                            
                            otherPlayer.GetComponent<Attractable>().tagged=true;
                            player.GetComponent<Attractable>().tagged=false;
                            tagg();
                            //br();
                        }
                        
                    }
                    //break;
                    //Debug.Log("firstf");
                }
        }
            //}
    }
            
    
    /*public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
         
        
    }*/
   
}


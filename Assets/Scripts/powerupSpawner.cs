using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerupSpawner : MonoBehaviour
{
    public GameObject charactertrack;
    public CharacterTracker track;
    public List<Transform> positions = new List<Transform>(); // List of positions to assign
    public List<GameObject> Powerups = new List<GameObject>(); // List of game objects with a player tag

    void Start()
    {
        charactertrack= GameObject.FindGameObjectWithTag("character");
        track=charactertrack.GetComponent<CharacterTracker>();
        GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in playerObjects)
        {
            players.Add(player);
        }
        if (positions.Count < players.Count)
        {
            Debug.LogError("Not enough positions for all players!");
            return;
        }

        // Shuffle the list of positions
        Shuffle(positions);

        // Assign random positions to each player
        for (int i = 0; i < players.Count; i++)
        {
            int randomIndex = Random.Range(0, positions.Count);
            if (i==1){
                players[i].GetComponent<Attractable>().tagged=true;
                Debug.Log("tagged");
            }
            Transform randomPosition = positions[randomIndex];
            players[i].transform.position = randomPosition.position;
            positions.RemoveAt(randomIndex);
        }
        track.does();

    }

    // Shuffle a list using Fisher-Yates algorithm
    void Shuffle<T>(List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}



using System.Collections;
using System.Collections.Generic;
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


public class powerupSpawner : MonoBehaviour
{
    public GameObject powerUp;
    public float spawnSpeed=15f;
    public CharacterTracker track;
    //public GameObject secondPowerUp;
    public List<Transform> positions = new List<Transform>();
    private void Start() {
        StartCoroutine(spawn());
    }
    IEnumerator spawn()
    {
        // Check if there are positions available
        if (positions.Count == 0)
        {
            Debug.LogError("No spawn positions available!");
            yield break;
        }

        // Loop indefinitely
        while (true)
        {
            Debug.Log("while");
            // Wait for ten seconds
            yield return new WaitForSeconds(spawnSpeed);

            // Get a random position from the list
            int randomIndex = UnityEngine.Random.Range(0, positions.Count);
            Transform spawnPoint = positions[randomIndex];

            //Instantiate the object at the random position
            Instantiate(powerUp, spawnPoint.position, Quaternion.identity);
            Debug.Log("spawned");
        }
    }
}



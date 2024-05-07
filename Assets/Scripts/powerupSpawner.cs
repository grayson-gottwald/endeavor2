using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerupSpawner : MonoBehaviour
{
    public GameObject charactertrack;

    public CharacterTracker track;
    public List<Transform> positions = new List<Transform>();

    IEnumerator Start()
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
            // Wait for ten seconds
            yield return new WaitForSeconds(10f);

            // Get a random position from the list
            int randomIndex = Random.Range(0, positions.Count);
            Transform spawnPoint = positions[randomIndex];

            // Instantiate the object at the random position
            //Instantiate(Resources.Load, spawnPoint.position, Quaternion.identity);
        }
    }
}



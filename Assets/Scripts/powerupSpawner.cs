using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerupSpawner : MonoBehaviour
{
    public GameObject powerUpPrefab;
    public int maxPowerups = 5; // Maximum number of power-ups to spawn
    public float spawnSpeed = 15f;
    public CharacterTracker track;
    public List<Transform> positions = new List<Transform>();

    private HashSet<Vector3> spawnedPositions = new HashSet<Vector3>(); // Keep track of spawned positions

    private void Start()
    {
        maxPowerups=GameObject.FindGameObjectsWithTag("Player").Length+1;
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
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
            // Check if the maximum number of power-ups has been reached
            if (GameObject.FindGameObjectsWithTag("PowerUp").Length >= maxPowerups)
            {
                Debug.Log("Maximum number of power-ups reached.");
                yield return new WaitForSeconds(spawnSpeed); // Wait before checking again
                continue; // Skip to the next iteration of the loop
            }

            // Wait for the specified spawn speed
            yield return new WaitForSeconds(spawnSpeed);

            // Get a random position from the list
            int randomIndex = Random.Range(0, positions.Count);
            Transform spawnPoint = positions[randomIndex];

            // Check if the position has already been spawned
            while (spawnedPositions.Contains(spawnPoint.position))
            {
                // Select a different spawn point
                randomIndex = (randomIndex + 1) % positions.Count;
                spawnPoint = positions[randomIndex];
            }

            // Instantiate the object at the random position
            Instantiate(powerUpPrefab, spawnPoint.position, Quaternion.identity);

            // Add the spawned position to the HashSet
            spawnedPositions.Add(spawnPoint.position);
        }
    }
}

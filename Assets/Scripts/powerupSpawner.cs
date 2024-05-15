using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerupSpawner : MonoBehaviour
{
    public GameObject powerUpPrefab;
    public int maxPowerups = 5; // Maximum number of power-ups to spawn
    public float spawnSpeed = 15f;
    //List<GameObject> players=new List<GameObject>();
    public List<Transform> positions = new List<Transform>();
    private Queue<GameObject> powerUpPool = new Queue<GameObject>(); // Object pool for power-ups
    private HashSet<Vector3> spawnedPositions = new HashSet<Vector3>(); // Keep track of spawned positions

    private void Start()
    {
        InitializePool();
        GameObject[] players= GameObject.FindGameObjectsWithTag("Player");
        int playercount =players.Length;
        if (playercount<=2){
            spawnSpeed=20;
        }else if(playercount==3){
                spawnSpeed=15;
        }else{
            spawnSpeed=10;
        }
        StartCoroutine(SpawnRoutine());
    }

    private void InitializePool()
    {
        // Instantiate and populate the object pool
        for (int i = 0; i < maxPowerups; i++)
        {
            GameObject newPowerUp = Instantiate(powerUpPrefab, transform.position, Quaternion.identity);
            newPowerUp.SetActive(false); // Deactivate the power-up initially
            powerUpPool.Enqueue(newPowerUp);
        }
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
            // Wait for the specified spawn speed
            yield return new WaitForSeconds(spawnSpeed);

            // Get an inactive power-up from the pool
            GameObject availablePowerUp = GetInactivePowerUp();
            if (availablePowerUp == null)
            {
                Debug.Log("Object pool exhausted.");
                continue; // Skip to the next iteration of the loop
            }

            // Get a random position from the list
            Transform spawnPoint = GetRandomSpawnPoint();

            // Check if the spawn point is already occupied
            while (spawnedPositions.Contains(spawnPoint.position))
            {
                // Get another random spawn point
                spawnPoint = GetRandomSpawnPoint();
            }

            // Set the position of the power-up
            availablePowerUp.transform.position = spawnPoint.position;

            // Activate the power-up
            availablePowerUp.SetActive(true);

            // Add the spawned position to the HashSet
            spawnedPositions.Add(spawnPoint.position);
        }
    }

    private Transform GetRandomSpawnPoint()
    {
        int randomIndex = Random.Range(0, positions.Count);
        return positions[randomIndex];
    }

    private GameObject GetInactivePowerUp()
    {
        // Iterate through the pool and return the first inactive power-up
        foreach (GameObject powerUp in powerUpPool)
        {
            if (!powerUp.activeInHierarchy)
            {
                return powerUp;
            }
        }
        return null; // If no inactive power-ups are found
    }

    private void UpdateSpawnedPositions()
    {
        // Find all active power-ups in the scene
        GameObject[] activePowerUps = GameObject.FindGameObjectsWithTag("PowerUp");

        // Iterate over active power-ups and remove their positions from spawnedPositions
        spawnedPositions.Clear();
        foreach (GameObject powerUp in activePowerUps)
        {
            Vector3 powerUpPosition = powerUp.transform.position;
            if (!powerUp.GetComponent<PoweUp>().taken)
            {
                spawnedPositions.Add(powerUpPosition);
            }
        }
    }

    public void ReturnToPool(GameObject powerUp)
    {
        powerUp.SetActive(false);
        spawnedPositions.Remove(powerUp.transform.position); // Remove from spawned positions
        powerUpPool.Enqueue(powerUp);
        UpdateSpawnedPositions();
    }

    public int NumActivePowerUps()
    {
        // Find all active power-ups in the scene
        GameObject[] activePowerUps = GameObject.FindGameObjectsWithTag("PowerUp");
        return activePowerUps.Length;
    }

    public string GetRandomActivePowerUpType()
    {
        // Find all active power-ups in the scene
        GameObject[] activePowerUps = GameObject.FindGameObjectsWithTag("PowerUp");

        // Choose a random active power-up and return its type
        int randomIndex = Random.Range(0, activePowerUps.Length);
        return activePowerUps[randomIndex].GetComponent<PoweUp>().po;
    }
}

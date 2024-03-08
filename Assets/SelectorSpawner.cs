using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectorSpawner : MonoBehaviour
{

public GameObject prefabToInstantiate;

    // Example method to create a new GameObject from the prefab
    public void CreateNewGameObject()
    {
        // Check if the prefab to instantiate is not null
        if (prefabToInstantiate != null)
        {
            // Instantiate a new GameObject from the prefab at the current position and rotation
            Instantiate(prefabToInstantiate, transform.position, transform.rotation);

            // Optionally, you can parent the new object to another GameObject
            // newObject.transform.parent = parentGameObject.transform;
        }
        else
        {
            // Log a warning if the prefab to instantiate is null
            Debug.LogWarning("Prefab to instantiate is not assigned!");
        }
}
}

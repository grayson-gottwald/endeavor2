using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Track : MonoBehaviour
{
    public GameObject objectToTrack; // The game object to track
    public Camera mainCamera; // The main camera in the scene

    void Update()
    {
        // Get the total number of objectToTrack in the scene
        GameObject[] objects = GameObject.FindGameObjectsWithTag(objectToTrack.tag);
        Debug.Log(objectToTrack.tag);
        
        int totalObjects = objects.Length;
        if (totalObjects>0){
            Debug.Log(totalObjects);
        }

        // Calculate the number of rows and columns based on the total number of objects
        int rows = Mathf.CeilToInt(Mathf.Sqrt(totalObjects));
        int cols = Mathf.CeilToInt((float)totalObjects / rows);

        // Calculate the size of each cell based on the camera's view size and the number of rows and columns
        float cellWidth = mainCamera.orthographicSize * 2f / cols;
        float cellHeight = mainCamera.orthographicSize * 2f / rows;

        // Loop through each object and reposition and rescale it
        for (int i = 0; i < totalObjects; i++)
        {
            // Calculate the row and column index of the current object
            int row = i / cols;
            int col = i % cols;

            // Calculate the position of the current object within its cell
            float posX = -mainCamera.orthographicSize + (cellWidth * col) + (cellWidth / 2f);
            float posY = mainCamera.orthographicSize - (cellHeight * row) - (cellHeight / 2f);

            // Set the position of the object
            Vector3 newPosition = new Vector3(posX, posY, 0f);
            objects[i].transform.position = newPosition;

            // Set the scale of the object to fit within its cell
            objects[i].transform.localScale = new Vector3(cellWidth, cellHeight, 1f);
        }
    }
}

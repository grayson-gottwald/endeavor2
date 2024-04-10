using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Track : MonoBehaviour
{
    float n=0;
    public GameObject objectToTrack; // The game object to track
    public Camera mainCamera; // The main camera in the scene

    void Update()
    {
        // Get the total number of objectToTrack in the scene
        GameObject[] objects = GameObject.FindGameObjectsWithTag(objectToTrack.tag);
        int totalObjects = objects.Length;

        // Calculate the number of rows and columns based on the total number of objects
        int rows = 1; // Fixed to 1 row
        int cols = totalObjects; // Each object occupies one column

        // Calculate the size of each cell based on the camera's view size and the number of rows and columns
        float canvasWidth = mainCamera.orthographicSize * 2f / 4f; // Canvas width is a fourth of the camera width
        float cellWidth = canvasWidth / cols; // Cell width based on the number of objects and canvas width

        // Loop through each object and reposition and rescale it
        for (int i = 0; i < totalObjects; i++)
        {
            float posX = 0;
            if (totalObjects%2!=0){
                if(i>totalObjects/2){
                    posX = (canvasWidth) + (i * (canvasWidth / totalObjects));
                }else if(i<totalObjects/2&&(i+1)>totalObjects/2){
                    posX=0;
                }else{
                    posX = -(canvasWidth) + (i * (canvasWidth / totalObjects));
                }
            }else if(i>totalObjects/2){
                posX = (canvasWidth) + (i * (canvasWidth / totalObjects));
            }else{
                posX = -(canvasWidth) + (i * (canvasWidth / totalObjects));
            }
            // Calculate the position of the current object within its cell
             // Equidistant positioning from the center
            float posY = 0f; // No vertical offset

            // Set the position of the object
            Vector3 newPosition = new Vector3(posX, posY, 0f);
            objects[i].transform.position = newPosition;

            // Set the scale of the object to fit within its cell
            objects[i].transform.localScale = new Vector3(cellWidth, cellWidth, 1f) / 100f; // Scale uniformly
        }
    }
}

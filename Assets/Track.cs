using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Track : MonoBehaviour
{
    public GameObject objectToTrack; // The game object to track
    public Camera mainCamera; // The main camera in the scene
    //n is to control the for loop
    private int n=0;
    public int h;
    public float spacingFactor = 1f;

    void Update()
    {
        // Get the total number of objectToTrack in the scene
        GameObject[] objects = GameObject.FindGameObjectsWithTag(objectToTrack.tag);
        int totalObjects = objects.Length;

        // Calculate the number of rows and columns based on the total number of objects
        //int rows = 1; // Fixed to 1 row
        int cols = totalObjects; // Each object occupies one column

        // Calculate the size of each cell based on the camera's view size and the number of rows and columns
        float canvaWidth = mainCamera.orthographicSize; // Canvas width is a fourth of the camera width
        float cellWidth = canvaWidth / cols; // Cell width based on the number of objects and canvas width
        float canvasWidth= canvaWidth*2;
        // Loop through each object and reposition and rescale it
        for (int i = n; i < totalObjects+n; i++)
        {
            float posX=0;
            // Calculate the position of the current object within its cell
            /*if (totalObjects==1){
                posX=0;
            }else if (i>(totalObjects+1)/2){
                posX =(canvasWidth/(totalObjects+1)*i); // Equidistant positioning from the center
            }else{
                posX = -(canvasWidth) +(canvasWidth/(totalObjects+1)*i); // Equidistant positioning from the center
            }*/
            if (totalObjects%2!=0){
                if(i+1>totalObjects/2){
                    if (i>totalObjects/2){
                        posX = (canvasWidth)-(i * ((canvasWidth) / totalObjects/2));
                    }else{
                        posX=0;
                    }
                }else{
                    posX = -(canvasWidth) + ((i+1) * ((canvasWidth) / totalObjects/2));
                }
            }else{
                if(i>=totalObjects/2){
                    posX = (i * ((canvasWidth) / (totalObjects/2)));
                    
                }else{
                    posX = -(canvasWidth) + (i * ((canvasWidth) / totalObjects));
                }
            }
            float posY = 0f; // No vertical offset

            // Set the position of the object
            Vector3 newPosition = new Vector3(posX, posY, 0f);
            objects[i-n].transform.position = newPosition;

            // Set the scale of the object to fit within its cell
            objects[i-n].transform.localScale = new Vector3(cellWidth, cellWidth, 1f) / 100f; // Scale uniformly
    }
}
}
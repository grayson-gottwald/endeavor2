using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine.UI;


public class getCamera : MonoBehaviour
{
    public GameObject canvasPrefab;

    void Start()
    {
        // Instantiate the Canvas prefab
        GameObject canvasInstance = Instantiate(canvasPrefab);
        
        // Get the PlayerInput component from the instantiated Canvas
        
    }
}
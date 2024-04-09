using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine.UI;


public class getCamera : MonoBehaviour
{
    public Camera playerCamera;
    
    void Start()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        playerInput.camera = playerCamera;
    }
}

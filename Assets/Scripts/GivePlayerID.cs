using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class GivePlayerID : MonoBehaviour
{
    // Start is called before the first frame update
    public PlayerInput playerInput;

    private void Start()
    {
        // Get a reference to the PlayerInput component attached to this GameObject
        playerInput = GetComponent<PlayerInput>();

        // Access the player ID
        int playerID = playerInput.playerIndex;
        
        Debug.Log("Player ID: " + playerID);
    }
    void Update()
    {
        
    }
}

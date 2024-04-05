using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine.UI;


public class getCamera : MonoBehaviour
{
    public Camera cam;
    public GameObject came;
    private PlayerInput l;
    // Start is called before the first frame update
    void Start()
    {
        came= GameObject.Find("MainCamera");
        cam= came.GetComponent<Camera>();
        l= GetComponent<PlayerInput>();
        l.camera=cam;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Users;
using UnityEngine.InputSystem.Utilities;
using UnityEditor;
public class keep : MonoBehaviour
{
    private GameObject m;
    private PlayerInput e;
    private GameObject pID;
    public GameObject PlayerPrefab;
    private string prefabPath= "Assets/characters/Player.prefab";


    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (PlayerPrefab!=null){
            Debug.Log("worked");
        }else{
            Debug.Log("no worked");
        }
        if(m!=null){
            Debug.Log(m);
        }
        
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    public void transferPlayer(){
        pID=Instantiate(PlayerPrefab);
        var existingComponent = m.GetComponent("PlayerInput");
        var newComponent = pID.AddComponent<PlayerInput>();
        CopyComponentTo(pID,existingComponent);
    }
    public void CopyComponentTo(GameObject targetGameObject, Component componentToCopy)
    {
        if (componentToCopy != null && targetGameObject != null)
        {
            Type type = componentToCopy.GetType();
            var newComponent = targetGameObject.AddComponent(type);

            // Get all fields of the component
            FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

            foreach (FieldInfo field in fields)
            {
                // Copy the value of each field from the original component to the new component
                field.SetValue(newComponent, field.GetValue(componentToCopy));
            }
        }
        else
        {
            Debug.LogError("Invalid GameObject or component provided.");
        }
    }
    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
         
         e=pID.GetComponent<PlayerInput>();
         //e.playerIndex=m.playerIndex;
    }

}

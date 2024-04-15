using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Users;
using UnityEngine.InputSystem.Utilities;
using UnityEditor;
public class keep : MonoBehaviour
{
    private PlayerInput m;
    private PlayerInput e;
    private GameObject pID;
    public GameObject PlayerPrefab;
    private string path= "characters/Player.prefab";


    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefab = Assets.Load<GameObject>(path);
        if (PlayerPrefab!=null){
            Debug.Log("worked");
        }else{
            Debug.Log("no worked");
        }
        m= GetComponentInParent<PlayerInput>();
        if(m!=null){
            Debug.Log(m.playerIndex);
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
    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
         pID=Instantiate(PlayerPrefab);
         e=pID.GetComponent<PlayerInput>();
         e.m_PlayerIndex=m.playerIndex;
    }

}

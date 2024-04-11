
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class select : MonoBehaviour
{
    public Button next;
    public Button back;
    public Button selector;
    public PlayerControls pl;
    private bool cancel;
    // Start is called before the first frame update
    void Start()
    {
        pl= new PlayerControls();
    }

    // Update is called once per frame
    void OnMove(InputValue inputValue){
        float di = inputValue.Get<Vector2>().x;
        if (di<0&&cancel==false){
            back.onClick.Invoke();
            cancel=true;
            return;
            }
        if(di==0){
            cancel=false;
        }
        if(di>0&&cancel==false){
            next.onClick.Invoke();
            cancel=true;
            return;
        }
    }
    void OnSelect(InputValue input){
        Debug.Log("here");
        selector.onClick.Invoke();
    }


}

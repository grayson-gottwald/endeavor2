using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine.UI;
using JetBrains.Annotations;

public class SpriteManager : MonoBehaviour
{
    public SpriteRenderer Sk;
    public bool Ready=false;
    public Image sr;
    public List<Sprite> skins = new List<Sprite>();
    private int selectedSkin=0;
    public SpriteRenderer s;
    public GameObject playerskin;
    public void Start() {
        //playerskin=GameObject.Find("skin");
        s=playerskin.GetComponent<SpriteRenderer>();
    }
    public void nextOption(){
        selectedSkin=selectedSkin+1;
        if (selectedSkin==skins.Count){
            selectedSkin=0;
        }
        sr.sprite=skins[selectedSkin];
        s.sprite = skins[selectedSkin];
        Sk.sprite = skins[selectedSkin];
    }
    public void BackOption(){
        selectedSkin=selectedSkin-1;
        if (selectedSkin<0){
            selectedSkin=skins.Count-1;
        }
        sr.sprite=skins[selectedSkin];
        s.sprite = skins[selectedSkin];
        Sk.sprite = skins[selectedSkin];
    }
    public void PlayGame(){
        Debug.Log("tried");
        //calling function in keep script to take its parents PlayerInput
        //DontDestroyOnLoad(gameObject);
        GameObject[] skinGameObjects = GameObject.FindGameObjectsWithTag("Skin");
        foreach (GameObject skinGameObject in skinGameObjects)
        {
            keep keepScript = skinGameObject.GetComponent<keep>();
            if (keepScript != null)
            {
                //skinGameObject.GetComponent<SpriteRenderer>().sprite=skins[selectedSkin];
                keepScript.transferPlayer();
            }
        //GameObject otherGameObject = GameObject.Find("skin");
        //keep Keep=otherGameObject.GetComponent<keep>();
        //Keep.transferPlayer();
        SceneManager.LoadScene("level1");
        
    }
}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class SpriteManager : MonoBehaviour
{
    public SpriteRenderer s;
    public SpriteRenderer sr;
    public List<Sprite> skins = new List<Sprite>();
    private int selectedSkin=0;
    public GameObject playerskin;
    public void Start() {
        playerskin=transform.Find("skin").gameObject;
        s=playerskin.GetComponent<SpriteRenderer>();
        sr=GetComponentInParent<SpriteRenderer>();
    }
    public void nextOption(){
        selectedSkin=selectedSkin+1;
        if (selectedSkin==skins.Count){
            selectedSkin=0;
        }
        sr.sprite=skins[selectedSkin];
        s.sprite = skins[selectedSkin];
    }
    public void BackOption(){
        selectedSkin=selectedSkin-1;
        if (selectedSkin<0){
            selectedSkin=skins.Count-1;
        }
        sr.sprite=skins[selectedSkin];
        s.sprite = skins[selectedSkin];
    }
    public void PlayGame(){
        PrefabUtility.SaveAsPrefabAsset(playerskin, "Assets/characters/skin.prefab");
        
    }
}

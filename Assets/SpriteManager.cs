using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagment;
using UnityEditor;

public class SpriteManager : MonoBehaviour
{
    public spriteRenderer sr;
    public List<Sprite> skins = new List<Sprite>();
    private int selectedSkin=0;
    public GameObject playerskin;
    public void nextOption(){
        selectedSkin=selectedSkin+1;
        if (selectedSkin==skins.Count){
            selectedSkin=0;
        }
        sr.sprite=skins[selectedSkin];
    }
    public void BackOption(){
        selectedSkin=selectedSkin-1;
        if (selectedSkin<0){
            selectedSkin=skins.Count-1;
        }
        sr.sprite=skins[selectedSkin];
    }
    public void PlayGame(){
        PrefabUtility.SaveAsPrefabAsset(playerskin, "Asset/selectedskin.prefab");
        
    }
}

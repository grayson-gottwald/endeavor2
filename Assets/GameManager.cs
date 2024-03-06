using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject skin;
    public GameObject player;
    private Sprite playersprite;
    void Start()
    {
        playersprite=skin.GetComponent<SpriteRenderer>().sprite;
        player.GetComponent<SpriteRenderer>().sprite=playersprite;
    }

}

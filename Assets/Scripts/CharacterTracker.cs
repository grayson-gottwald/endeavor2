using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterTracker : MonoBehaviour
{
    public float taggingDistance = 0.5f;
    public float tagCooldown = 3f;
    public bool taggable = true;
    public float height = 0.9f;
    public List<bool> tagger;
    public float tim;
    public float timm;
    public GameObject ti;
    public timer GetTimer;
    public List<Transform> positions = new List<Transform>(); // List of positions to assign
    public List<GameObject> players = new List<GameObject>(); // List of game objects with a player tag
    public List<UnityEngine.SceneManagement.Scene> scenes = new List<UnityEngine.SceneManagement.Scene>();

    void Start()
    {
        ti = GameObject.FindGameObjectWithTag("timer");
        GetTimer = ti.GetComponent<timer>();
        tim = GetTimer.timeLeft;
        //    players[1].GetComponent<Attractable>().tagged=true;
    }

    private void Update()
    {
        //Time.timeScale=Timescal;

        //Debug.Log(Time.deltaTime);
        for (int i = 0; i < players.Count; i++)
        {
            tagger[i] = players[i].GetComponent<Attractable>().tagged;
            //Debug.Log(tagger[i]);
            if (tagger[i] == true)
            {
                transform.position = new Vector3(players[i].transform.position.x, players[i].transform.position.y + height, players[i].transform.position.z);
            }
        }
        tagg();
        timm = GetTimer.timeLeft;
    }
    public void initialTag()
    {
        players[1].GetComponent<Attractable>().tagged = true;
    }
    SceneManager.GetActiveScene()
    public void OnSceneLoaded()
    {
        if (SceneManager.sceneLoaded = scenes)
        {

        }
        initialTag();
    }
    public void does()
    {
        GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in playerObjects)
        {
            players.Add(player);
        }
        for (int i = 0; i < players.Count; i++)
        {
            tagger.Add(players[i].GetComponent<Attractable>().tagged);
            Debug.Log(tagger[i]);
        }
    }

    public void tagg()
    {
        if (taggable)
        {
            foreach (GameObject player in players)
            {
                player.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, 0);

                foreach (GameObject otherPlayer in players)
                {
                    if (player != otherPlayer)
                    {
                        float distance = Vector3.Distance(player.transform.position, otherPlayer.transform.position);

                        if (distance < taggingDistance && player.GetComponent<Attractable>().tagged)
                        {
                            otherPlayer.GetComponent<Attractable>().tagged = true;
                            player.GetComponent<Attractable>().tagged = false;
                            StartCoroutine(Cooldown());
                            tim = GetTimer.timeLeft;
                            return;
                        }
                    }
                }
            }
        }
    }

    IEnumerator Cooldown()
    {
        // Check if it's already on cooldown
        if (!taggable)
        {
            yield break;
        }

        // Start the cooldown
        taggable = false;

        // Wait for the tag cooldown duration
        yield return new WaitForSeconds(tagCooldown);

        // End the cooldown
        taggable = true;
    }
}

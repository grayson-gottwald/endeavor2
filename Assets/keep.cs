using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class keep : MonoBehaviour
{
    private GameObject m;
    // Start is called before the first frame update
    void Start()
    {
       m= GetComponent<GameObject>();
       DontDestroyOnLoad(m); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

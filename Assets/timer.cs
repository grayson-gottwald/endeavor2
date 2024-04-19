using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class timer : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float timeLeft;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeLeft-=Time.deltaTime;
        int minutes= Mathf.FloorToInt(timeLeft/60);
        int seconds= Mathf.FloorToInt(timeLeft%60);
        timerText.text= string.Format("{0:00}:{1:00}",minutes,seconds);
    }
}

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditorInternal;
using UnityEngine;

public class timer : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float timeLeft;
    public int minutes;
    public int seconds;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeLeft-=Time.deltaTime;
        minutes= Mathf.FloorToInt(timeLeft/60);
        seconds= Mathf.FloorToInt(timeLeft%60);
        timerText.text= string.Format("{0:00}:{1:00}",minutes,seconds);
    }
}

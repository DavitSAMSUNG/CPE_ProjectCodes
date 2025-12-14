using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class VisibleTimer : MonoBehaviour
{
    public float startTime = 1200f;   
    public bool autoStart = true;
    public TMP_Text timerText;

    private float timeRemaining;
    private bool isRunning;
    public GameObject targetObject;
    

    void Start()
    {
        startTime = timeStore.SelectedTime;
        timeRemaining = startTime;
        if (autoStart)
            isRunning = true;
    }

    void Update()
    {
        if (!isRunning) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining < 0)
        {
            timeRemaining = 0;
            targetObject.SetActive(true);
            isRunning = false;
        }

        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
    
     public void ReduceTimeBy30()
    {
        timeRemaining -= 30f;
        if (timeRemaining < 0)
            timeRemaining = 0;

        UpdateDisplay();
    }
}


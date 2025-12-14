using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectTimeButton : MonoBehaviour
{
    public float timeInSeconds;

    public void OnButtonClic()
    {
        timeStore.SelectedTime = timeInSeconds;
        Debug.Log("Selected time set to: " + timeStore.SelectedTime + " seconds");
    }
}

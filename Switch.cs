using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class hsudhsd : MonoBehaviour
{
    public string sceneToLoad;
    void Start()
    {
        
    }
    public void SwitchScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }


    
}

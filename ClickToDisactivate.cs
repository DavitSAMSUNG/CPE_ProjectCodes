using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickToDisactivate : MonoBehaviour
{
    public GameObject objectToDisactivate;
  
    public void OnXRActivate()
    {
        activateObject();
    }
    private void activateObject()
    {
        // Your original logic goes here
        if (objectToDisactivate.activeInHierarchy)
        {
            objectToDisactivate.SetActive(false);
        }
        Debug.Log("Clicked in VR!");
    }
}
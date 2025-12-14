using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Symptclick : MonoBehaviour
{
    public GameObject objectToActivate1;
    public GameObject objectToActivate2;
    public Transform database;
    public void OnXRActivate()
    {
        ObjectActivate();
    }
    private void ObjectActivate()
    {
        Debug.Log("blabla");
        if (!objectToActivate1.activeInHierarchy)
        {
            objectToActivate1.SetActive(true);
        }
        if (!objectToActivate2.activeInHierarchy)
        {
            objectToActivate2.SetActive(true);
        }
        foreach (Transform child in database)
        {
            child.gameObject.SetActive(false);
        }
    

        Debug.Log("sympt Clicked in VR!");
    }
}

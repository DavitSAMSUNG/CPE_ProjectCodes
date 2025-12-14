using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class disappearing : MonoBehaviour
{
    public float delay;
    // Start is called before the first frame update
    void Start()
    {

        Invoke("HideObject", delay);

    }

    // Update is called once per frame
 
    void HideObject()
    {
        // Deactivate the object
        gameObject.SetActive(false);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class extr_lev : MonoBehaviour
{
    private bool extreme=true;
    private GameObject objectToDisactivate;
   
    public void set_level(bool isExtreme){
        extreme = isExtreme;
    }

    public void OnXRActivate()
    {
        whenClick();
    }

    public void Receive(GameObject selected)
    {
        objectToDisactivate = selected;
    }

    public void whenClick(){
        if (extreme){
            if (objectToDisactivate.activeInHierarchy)
                {
                    Destroy(objectToDisactivate);
                }
        }
    }
}
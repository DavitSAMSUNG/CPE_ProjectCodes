using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class clickToActivate : MonoBehaviour
{
    public GameObject objectToActivate;
    public void OnClick()
    {
        DoClick();
    }
    private void DoClick()
    {
        objectToActivate.SetActive(!objectToActivate.activeInHierarchy);
    }
}


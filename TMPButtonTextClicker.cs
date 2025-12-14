using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TMPButtonTextReader : MonoBehaviour
{
    [Header("Parent that contains all UI panels")]
    public Transform databaseParent;
    public extr_lev receiver;

    public void OnButtonClicked()
    {
        TextMeshProUGUI tmp = GetComponentInChildren<TextMeshProUGUI>();
        if (tmp == null) return;

        string buttonText = tmp.text;

        Debug.Log("Button text: " + buttonText);

        foreach (Transform child in databaseParent)
        {
            bool shouldBeActive = child.name == buttonText;
            child.gameObject.SetActive(shouldBeActive);
            
            if (shouldBeActive)
            {
                receiver.Receive(child.gameObject);
            }
        }
    }
}



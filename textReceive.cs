using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class textReceive : MonoBehaviour
{
    [SerializeField] private TMP_Text buttonText;
    //[SerializeField] private ReceiverScript receiver;

    public void SendValue()
    {

        string value = buttonText.text;
        //receiver.ReceiveValue(value);
    }
}


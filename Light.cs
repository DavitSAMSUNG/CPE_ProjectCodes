using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Light : MonoBehaviour

{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}


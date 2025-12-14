using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class button_multi : MonoBehaviour
{
    public InputActionProperty altButton;
    public GameObject grabbableObject;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void OnEnable()
    {
        altButton.action.Enable();
        altButton.action.performed += Action1;
    }

    private void OnDisable()
    {
        altButton.action.Disable();
        altButton.action.performed -= Action1;
    }
    private void Action1(InputAction.CallbackContext ctx)
    {
        Debug.Log("Action 2 triggered");
        if (grabbableObject != null)
        {
            grabbableObject.SetActive(true);
            return;
        }
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPosition : MonoBehaviour
{

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Transform originalParent;
    // Start is called before the first frame update
    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        originalParent=transform.parent;
    }
    public Vector3 get_initial_position()
    {
        return initialPosition;
    }
    public Quaternion get_initial_rotation() {  
        return initialRotation;
    }
    public Transform get_original_parent()
    {
        return originalParent;
    }

    // Update is called once per frame


}

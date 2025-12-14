using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class saved_object_return : MonoBehaviour
{
    private GameObject saved;
    private Vector3 position;
    private Quaternion rotation;
    private Transform originalParent;

    public void set_object(GameObject k)
    {
        saved = k;
    }
    public void set_position(Vector3 p)
    {
        position = p;
    }
    public void set_rotation(Quaternion r)
    {
        rotation = r;
    }
    public void set_parent(Transform p)
    {
        originalParent = p;
    }
    public  void OnClick()
    {
        if (saved != null)
        {
            
            saved.transform.SetParent(originalParent, true);
            saved.transform.SetPositionAndRotation(position, rotation);
            saved.SetActive(true);
        }
    }

    // Update is called once per frame

}

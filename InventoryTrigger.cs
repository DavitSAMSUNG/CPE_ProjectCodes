using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class InventoryTrigger : MonoBehaviour
{
    public  Transform menuToCheck; // the object in the menu
    public string itemTag = "Grabbable"; // the tag of the grabbed item
 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(itemTag))
        {
            other.gameObject.SetActive(false);
            foreach (Transform child in menuToCheck)
            {
                Text txt = child.GetComponentInChildren<Text>();
                
                if (txt != null)
                {
                    if (txt.text == other.name)
                    {
                        break;
                    }
                    if (txt.text == "-")
                    {
                        child.GetComponentInChildren<saved_object_return>()?.set_object(other.gameObject);
                        child.GetComponentInChildren<saved_object_return>()?.set_position(other.gameObject.GetComponent<ObjectPosition>().get_initial_position());
                        child.GetComponentInChildren<saved_object_return>()?.set_rotation(other.gameObject.GetComponent<ObjectPosition>().get_initial_rotation());
                        child.GetComponentInChildren<saved_object_return>()?.set_parent(other.gameObject.GetComponent<ObjectPosition>().get_original_parent());
                        txt.text = other.name;
                        break;
                    }
                }
               
            }
            
        }
    }
}

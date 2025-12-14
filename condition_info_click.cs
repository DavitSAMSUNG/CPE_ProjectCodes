using UnityEngine;
using UnityEngine.UI;

public class Condition_info_click : MonoBehaviour
{
    public Transform panel;
    public GameObject target;

    public void Pressed()
    {
        if (target == null || panel == null)
            return;

        // Activate target first
        target.SetActive(true);

        foreach (Transform child in panel)
        {
            if (child.gameObject != target)
            {
                child.gameObject.SetActive(false);
            }
        }
    }
}

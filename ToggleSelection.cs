using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class ToggleSelection : MonoBehaviour
{
    public ToggleGroup toggleGroup;

    public string GetSelectedText()
    {
        Toggle selectedToggle = toggleGroup.ActiveToggles().FirstOrDefault();

        if (selectedToggle != null)
        {

            Text label = selectedToggle.GetComponentInChildren<Text>();
            return label.text;
        }

        return null;
    }
}

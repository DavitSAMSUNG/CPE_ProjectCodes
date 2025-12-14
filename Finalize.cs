using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Finalize : MonoBehaviour
{

    public Patient_Object patient_Object;
    public ToggleSelection toggleSelection;
    public GameObject Win;
    public GameObject Lose;
    public GameObject Diagnosis;


    // Start is called before the first frame update
    public void Fin_Click()
    {

        string userAnswer = toggleSelection.GetSelectedText();
        string actualDiagnosis = patient_Object.GetDiagnosis();
        if (userAnswer == actualDiagnosis)
        {
            Win.SetActive(true);
            Diagnosis.SetActive(false);
        }
        else
        {
            Lose.SetActive(true);
            Diagnosis.SetActive(false);
        }
    }
}

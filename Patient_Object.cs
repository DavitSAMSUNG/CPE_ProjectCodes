using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Patient_Object : MonoBehaviour
{

    public TMP_Text nameText;
    public TMP_Text ageText;
    public TMP_Text occupationText;
    public TMP_Text symptomsText1;
    public TMP_Text symptomsText2;
    public TMP_Text symptomsText3;
    public TMP_Text symptomsText4;
    public TMP_Text symptomsText5;
    public TMP_Text symptomsText6;
    public TMP_Text symptomsText7;
    public TMP_Text aditionalSymptomsText1;
    public TMP_Text aditionalSymptomsText2;
    public TMP_Text diagnosisText;
    Patient patient1;
    Patient patient2;
    Patient patient3;
    Patient patient4;
    Patient randomPatient;
    void Start()
    {
        patient1 = new Patient("Daniel H.", 34, "Long-haul truck driver",
         new string[] { "Persistent cough for 3 weeks", "Fatigue", "Mild fever",
         "Shortness of breath", "Decreased appetite", "Back pain", "Pain around abdomen" },
          new string[] { "Waking up warm", "Construction worker" },
           "Tuberculosis");
        patient2 = new Patient("Aisha R.", 28, "Graduate student", new string[] { "Shortness of breath", "Severe headache", "Chest tightness", "Light-headedness","-Rash on arms and legs", "-Feeling panicked", "Cough" }, new string[] {"Was watching tv when it started", ""}, "Pulmonary Embolism");
        patient3 = new Patient("David M.", 47, "Accountant", new string[] { "Upper abdominal pain after lunch", "Nausea", "Fatigue","-Pain radiates to shoulder", "-No fever", "Mild shortness of breath" }, new string[] {"Pain after a fatty meal", ""}, "Heart attack");
        patient4 = new Patient("Priya S.", 19, "First-year university student", new string[] { "Headache for 2 days", "Fever", "Fatigue", "Runny nose","-Stiff neck (mild)—she says “it just hurts to look down”", "-No cough", "Light sensitivity" }, new string[] {"Eyes hurt when looking at phone", ""}, "Meningitis");

        Patient[] patients = { patient1, patient2, patient3, patient4};

        int randomIndex = Random.Range(0, patients.Length);
        randomPatient = patients[randomIndex];



        nameText.text = randomPatient.GetName();
        ageText.text = randomPatient.GetAge().ToString();
        occupationText.text = randomPatient.GetOccupation();
        symptomsText1.text = randomPatient.GetSymptoms()[0];
        symptomsText2.text = randomPatient.GetSymptoms()[1];
        symptomsText3.text = randomPatient.GetSymptoms()[2];
        symptomsText4.text = randomPatient.GetSymptoms()[3];
        symptomsText5.text = randomPatient.GetSymptoms()[4];
        symptomsText6.text = randomPatient.GetSymptoms()[5];
        if (randomPatient.GetSymptoms().Length > 6)
        {
            symptomsText7.text = randomPatient.GetSymptoms()[6];
        }
        else                                               
        {
            symptomsText7.text = "";
        }

        aditionalSymptomsText1.text = randomPatient.GetAdditionalSymptoms()[0];
        aditionalSymptomsText2.text = randomPatient.GetAdditionalSymptoms()[1];
        diagnosisText.text = randomPatient.GetDiagnosis();
    }

    public string GetDiagnosis()
    {
        return randomPatient.GetDiagnosis();
    }
}



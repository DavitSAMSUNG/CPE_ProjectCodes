using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Patient
{
    private string name;
    private int age;
    private string occupation;
    private string[] symptoms;
    private string[] additionalSymptoms;
    private string actualDiagnosis;


    public Patient(string name, int age, string occupation, string[] symptoms, string[] additionalSymptoms, string actualDiagnosis)
    {

        this.name = name;
        this.age = age;
        this.occupation = occupation;
        this.symptoms = new string[symptoms.Length];
        this.additionalSymptoms = new string[additionalSymptoms.Length];
        this.actualDiagnosis = actualDiagnosis;

        for (int i = 0; i < symptoms.Length; i++)
        {
            this.symptoms[i] = symptoms[i];
        }
        for (int j = 0; j < additionalSymptoms.Length; j++)
        {
            this.additionalSymptoms[j] = additionalSymptoms[j];
        }
    }

    public string GetName()
    {
        return name;
    }

    public int GetAge()
    {
        return age;
    }

    public string GetOccupation()
    {
        return occupation;
    }

    public string[] GetSymptoms()
    {
        return symptoms;
    }

    public string[] GetAdditionalSymptoms()
    {
        return additionalSymptoms;
    }

    public string GetDiagnosis()
    {
        return actualDiagnosis;
    }
}

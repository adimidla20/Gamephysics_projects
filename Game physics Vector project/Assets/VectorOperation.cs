using UnityEngine;
using TMPro;

public class VectorOperation : MonoBehaviour
{
    [Header("Points")]
    public GameObject sphereA;
    public GameObject sphereB;
    public GameObject sphereC;

    [Header("Position")]
    public Vector3 vectorA = new Vector3(1, 2, 3);
    public Vector3 vectorB = new Vector3(4, 5, 6);
    Vector3 vectorC;

    [Header("Text")]
    public TextMeshProUGUI sphereA_co;
    public TextMeshProUGUI sphereB_co;
    public TextMeshProUGUI sphereC_co;

    void Update()
    {
    
        sphereA.transform.position = vectorA;
        sphereB.transform.position = vectorB;

        sphereA_co.text = "SphereA: " + FormatVector(vectorA);
        sphereB_co.text = "SphereB: " + FormatVector(vectorB);

        if (Input.GetKeyDown(KeyCode.A))
        {
            Vector3 vectorC = vectorA + vectorB;
            Debug.Log("Addition: " + vectorC);
            sphereC.transform.position = vectorC;
            sphereC_co.text = "SphereC: " + FormatVector(vectorC);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            Vector3 vectorC = vectorA - vectorB;
            Debug.Log("Subtraction: " + vectorC);
            sphereC.transform.position = vectorC;
            sphereC_co.text = "SphereC: " + FormatVector(vectorC);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            float result = Vector3.Dot(vectorA, vectorB);
            Debug.Log("Dot Product: " + result);
            sphereC.transform.position = vectorC;
            sphereC_co.text = "SphereC: " + result;
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            Vector3 vectorC = Vector3.Cross(vectorA, vectorB);
            Debug.Log("Cross Product: " + vectorC);
            sphereC.transform.position = vectorC;
            sphereC_co.text = "SphereC: " + FormatVector(vectorC);
        }
    }

    string FormatVector(Vector3 v)
    {
        return v.x.ToString("F2") + ", " + v.y.ToString("F2") + ", " + v.z.ToString("F2");
    }

}
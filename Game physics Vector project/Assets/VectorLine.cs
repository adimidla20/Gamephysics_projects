using UnityEngine;

public class VectorLine : MonoBehaviour
{

    public GameObject cubeA;
    public GameObject cubeB;
    public GameObject cubeC;

    [Header("Visual Lines")]
    public LineRenderer lineToA;
    public LineRenderer lineToB;
    public LineRenderer lineToC;

    // Update is called once per frame
    void Update()
    {
        UpdateLine(lineToA, Vector3.zero, cubeA.transform.position);
        UpdateLine(lineToB, Vector3.zero, cubeB.transform.position);

        if (cubeC != null && lineToC != null)
        {
            UpdateLine(lineToC, Vector3.zero, cubeC.transform.position);
        }
    }

    void UpdateLine(LineRenderer line, Vector3 start, Vector3 end)
    {
        line.SetPosition(0, start);
        line.SetPosition(1, end);
    }
}

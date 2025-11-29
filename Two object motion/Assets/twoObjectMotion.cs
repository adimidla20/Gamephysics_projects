using UnityEngine;

public class TwoConditionsMotion : MonoBehaviour
{
    [Header("Same Direction Group")]
    public Rigidbody boxA_Same;
    public Rigidbody boxB_Same;

    [Header("Opposite Direction Group")]
    public Rigidbody boxA_Opp;
    public Rigidbody boxB_Opp;

    public float speedA = 5f;
    public float speedB = 10f;

    void Start()
    {
        // Freeze rotations
        boxA_Same.freezeRotation = true;
        boxB_Same.freezeRotation = true;
        boxA_Opp.freezeRotation = true;
        boxB_Opp.freezeRotation = true;

        // Turn off gravity for all
        boxA_Same.useGravity = false;
        boxB_Same.useGravity = false;
        boxA_Opp.useGravity = false;
        boxB_Opp.useGravity = false;
    }

    void FixedUpdate()
    {
        // Group 1: Same Direction
        boxA_Same.AddForce(Vector3.right * speedA, ForceMode.Acceleration);
        boxB_Same.AddForce(Vector3.right * speedB, ForceMode.Acceleration);

        // Group 2: Opposite Direction
        boxA_Opp.AddForce(Vector3.right * speedA, ForceMode.Acceleration);
        boxB_Opp.AddForce(Vector3.left * speedB, ForceMode.Acceleration);
    }
}
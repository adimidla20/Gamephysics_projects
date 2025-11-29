//Adi Midla
//24bcg10117
using UnityEngine;

public class SphereCollision : MonoBehaviour
{
    public GameObject sphere2;
    public float m1 = 1f;
    public float m2 = 1f;
    public float initialVelocity = 5f;
    public float damping = 0.98f;  // how quickly they slow down

    private bool hasCollided = false;
    private float v1, v2;

    void Start()
    {
        // Set initial velocities
        v1 = initialVelocity;
        v2 = 0f;

        // Print initial conditions
        Debug.Log("=== Initial Conditions ===");
        Debug.Log("Initial Velocity of Sphere1 (u1): " + v1);
        Debug.Log("Initial Velocity of Sphere2 (u2): " + v2);
        Debug.Log("Mass of Sphere1 (m1): " + m1);
        Debug.Log("Mass of Sphere2 (m2): " + m2);
    }

    void Update()
    {
        if (!hasCollided)
        {
            // Move Sphere1 until collision
            transform.position += new Vector3(v1, 0, 0) * Time.deltaTime;
        }
        else
        {
            // Apply damping (gradual slowing)
            v1 *= damping;
            v2 *= damping;

            // Stop completely when very small
            if (Mathf.Abs(v1) < 0.01f) v1 = 0;
            if (Mathf.Abs(v2) < 0.01f) v2 = 0;

            // Move both
            transform.position += new Vector3(v1, 0, 0) * Time.deltaTime;
            sphere2.transform.position += new Vector3(v2, 0, 0) * Time.deltaTime;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == sphere2 && !hasCollided)
        {
            hasCollided = true;

            // Elastic collision formulas
            float newV1 = ((m1 - m2) / (m1 + m2)) * initialVelocity;
            float newV2 = (2 * m1 / (m1 + m2)) * initialVelocity;

            // Special handling for Case 3: m2 >> m1
            if (m2 > m1 * 100f)  // "effectively infinite mass"
            {
                newV1 = -initialVelocity; // Sphere1 bounces back
                newV2 = 0f;              // Sphere2 stays still
            }

            v1 = newV1;
            v2 = newV2;

            // Print final results
            Debug.Log("=== Final Velocities After Collision ===");
            Debug.Log("Final Velocity of Sphere1 (v1): " + v1);
            Debug.Log("Final Velocity of Sphere2 (v2): " + v2);
        }
    }
}
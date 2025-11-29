using UnityEngine;

public class StopOnCollision : MonoBehaviour
{
    public float speed = 5f;   // starting speed
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;  // move forward in facing direction
    }

    void OnCollisionEnter(Collision collision)
    {
        // Ignore collision with Plane
        if (collision.gameObject.name == "Plane" || collision.gameObject.CompareTag("Ground"))
            return;

        // Bounce this object back with same speed (specular reflection)
        Vector3 contactNormal = collision.GetContact(0).normal;
        rb.linearVelocity = Vector3.Reflect(rb.linearVelocity, contactNormal);

        // Bounce the other object if it has a Rigidbody
        Rigidbody otherRb = collision.rigidbody;
        if (otherRb != null)
        {
            otherRb.linearVelocity = Vector3.Reflect(otherRb.linearVelocity, -contactNormal);
        }

    }
}
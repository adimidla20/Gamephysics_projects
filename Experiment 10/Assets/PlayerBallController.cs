using UnityEngine;

public class PlayerBallController : MonoBehaviour
{
    // Public variable for movement speed, adjustable in the Inspector.
    public float moveSpeed = 15f;

    // Private variable to hold a reference to our Rigidbody.
    private Rigidbody rb;

    void Start()
    {
        // Get the Rigidbody component attached to this GameObject.
        rb = GetComponent<Rigidbody>();
    }

    // FixedUpdate is used for physics calculations. It runs on a fixed timer.
    void FixedUpdate()
    {
        // Get input from the keyboard (Arrow keys or WASD).
        // "Horizontal" maps to A/D and Left/Right arrows.
        // "Vertical" maps to W/S and Up/Down arrows.
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        // Create a 3D vector for our movement direction. Y is 0 as we move on a flat plane.
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // Apply a force to the Rigidbody based on our input and moveSpeed.
        rb.AddForce(movement * moveSpeed);
    }
}
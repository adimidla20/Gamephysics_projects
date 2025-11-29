using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Public variables to adjust in the Inspector
    public float moveSpeed = 5.0f;
    public float gravity = -9.81f;

    // Private variables
    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        // Get the CharacterController component attached to this GameObject
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // --- Ground Check & Gravity ---
        // If the controller is on the ground, reset the vertical velocity
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // A small downward force to keep it grounded
        }

        // --- Player Movement ---
        // Get input from WASD or arrow keys
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Create a movement vector based on the direction the player is facing
        Vector3 move = transform.right * x + transform.forward * z;

        // Apply the movement
        controller.Move(move * moveSpeed * Time.deltaTime);

        // --- Apply Gravity ---
        // Add gravity to our velocity
        velocity.y += gravity * Time.deltaTime;
        // Apply the velocity (gravity) to the controller
        controller.Move(velocity * Time.deltaTime);
    }
}
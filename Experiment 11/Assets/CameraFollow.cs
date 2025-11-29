using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // The player object that the camera will follow
    public Transform playerTarget;

    // The offset distance between the player and camera
    public Vector3 offset = new Vector3(0f, 6f, -12f);

    // This is called after all Update functions have been called
    void LateUpdate()
    {
        // Check if the playerTarget has been assigned
        if (playerTarget == null)
        {
            Debug.LogWarning("Player target not set for the camera follow script.");
            return;
        }

        // Update the camera's position
        transform.position = playerTarget.position + offset;
    }
}
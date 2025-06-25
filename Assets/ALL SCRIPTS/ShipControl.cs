using UnityEngine;

public class ShipWASDMovement : MonoBehaviour
{
    public float moveSpeed = 10f;       // Forward/backward speed
    public float turnSpeed = 100f;      // Left/right rotation speed

    void Update()
    {
        // Get input from keyboard (W/S for forward/backward)
        float moveInput = Input.GetAxis("Vertical"); // W/S or Up/Down
        float turnInput = Input.GetAxis("Horizontal"); // A/D or Left/Right

        // Move the ship forward/backward
        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime);

        // Rotate the ship left/right
        transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.deltaTime);
    }
}

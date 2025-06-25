using UnityEngine;

public class enemyShip : MonoBehaviour
{
    public Transform pointA;         // Start point
    public Transform pointB;         // End point
    public float speed = 5f;         // Movement speed
    public float rotationSpeed = 2f; // Rotation speed

    private Vector3 targetPosition;

    void Start()
    {
        targetPosition = pointB.position; // Start moving towards pointB
    }

    void Update()
    {
        // Move towards the target point
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        // Rotate smoothly towards the target direction
        Vector3 direction = (targetPosition - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        }

        // If the ship reaches the target, switch to the other point
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            // Swap the target
            targetPosition = (targetPosition == pointA.position) ? pointB.position : pointA.position;
        }
    }
}

using UnityEngine;
using UnityEngine.UI; // for UI
using TMPro; // if using TextMeshPro

public class MoveToShip : MonoBehaviour
{
    public Transform ship; // Drag your ship here
    public float moveSpeed = 2f;
    public float triggerDistance = 5f;
    public float reachDistance = 0.5f; // How close is "reached"

    public GameObject winText; // Drag your UI Text here

    private bool hasReached = false;

    void Update()
    {
        float distance = Vector3.Distance(transform.position, ship.position);

        if (distance <= triggerDistance && !hasReached)
        {
            // Move treasure toward ship
            transform.position = Vector3.MoveTowards(transform.position, ship.position, moveSpeed * Time.deltaTime);

            // If very close, show win text
            if (distance <= reachDistance)
            {
                hasReached = true;
                winText.SetActive(true); // Show the text
            }
        }
    }
}

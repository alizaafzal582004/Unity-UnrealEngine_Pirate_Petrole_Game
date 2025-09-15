using UnityEngine;

public class CannonAttack : MonoBehaviour
{
    public Transform ship;                // Drag your ship here
    public GameObject cannonballPrefab;   // Drag cannonball prefab
    public Transform firePoint;           // Where cannonball spawns
    public float detectionRange = 30f;
    public float fireRate = 2f;
    public float cannonballSpeed = 20f;

    private float fireCooldown;

    void Update()
    {
        if (ship == null) return;

        float distance = Vector3.Distance(transform.position, ship.position);
        if (distance <= detectionRange)
        {
            Vector3 direction = (ship.position - transform.position).normalized;
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 2f);

            if (Time.time >= fireCooldown)
            {
                FireCannon();
                fireCooldown = Time.time + fireRate;
            }
        }
    }

    void FireCannon()
    {
        GameObject cannonball = Instantiate(cannonballPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = cannonball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.forward * cannonballSpeed;
        }
    }
}

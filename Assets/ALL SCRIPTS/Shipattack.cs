using UnityEngine;

public class ShipAttack : MonoBehaviour
{
    public GameObject cannonballPrefab;
    public Transform firePoint;  // The point from where the cannonball will be fired
    public float fireForce = 1000f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))  // Press Space to fire
        {
            FireCannon();
        }
    }

    void FireCannon()
    {
        Debug.Log("Firing cannonball!");  // Add this line
        GameObject cannonball = Instantiate(cannonballPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = cannonball.GetComponent<Rigidbody>();
        rb.AddForce(firePoint.forward * fireForce);
    }

}

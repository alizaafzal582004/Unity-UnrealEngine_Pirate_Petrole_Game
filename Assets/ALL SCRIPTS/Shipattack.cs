using UnityEngine;

public class ShipAttack : MonoBehaviour
{
    public GameObject cannonballPrefab;  // What to shoot
    public float fireForce = 500f;       // How fast it moves

    void Update()
    {
        // Press SPACE to attack
        if (Input.GetKeyDown(KeyCode.Space))
        {
            FireCannon();
        }
    }

    void FireCannon()
    {
        // Make a new cannonball at ship's position
        GameObject cannonball = Instantiate(cannonballPrefab, transform.position, transform.rotation);

        // Make it move forward
        Rigidbody rb = cannonball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(transform.forward * fireForce);
        }
    }
}

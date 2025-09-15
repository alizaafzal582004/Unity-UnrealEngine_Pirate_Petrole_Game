using UnityEngine;

public class CannonballHit : MonoBehaviour
{
    public GameObject explosionEffect; // Drag WFX_Nuke here in Inspector

    void Start()
    {
        Destroy(gameObject, 5f);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Hit: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("PETROL"))
        {
            // 💥 Spawn the explosion effect at the cannonball’s position
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }

            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}

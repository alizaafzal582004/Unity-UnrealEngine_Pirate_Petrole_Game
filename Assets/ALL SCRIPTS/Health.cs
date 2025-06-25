using UnityEngine;

public class IslandHealth : MonoBehaviour
{
    public int health = 100;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Cannonball"))
        {
            health -= 20;
            Destroy(collision.gameObject);

            if (health <= 0)
            {
                Destroy(gameObject);  // Island is destroyed
                Debug.Log("Island destroyed!");
            }
        }
    }
}

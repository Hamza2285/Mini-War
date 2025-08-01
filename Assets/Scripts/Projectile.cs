using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float lifeTime = 5f; // Auto destroy after 5 seconds

    void Start()
    {
        Destroy(gameObject, lifeTime); // Prevent leftover projectiles
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check if collided object is an enemy
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject); // Destroy enemy
            Destroy(gameObject); // Destroy projectile
        }
    }
}

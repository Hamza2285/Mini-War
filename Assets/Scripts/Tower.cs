using UnityEngine;

public class Tower : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float throwForce = 15f;
    public float detectionRange = 10f;
    public string enemyTag = "Enemy";

    public AudioSource audioSource;
    public AudioClip fireClip;  // Assign fire sound in Inspector

    private bool isLoaded = false;

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!isLoaded) return;

        // Find nearest enemy
        GameObject enemy = GameObject.FindWithTag(enemyTag);
        if (enemy != null)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance <= detectionRange)
            {
                Fire(enemy.transform);
                isLoaded = false;
            }
        }
    }

    public void Reload()
    {
        isLoaded = true;
        Debug.Log("Tower Reloaded!");
    }

    void Fire(Transform target)
    {
        GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        Rigidbody rb = proj.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            rb.AddForce(dir * throwForce, ForceMode.Impulse);

            // Play sound
            if (audioSource != null && fireClip != null)
            {
                audioSource.PlayOneShot(fireClip);
            }
            else
            {
                Debug.LogWarning("AudioSource or fireClip not set on Tower!");
            }
        }

        Debug.Log("Tower Fired!");
    }
}

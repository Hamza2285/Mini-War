using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform tower;
    public float speed = 4f;

    void Update()
    {
        if (tower == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            tower.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, tower.position) <= 1f)
        {
            Destroy(gameObject); // Enemy reached tower
        }
    }
}

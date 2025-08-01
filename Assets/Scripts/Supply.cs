using UnityEngine;

public class Supply : MonoBehaviour
{
    public Transform[] wayPoints;
    public float speed = 5f;
    public float reachDistance = 1f;

    private int currentWaypointIndex = 0;
    public Tower tower; // Reference to the Tower script
    public SupplySpawner spawner; // Reference to the SupplySpawner script

    void Update()
    {
        if (wayPoints == null || wayPoints.Length == 0) return;

        // Move toward current waypoint
        transform.position = Vector3.MoveTowards(
            transform.position,
            wayPoints[currentWaypointIndex].position,
            speed * Time.deltaTime
        );

        // Check if reached current waypoint
        if (Vector3.Distance(transform.position, wayPoints[currentWaypointIndex].position) <= reachDistance)
        {
            currentWaypointIndex++;

            // Reached last waypoint (tower)
            if (currentWaypointIndex >= wayPoints.Length)
            {
                tower.Reload(); // Reload tower ammo
                spawner.SpawnSupply(); // Spawn next supply
                Destroy(gameObject); // Destroy supply immediately
            }
        }
    }
}

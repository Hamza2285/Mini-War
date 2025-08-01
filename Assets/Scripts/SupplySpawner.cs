using UnityEngine;

public class SupplySpawner : MonoBehaviour
{
    public GameObject supplyPrefab;
    public Transform[] waypoints; // Waypoints for supply path
    public Tower tower;

    private GameObject currentSupply;

    void Start()
    {
        SpawnSupply();
    }

    public void SpawnSupply()
    {
        // Spawn at spawner position
        currentSupply = Instantiate(supplyPrefab, transform.position, Quaternion.identity);

        // Assign waypoints and tower to new supply
        Supply supplyScript = currentSupply.GetComponent<Supply>();
        if (supplyScript != null)
        {
            supplyScript.wayPoints = waypoints;
            supplyScript.tower = tower;
            supplyScript.spawner = this; // Pass spawner reference for callback
        }
    }
}

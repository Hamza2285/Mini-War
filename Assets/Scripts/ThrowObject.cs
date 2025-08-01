using UnityEngine;

public class ThrowObject : MonoBehaviour
{
    public GameObject objectToThrow;
    public float throwForce = 10f;

    public float detectionRange = 10f;
    private Transform enemy;

     void Update()
    {
        GameObject follower = GameObject.FindGameObjectWithTag("Follower");
        if(follower != null)
        {
            float distance = Vector3.Distance(transform.position, follower.transform.position);

            if(distance <= detectionRange)
            {
                enemy = follower.transform;
                Throw();
            }
        }

    }



    public void Throw()
    {
        if (enemy == null) return;

        GameObject obj = Instantiate(objectToThrow, transform.position, transform.rotation);

        Rigidbody rb = obj.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 direction = (enemy.position - transform.position).normalized;
            rb.AddForce(transform.forward * throwForce, ForceMode.Impulse);
        }
        else
        {
            Debug.LogWarning("Rigidbody not found on the thrown object.");
        }

       
    }
}

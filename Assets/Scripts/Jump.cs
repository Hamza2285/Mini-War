using UnityEngine;

public class Jump : MonoBehaviour {

    public float jumpHeight = 2f; // Height of the jump
    public Rigidbody rb; // Rigidbody component for physics interactions

    bool isGrounded = true; // Check if the player is on the ground
   
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the player has landed on the ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}


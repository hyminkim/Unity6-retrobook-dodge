using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f; // Speed of the bullet
    public float destroyTime = 3f; // Time after which the bullet will be destroyed
    public Rigidbody bulletRigidbody; // Reference to the Rigidbody component

    void Start()
    {
        bulletRigidbody = GetComponent<Rigidbody>();
        
        bulletRigidbody.linearVelocity = transform.forward * speed; 
        // Set the bullet's velocity in the direction it's facing
        
        Destroy(gameObject, destroyTime); 
        // Destroy the bullet after the specified time to prevent it from existing indefinitely
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            if(other.gameObject.TryGetComponent<PlayerController>(out var PC))
                PC.Die(); // Call the Die if collide with the player
    }
    
}

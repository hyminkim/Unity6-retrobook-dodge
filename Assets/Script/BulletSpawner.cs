using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public float spawnIntervalMin = 1f; // Minmum Time interval between bullet spawns
    public float spawnIntervalMax = 2f; // Maximum time interval between bullet spawns
    public GameObject bulletPrefab; // Prefab of the bullet to spawn
    private Transform target; // Reference to the player's transform
    private float spawnInterval; // Real time interval for the next bullet spawn
    private float timeAfterSpawn; // Timer since the last bullet spawn

    void Start()
    {
        timeAfterSpawn = 0f; // Initialize the timer
        spawnInterval = Random.Range(spawnIntervalMin, spawnIntervalMax); // Set the initial spawn interval
        target = FindFirstObjectByType<PlayerController>().transform; // Find the player's transform in the scene
    }
    // Update is called once per frame
    void Update()
    {   
        timeAfterSpawn += Time.deltaTime; // Increment the timer by the time since the last frame

        if (timeAfterSpawn >= spawnInterval)
        {
            GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
            bullet.transform.LookAt(target); // Make the bullet point towards the player
            timeAfterSpawn = 0f; // Reset the timer
            spawnInterval = Random.Range(spawnIntervalMin, spawnIntervalMax); // Set a new random spawn interval
        }
    }
}

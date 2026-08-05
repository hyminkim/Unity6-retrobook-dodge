using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Rotator : MonoBehaviour
{
    public float rotationSpeed = 60f; // Speed of rotation in degrees per second

    void Update()
    {
        // Rotate the object around its Y-axis at the specified speed
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }
    
}

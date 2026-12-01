using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0, 100f, 0); // Y-axis par ghoomega

    void Update()
    {
        // Har frame par smoothly rotate hoga
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
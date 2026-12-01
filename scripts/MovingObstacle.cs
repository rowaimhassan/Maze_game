using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public Vector3 moveDirection = new Vector3(1, 0, 0); // X=1 (Left-Right), Y=1 (Up-Down), Z=1 (Forward-Back)
    public float distance = 3f; // Kitna door jaye
    public float speed = 2f;    // Kitni tez chalay

    private Vector3 startPos;

    void Start()
    {
        // Starting position save kar li
        startPos = transform.position;
    }

    void Update()
{
    if (distance <= 0f) return;

    float movement = Mathf.PingPong(Time.time * speed, distance);
    transform.position = startPos + (moveDirection.normalized * movement);
}
}
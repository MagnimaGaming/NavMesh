using UnityEngine;

public class MoveLoop : MonoBehaviour
{
    public float dist = 5f;        // distance to move
    public float speed = 5f;       // movement speed
    public Vector3 direction = Vector3.forward;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
        direction.Normalize();
    }

    void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, dist);
        transform.position = startPos + (direction) * offset;
    }
}

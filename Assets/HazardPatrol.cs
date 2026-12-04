using UnityEngine;

public class HazardPatrol : MonoBehaviour
{
    [SerializeField] private float patrolSpeed = 4f;
    [SerializeField] private Vector2 pointA = new Vector2(-5f, 2.5f);
    [SerializeField] private Vector2 pointB = new Vector2(5f, 2.5f);

    private Vector2 currentTarget;

    void Start()
    {
        // Start at Point A and begin moving toward Point B
        transform.position = pointA;
        currentTarget = pointB;
    }

    void Update()
    {
        // Move smoothly toward currentTarget without overshooting
        float step = patrolSpeed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, currentTarget, step);

        // Swap target waypoint once the hazard reaches the current endpoint
        if (Vector2.Distance(transform.position, currentTarget) < 0.05f)
        {
            currentTarget = (currentTarget == pointB) ? pointA : pointB;
        }
    }
}
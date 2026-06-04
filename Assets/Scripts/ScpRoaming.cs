using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ScpRoaming : MonoBehaviour
{
    [Header("Налаштування Руху")]
    public float speed = 2f;
    public float roamRadius = 3f;
    public float waitTime = 1f;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private float waitTimer = 0f;
    private float walkTimeout = 0f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        startPosition = transform.position;
        PickNewWaypoint();
    }

    void FixedUpdate()
    {
        if (Vector2.Distance(rb.position, targetPosition) < 0.1f)
        {
            waitTimer -= Time.fixedDeltaTime;
            if (waitTimer < 0)
            {
                PickNewWaypoint();
            }
        }
        else
        {
            Vector2 newPos = Vector2.MoveTowards(rb.position, targetPosition, speed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);

            walkTimeout -= Time.fixedDeltaTime;
            if (walkTimeout < 0)
            {
                StopAndThink();
            }
        }
    }

    void PickNewWaypoint()
    {
        float randomX = Random.Range(-roamRadius, roamRadius);
        float randomY = Random.Range(-roamRadius, roamRadius);
        targetPosition = startPosition + new Vector3(randomX, randomY, 0);

        waitTimer = Random.Range(1f, waitTime);
        walkTimeout = 3f;
    }
    void StopAndThink()
    {
        targetPosition = rb.position;
        waitTimer = 0.5f;
    }
}
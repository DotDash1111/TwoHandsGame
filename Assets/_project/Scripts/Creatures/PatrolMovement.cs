using UnityEngine;

public class PatrolMovement : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float moveSpeed = 2f;
    public float patrolRadius = 5f;
    public float waitTime = 2f;

    Vector3 targetPosition;
    float waitTimer;
    bool isWaiting;

    void Start()
    {
        SetNewTarget();
    }

    void Update()
    {
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                SetNewTarget();
                isWaiting = false;
            }
            return;
        }

        MoveToTarget();
    }

    void MoveToTarget()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            isWaiting = true;
            waitTimer = waitTime;
        }
    }

    void SetNewTarget()
    {
        Vector2 randomPoint = Random.insideUnitCircle * patrolRadius;
        targetPosition = new Vector3(
            transform.position.x + randomPoint.x,
            transform.position.y,
            transform.position.z + randomPoint.y
        );
    }

}

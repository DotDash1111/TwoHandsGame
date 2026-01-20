using UnityEngine;

public class BillBoardScript : MonoBehaviour
{
    [Header("References")]
    private Transform targetCamera;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private bool rotationYOnly = false;

    [Header("Delay Settings")]
    [SerializeField] private float lookAtCameraDelay = 0.5f;

    private Vector3 lastMovementDirection;
    private float delayTimer;
    private bool isMoving;

    void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main.transform;
    }

    void Update()
    {
        DetectMovement();

        if (isMoving)
        {
            // Enquanto está se movendo, olha para a direção do movimento
            RotateTowards(lastMovementDirection);
            delayTimer = lookAtCameraDelay; // reseta o delay
        }
        else
        {
            // Conta o tempo parado
            if (delayTimer > 0f)
            {
                delayTimer -= Time.deltaTime;
            }
            else
            {
                // Depois do delay, olha para a câmera
                Vector3 camDir = targetCamera.position - transform.position;
                if (rotationYOnly)
                {
                    camDir.y = 0f;
                }

                RotateTowards(camDir);
            }
        }
    }

    void DetectMovement()
    {
        // Aqui você define o que é "movimento"
        // Exemplo: Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null && rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            lastMovementDirection = rb.linearVelocity;
            lastMovementDirection.y = 0f;
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }
    }

    void RotateTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}

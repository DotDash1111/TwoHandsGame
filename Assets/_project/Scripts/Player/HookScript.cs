using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public class HookScript : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float maxFlyTime = 1.5f;
    public float returnDistance = 0.5f;

    private Fishing owner;
    private Transform creatureContainer;

    private bool hooked;
    private bool returning;

    private float flyTimer;
    private Vector3 moveDirection;

    private Transform player;
    private Transform hookedCreature;

    private LineRenderer line;

    public void Init(Fishing owner, Transform creatureContainer)
    {
        this.owner = owner;
        this.creatureContainer = creatureContainer;
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        flyTimer = maxFlyTime;

        line = GetComponent<LineRenderer>();
        line.positionCount = 2;

        moveDirection = transform.forward;

        if (Camera.main == null || Mouse.current == null)
            return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mouseScreenPos);

        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPos = ray.GetPoint(distance);
            moveDirection = mouseWorldPos - transform.position;
            moveDirection.y = 0f;

            if (moveDirection.sqrMagnitude < 0.001f)
                moveDirection = transform.forward;

            moveDirection.Normalize();
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }
    }

    void Update()
    {
        UpdateLine();

        if (!returning)
        {
            transform.position += moveDirection * speed * Time.deltaTime;

            flyTimer -= Time.deltaTime;
            if (flyTimer <= 0f)
                returning = true;
        }
        else
        {
            Vector3 dirToPlayer = player.position - transform.position;

            transform.position += dirToPlayer.normalized * speed * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(dirToPlayer);

            if (dirToPlayer.magnitude <= returnDistance)
            {
                HandleCreatureDelivery();
                owner.ReturnHook();
                Destroy(gameObject);
            }
        }
    }

    void UpdateLine()
    {
        if (line == null || player == null) return;

        line.SetPosition(0, player.position);
        line.SetPosition(1, transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (hooked) return;
        if (!other.CompareTag("Creature")) return;

        // 🚫 limite atingido → ignora a creature
        if (!owner.CanCatchCreature())
            return;

        hooked = true;
        returning = true;
        hookedCreature = other.transform;

        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        var patrol = other.GetComponent<PatrolMovement>();
        if (patrol != null)
            patrol.enabled = false;

        var EnemyAttack = other.GetComponent<EnemyAttack>();
        if (EnemyAttack != null)
            EnemyAttack.enabled = false;

        Collider col = other.GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        hookedCreature.SetParent(transform, true);
        hookedCreature.localPosition = Vector3.zero;
        hookedCreature.localRotation = Quaternion.identity;
    }

    void HandleCreatureDelivery()
    {
        if (hookedCreature == null || creatureContainer == null)
            return;

        hookedCreature.SetParent(creatureContainer, true);
        hookedCreature.localPosition = Vector3.zero;
        hookedCreature.localRotation = Quaternion.identity;

        Collider col = hookedCreature.GetComponent<Collider>();
        if (col != null)
            col.enabled = true;

        Rigidbody rb = hookedCreature.GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;

        // 🔹 registra a captura
        owner.RegisterCreature();
    }
}

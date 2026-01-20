using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CharacterAnimation : MonoBehaviour
{
    Animator animator;
    public CharacterMovement movement;
    public Fishing fishing;

    static readonly int SpeedHash = Animator.StringToHash("Speed");
    static readonly int GroundedHash = Animator.StringToHash("Grounded");
    static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");
    static readonly int RunningHash = Animator.StringToHash("Running");
    static readonly int FishingHash = Animator.StringToHash("Fishing");

    void Awake()
    {
        animator = GetComponent<Animator>();

        if (movement == null || fishing == null)
        {
            Debug.LogError("[CharacterAnimation] Missing references.", this);
            enabled = false;
        }
    }

    void Update()
    {
        Vector3 vel = movement.Velocity;
        float horizontalSpeed = new Vector3(vel.x, 0, vel.z).magnitude;

        float normalizedSpeed = movement.runSpeed > 0
            ? horizontalSpeed / movement.runSpeed
            : 0f;

        animator.SetFloat(SpeedHash, Mathf.Clamp01(normalizedSpeed));
        animator.SetBool(GroundedHash, movement.IsGrounded);
        animator.SetFloat(VerticalVelocityHash, movement.VerticalVelocity);
        animator.SetBool(RunningHash, movement.IsRunning);

        if (fishing.ShotThisFrame)
        {
            animator.SetTrigger(FishingHash);
        }
    }
}

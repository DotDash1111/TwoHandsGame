using UnityEngine;
using UnityEngine.InputSystem;

public class FishCutScene : MonoBehaviour
{
    public CharacterMovement playerMovement;
    public Transform playerTransform;

    public CharacterMovement boatMovement;
    public TeleporteToBoat teleporteToBoat;
    public Fishing fishing;

    public bool IsOnBoat { get; private set; } = true;

    void Start()
    {
        EnterBoat();
    }

    void Update()
    {
        // F → sair do barco
        if (IsOnBoat && Keyboard.current.fKey.wasPressedThisFrame)
        {
            LeaveBoat();
        }
    }

    void LeaveBoat()
    {
        IsOnBoat = false;

        // solta do barco
        playerTransform.SetParent(null, true);

        // troca controle
        boatMovement.AllowMovement = false;
        playerMovement.AllowMovement = true;
        playerMovement.allowJump = true;
        playerMovement.gravity = -9.3f;

        teleporteToBoat.enabled = true;
    }

    public void EnterBoat()
    {
        IsOnBoat = true;


        playerMovement.AllowMovement = false;
        playerMovement.allowJump = false;
        playerMovement.gravity = 0f;

        boatMovement.AllowMovement = true;
    }
}

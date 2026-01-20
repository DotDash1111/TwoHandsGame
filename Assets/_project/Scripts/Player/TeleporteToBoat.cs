using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TeleporteToBoat : MonoBehaviour
{
    public Transform seatPoint;
    public Transform pointToCreatures;
    public Transform player;

    public FishCutScene cutScene;
    public CharacterMovement boatMovement;
    public CharacterMovement playerMovement;

    public Transform creatureContainer;


    public Fishing fishing;

    void Start()
    {
        enabled = false;
    }

    void Update()
    {
        // F → voltar pro barco
        if (!cutScene.IsOnBoat && Keyboard.current.fKey.wasPressedThisFrame)
        {
            TeleportBackToBoat();
        }

    }

    void TeleportBackToBoat()
    {
        player.SetParent(seatPoint, false);
        player.localPosition = Vector3.zero;
        player.localRotation = Quaternion.identity;
        player.localScale = Vector3.one;

        // estados
        playerMovement.AllowMovement = false;
        playerMovement.allowJump = false;
        playerMovement.gravity = 0f;
        boatMovement.AllowMovement = true;


        cutScene.EnterBoat();

        enabled = false;
    }
}

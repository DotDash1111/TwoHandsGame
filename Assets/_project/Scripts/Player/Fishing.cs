using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Fishing : MonoBehaviour
{
    [Header("Hook")]
    public GameObject Hook;
    public Transform pointToInstantiateHook;

    [Header("Containers")]
    public Transform creatureContainer; // criaturas no player

    [Header("Boat Slots")]
    public Transform[] boatSlots; // tamanho 3

    public FishCutScene cutScene;

    [Header("Limits")]
    public int maxCreatures = 3;

    public bool ShotThisFrame { get; private set; }

    private int currentHooks = 1;
    private int playerCreatures = 0;

    void Update()
    {
        ShotThisFrame = false;

        // ================================
        // PESCA (FORA DO BARCO)
        // ================================
        if (!cutScene.IsOnBoat)
        {
            if (Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame &&
                currentHooks > 0 &&
                CanCatchCreature())
            {
                GameObject hookObj = Instantiate(
                    Hook,
                    pointToInstantiateHook.position,
                    pointToInstantiateHook.rotation
                );

                HookScript hook = hookObj.GetComponent<HookScript>();
                hook.Init(this, creatureContainer);

                currentHooks--;
                ShotThisFrame = true;
            }
        }

        // ================================
        // COLOCAR NO BARCO
        // ================================
        if (cutScene.IsOnBoat && Keyboard.current.rKey.wasPressedThisFrame)
        {
            List<Transform> creatures = new List<Transform>();

            for (int i = 0; i < creatureContainer.childCount; i++)
            {
                Transform child = creatureContainer.GetChild(i);
                if (child.CompareTag("Creature"))
                    creatures.Add(child);
            }

            foreach (Transform creature in creatures)
            {
                Transform freeSlot = GetFreeBoatSlot();
                if (freeSlot == null)
                    break;

                // 🔑 AQUI ESTÁ A CORREÇÃO
                creature.SetParent(freeSlot, true);

                FollowTransform follow = creature.GetComponent<FollowTransform>();
                if (follow == null)
                    follow = creature.gameObject.AddComponent<FollowTransform>();

                follow.target = freeSlot;

                creature.rotation = freeSlot.rotation;

                playerCreatures--;
            }

            playerCreatures = Mathf.Clamp(playerCreatures, 0, maxCreatures);
        }
    }

    // ================================
    // BOAT SLOT LOGIC
    // ================================
    Transform GetFreeBoatSlot()
    {
        foreach (Transform slot in boatSlots)
        {
            if (slot.childCount == 0)
                return slot;
        }
        return null;
    }

    // ================================
    // HOOK
    // ================================
    public void ReturnHook()
    {
        currentHooks = Mathf.Clamp(currentHooks + 1, 0, 1);
    }

    // ================================
    // CREATURE CONTROL (PLAYER)
    // ================================
    public bool CanCatchCreature()
    {
        return playerCreatures < maxCreatures;
    }

    public void RegisterCreature()
    {
        playerCreatures = Mathf.Clamp(playerCreatures + 1, 0, maxCreatures);
    }
}

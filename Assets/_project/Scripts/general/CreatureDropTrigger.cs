using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class CreatureDropTrigger : MonoBehaviour
{
    public Fishing fishing;          // referência ao Fishing
    public Transform dropPoint;       // empty destino das creatures
    public float spreadRadius = 0.5f; // espalhar um pouco

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        List<Transform> creatures = new List<Transform>();

        // ================================
        // CREATURES NO PLAYER
        // ================================
        for (int i = 0; i < fishing.creatureContainer.childCount; i++)
        {
            Transform child = fishing.creatureContainer.GetChild(i);
            if (child.CompareTag("Creature"))
                creatures.Add(child);
        }

        // ================================
        // CREATURES NO BARCO
        // ================================
        foreach (Transform slot in fishing.boatSlots)
        {
            if (slot.childCount > 0)
            {
                Transform creature = slot.GetChild(0);
                if (creature.CompareTag("Creature"))
                    creatures.Add(creature);
            }
        }

        // ================================
        // SOLTAR TODAS
        // ================================
        foreach (Transform creature in creatures)
        {
            FollowTransform follow = creature.GetComponent<FollowTransform>();
            if (follow != null)
                follow.enabled = false;

            creature.SetParent(null);

            StartCoroutine(TeleportCreature(creature));
        }



        Debug.Log($"Soltou {creatures.Count} creatures");
    }

    IEnumerator TeleportCreature(Transform creature)
    {
        Rigidbody rb = creature.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // espera sair do frame de física
        yield return new WaitForFixedUpdate();

        Vector3 offset = Random.insideUnitSphere * spreadRadius;
        offset.y = 0f;

        creature.position = dropPoint.position + offset;
        creature.rotation = Quaternion.identity;

        yield return null; // 1 frame visual

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.WakeUp();
        }

        PatrolMovement patrol = creature.GetComponent<PatrolMovement>();
        if (patrol != null)
            patrol.enabled = true;
    }

}

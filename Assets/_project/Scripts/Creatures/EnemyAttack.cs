using System.Collections;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public float TimeToAttack = 0.5f;
    public Transform Player;
    public GameObject EnemyBullet;
    private float distanceToPlayer;
    public float attackRange = 10f;
    private bool CanAttack = true;

    void Update()
    {
        distanceToPlayer = Vector3.Distance(transform.position, Player.transform.position);

        if (distanceToPlayer <= attackRange)
        {
            if (CanAttack)
            {
                StartCoroutine(AttackCooldown());
            }
            
        }
    }

    IEnumerator AttackCooldown()
    {
        CanAttack = false;
        Instantiate(EnemyBullet, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(TimeToAttack);
        CanAttack = true;
    }
}

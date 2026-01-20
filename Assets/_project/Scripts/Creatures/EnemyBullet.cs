using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private Transform Player;
    public float Speed;
    public int damage = 1;

    private Vector3 moveDirection;
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player").transform;
        moveDirection = Player.transform.position - transform.position;

        transform.rotation = Quaternion.LookRotation(moveDirection);
    }

    void Update()
    {
        transform.position += /*moveDirection.normalized*/ transform.forward * Speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerLifeController.Instance.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}

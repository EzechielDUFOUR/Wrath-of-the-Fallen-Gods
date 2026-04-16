using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{

    private Rigidbody rb;
    private Vector3 target, direction;
    public Transform player;
    public EnemyData enemyType;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        target = player.position;
        // L'ennemi conserve sa position en y
        Vector3 targetPosition = new Vector3(target.x, transform.position.y, target.z);

        direction = (target - transform.position).normalized;
        rb.linearVelocity = new Vector3(direction.x * enemyType.enemyVelocity, rb.linearVelocity.y, direction.z * enemyType.enemyVelocity);
        transform.LookAt(targetPosition);
    }
}

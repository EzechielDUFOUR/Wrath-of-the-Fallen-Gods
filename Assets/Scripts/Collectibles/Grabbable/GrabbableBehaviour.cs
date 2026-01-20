using UnityEngine;

public class GrabbableBehaviour : MonoBehaviour
{
    private Transform target;
    private float speed;
    private float playerMoveSpeed;

    [SerializeField] private float maxSpeed;
    [SerializeField] private float acceleration = 20f;

    public void StartAttract(Transform player)
    {
        target = player;
        playerMoveSpeed = PlayerData.Instance.moveSpeed;
        maxSpeed = 1.5f * playerMoveSpeed;
    }

    void Update()
    {
        if (target == null)
            return;

        Vector3 dir = target.position - transform.position;
        float distance = dir.magnitude;

        speed = Mathf.MoveTowards(speed, maxSpeed, acceleration * Time.deltaTime);
        transform.position += dir.normalized * speed * Time.deltaTime;
    }

    public void ResetOrb()
    {
        target = null;
        speed = 0f;
    }
    
}

using Mono.Cecil;
using UnityEngine;

public class GrabbableBehaviour : MonoBehaviour
{
    private Transform target;
    private float speed;

    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float acceleration = 20f;

    public void StartAttract(Transform player)
    {
        target = player;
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

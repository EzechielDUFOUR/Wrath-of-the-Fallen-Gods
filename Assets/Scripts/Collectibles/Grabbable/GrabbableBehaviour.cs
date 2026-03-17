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
        playerMoveSpeed = PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed;
        maxSpeed = 3f * playerMoveSpeed;
    }

    void Update()
    {
        if (target == null)
            return;

        Vector3 dir = target.position + Vector3.up - transform.position; // le vector3.up permet de viser le centre du perso (sa taille est de 2)

        speed = Mathf.MoveTowards(speed, maxSpeed, acceleration * Time.deltaTime);
        transform.position += dir.normalized * speed * Time.deltaTime;
    }

    public void ResetOrb()
    {
        target = null;
        speed = 0f;
    }
}

// L'item se rapproche du player quand la fonction est trigger par attractItem.cs (attachée au player)

using UnityEngine;
using System.Collections;

public class BloodSpearScript : MonoBehaviour
{
    private float spearSpeed = 20f;
    private float damage = 10f;
    private float radius = 1f;
    private Vector3 targetPosition;
    private Transform attacker;
    private GameObject rangeIndicator;

    public void Launch(Vector3 target, float speed, float dmg, float rad, Transform attackerTransform, GameObject rangeGo)
    {
        targetPosition = target;
        spearSpeed = speed;
        damage = dmg;
        radius = rad;
        attacker = attackerTransform;
        rangeIndicator = rangeGo;

        // Detach from parent immediately so boss rotations won't affect spear during flight
        if (transform.parent != null)
            transform.SetParent(null);

        // Ensure spear faces target when launched
        Vector3 lookDir = (targetPosition - transform.position);
        if (lookDir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(lookDir.normalized);

        StartCoroutine(MoveToTarget());
    }

    private IEnumerator MoveToTarget()
    {
        Vector3 lookDir = (targetPosition - transform.position);
        if (lookDir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(lookDir);

        while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
        {
            Vector3 dir = (targetPosition - transform.position).normalized;
            transform.position += dir * spearSpeed * Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;

        var player = GameManager.Instance.player;
        if (player != null)
        {
            Vector3 pos = player.transform.position;
            if (Vector3.Distance(pos, transform.position) <= radius)
            {
                if (PlayerHealth.Instance != null)
                    PlayerHealth.Instance.TakeDamage(damage, attacker);
            }
        }

        if (rangeIndicator != null)
            Destroy(rangeIndicator, 0.5f);

        Destroy(gameObject, 2f);
        yield return null;
    }
}
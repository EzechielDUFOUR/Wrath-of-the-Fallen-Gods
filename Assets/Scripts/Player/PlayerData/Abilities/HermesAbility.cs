using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "HermesAbility", menuName = "Scriptable Objects/Abilities/HermesAbility")]
public class HermesAbility : DivinityAbility
{
    [SerializeField] private float dashForce;
    [SerializeField] private float duration;
    [SerializeField] private float trailLifetime;
    [SerializeField] private float meshRefreshRate = .1f;
    [SerializeField] private GameObject trailPrefab;
    [SerializeField] private Material mat;
    private Transform parent;
    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;
        if (player == null) yield break;
        var rb = player.GetComponent<Rigidbody>();

        var force = dashForce * PlayerData.Instance.coefMoveSpeed;

        Vector3 planarVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float eps = 0.15f;
        Vector3 dir;

        if (planarVel.sqrMagnitude < eps * eps)
        {
            Transform model = player.playerModel;

            Vector3 forward = (model != null) ? new Vector3(model.forward.x, 0f, model.forward.z) : new Vector3(player.transform.forward.x, 0f, player.transform.forward.z);
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward; 
            dir = forward.normalized;
        }
        else
        {
            dir = planarVel.normalized;
        }

        rb.AddForce(dir * force, ForceMode.Impulse);

        if (trailPrefab != null)
        {
            if (parent == null)
            {
                var container = new GameObject("Abilities");
                parent = container.transform;
            }
            var go = Object.Instantiate(trailPrefab, player.transform.position, Quaternion.identity, parent);
            var trail = go.GetComponent<HermesAbilityScript>();
            if (trail == null) trail = go.AddComponent<HermesAbilityScript>();
            trail.Initialize(player, duration, trailLifetime, meshRefreshRate, mat, parent);
        }

        yield return new WaitForSeconds(duration);
    }
}
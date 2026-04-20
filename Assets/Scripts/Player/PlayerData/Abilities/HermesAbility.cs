using UnityEngine;

[CreateAssetMenu(fileName = "HermesAbility", menuName = "Scriptable Objects/Abilities/HermesAbility")]
public class HermesAbility : DivinityAbility
{
    [SerializeField] private float dashForce;

    public override void UseAbility()
    {
        PlayerSetup player = GameManager.Instance.player;
        var rb = player.GetComponent<Rigidbody>();

        var force = dashForce * PlayerData.Instance.coefMoveSpeed;

        var dir = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).normalized;

        rb.AddForce(dir * force, ForceMode.Impulse);
    }
}
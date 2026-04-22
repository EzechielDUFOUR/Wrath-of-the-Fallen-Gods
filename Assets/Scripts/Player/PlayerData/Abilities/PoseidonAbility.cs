using UnityEngine;

[CreateAssetMenu(fileName = "PoseidonAbility", menuName = "Scriptable Objects/Abilities/PoseidonAbility")]
public class PoseidonAbility : DivinityAbility
{
    [SerializeField] private GameObject abilityPrefab;
    [SerializeField] private Transform abilityParent;

    public override void UseAbility()
    {
        PlayerSetup player = GameManager.Instance.player;
        GameObject abilityGO = Instantiate(abilityPrefab, player.centerPoint.position, Quaternion.identity, abilityParent);

        // on lance le vfx, dans lequel on augmente petit à petit la size
        // puis on destroy une fois qu'on dépasse abilityDuration, toujours géré dans le vfx graph

    }
}
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "PoseidonAbility", menuName = "Scriptable Objects/Abilities/PoseidonAbility")]
public class PoseidonAbility : DivinityAbility
{
    [SerializeField] private GameObject abilityPrefab;
    [SerializeField] private Transform abilityParent;
    [SerializeField] private float abilityDuration = 5f;

    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;
        if (player == null || abilityPrefab == null) yield break;

        Vector3 spawnPos = player.centerPoint != null ? player.centerPoint.position : player.transform.position;
        GameObject abilityGO = Instantiate(abilityPrefab, spawnPos, Quaternion.identity, abilityParent);

        PoseidonAbilityScript script = abilityGO.GetComponent<PoseidonAbilityScript>();
        if (script != null)
        {
            script.Initialize(abilityDuration);
        }

        // on lance le vfx, dans lequel on augmente petit à petit la size
        // puis on destroy une fois qu'on dépasse abilityDuration, toujours géré dans le vfx graph

        yield return new WaitForSeconds(abilityDuration);
    }
}
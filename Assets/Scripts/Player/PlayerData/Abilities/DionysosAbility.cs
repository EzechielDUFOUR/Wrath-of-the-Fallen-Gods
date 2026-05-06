using UnityEngine;

[CreateAssetMenu(fileName = "DionysosAbility", menuName = "Scriptable Objects/Abilities/DionysosAbility")]
public class DionysosAbility : DivinityAbility
{
    [SerializeField] private float baseSize;
    [SerializeField] private GameObject prefab;
    [SerializeField] private float healPerSecond = 5f;
    [SerializeField] private float healDuration = 5f;

    public override void UseAbility()
    {
        PlayerSetup player = GameManager.Instance.player;
        if (player == null) return;

        Vector3 spawnPos = player.centerPoint != null ? player.centerPoint.position : player.transform.position;

        RaycastHit hit;
        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 5f))
        {
            spawnPos = hit.point + Vector3.up * 0.05f;
        }

        if (prefab != null)
        {
            GameObject go = Object.Instantiate(prefab, spawnPos, prefab.transform.rotation) as GameObject;
            if (go != null)
            {
                // Scale the prefab according to baseSize and player modifiers
                float scaleMultiplier = baseSize;
                if (PlayerData.Instance != null)
                    scaleMultiplier *= PlayerData.Instance.coefAttackRange;
                scaleMultiplier = Mathf.Max(0.01f, scaleMultiplier);
                go.transform.localScale = Vector3.one * scaleMultiplier;

                DionysosAbilityScript zone = go.GetComponent<DionysosAbilityScript>();
                if (zone == null) zone = go.AddComponent<DionysosAbilityScript>();
                zone.Initialize(healPerSecond, healDuration);
            }
        }
        else Debug.LogWarning("DionysosAbility: prefab is not assigned.");
    }
}
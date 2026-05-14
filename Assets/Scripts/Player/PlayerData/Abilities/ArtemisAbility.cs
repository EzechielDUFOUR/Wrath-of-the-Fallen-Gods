using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

[CreateAssetMenu(fileName = "ArtemisAbility", menuName = "Scriptable Objects/Abilities/ArtemisAbility")]
public class ArtemisAbility : DivinityAbility
{
    [SerializeField] private float baseSize;
    [SerializeField] private GameObject prefab;
    private Transform parent;

    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;
        if (player == null) yield break;

        Vector3 spawnPos = player.centerPoint != null ? player.centerPoint.position : player.transform.position;

        RaycastHit hit;
        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 5f))
        {
            spawnPos = hit.point + Vector3.up * 0.05f;
        }

        if (prefab != null)
        {
            if (parent == null)
            {
                var container = new GameObject("Abilities");
                parent = container.transform;
            }
            GameObject go = Object.Instantiate(prefab, spawnPos, prefab.transform.rotation, parent) as GameObject;
            if (go != null)
            {
                float scaleMultiplier = baseSize;
                if (PlayerData.Instance != null)
                    scaleMultiplier *= PlayerData.Instance.coefAttackRange;
                scaleMultiplier = Mathf.Max(0.01f, scaleMultiplier);
                
                VisualEffect vfx = go.GetComponent<VisualEffect>();
                if (vfx != null)
                {
                    vfx.SetFloat("Size", scaleMultiplier); 
                }

                var col = go.GetComponent<SphereCollider>();
                if (col != null)
                {
                    col.radius = scaleMultiplier / 2;
                }

                ArtemisAbilityScript zone = go.GetComponent<ArtemisAbilityScript>();
                if (zone == null) zone = go.AddComponent<ArtemisAbilityScript>();
                zone.Initialize(duration / PlayerData.Instance.coefDuration);

                while (zone != null && !zone.completed)
                    yield return null;
            }
        }
        else Debug.LogWarning("ArtemisAbility: prefab is not assigned.");

        yield break;
    }
}
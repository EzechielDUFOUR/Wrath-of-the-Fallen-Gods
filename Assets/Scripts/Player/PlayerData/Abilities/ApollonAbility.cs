using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

[CreateAssetMenu(fileName = "ApollonAbility", menuName = "Scriptable Objects/Abilities/ApollonAbility")]
public class ApollonAbility : DivinityAbility
{
    [SerializeField] private float baseSize;
    [SerializeField] private GameObject prefab;
    private Transform parent;

    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;
        if (player == null) yield break;

        Camera cam = Camera.main;

        Vector3 spawnPos = player.centerPoint != null ? player.centerPoint.position : player.transform.position;

        if (prefab != null)
        {
            if (parent == null)
            {
                var container = new GameObject("Abilities");
                parent = container.transform;
            }

            // If an existing instance exists under the parent, remove its effect first
            Transform existing = null;
            for (int i = 0; i < parent.childCount; i++)
            {
                var t = parent.GetChild(i);
                if (t.name.StartsWith(prefab.name))
                {
                    existing = t;
                    break;
                }
            }

            if (existing != null)
            {
                var existingScript = existing.GetComponent<ApollonAbilityScript>();
                if (existingScript != null)
                    existingScript.RemoveLuckOffset();
                Object.Destroy(existing.gameObject);
            }

            GameObject go = Object.Instantiate(prefab, spawnPos, Quaternion.LookRotation(new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z)), parent) as GameObject;
            if (go != null)
            {
                float scaleMultiplier = baseSize;
                if (PlayerData.Instance != null)
                    scaleMultiplier *= PlayerData.Instance.coefAttackRange;
                scaleMultiplier = Mathf.Max(0.01f, scaleMultiplier);

                Transform hitbox = go.transform.Find("Hitbox"); 
                if (hitbox != null)
                {
                    hitbox.localScale *= scaleMultiplier;
                }

                VisualEffect vfx = go.GetComponentInChildren<VisualEffect>();
                if (vfx != null)
                {
                    vfx.SetFloat("Range", scaleMultiplier); 
                }

                ApollonAbilityScript apScript = go.GetComponent<ApollonAbilityScript>();
                if (apScript == null) apScript = go.AddComponent<ApollonAbilityScript>();

                
                yield return new WaitForSeconds(duration / PlayerData.Instance.coefDuration);
                apScript.ApplyLuckMultiplier(); 
            }
        }
        else
        {
            Debug.LogWarning("ApollonAbility: prefab is null");
        }
    }
}
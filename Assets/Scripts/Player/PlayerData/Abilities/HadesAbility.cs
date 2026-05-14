using UnityEngine;
using System.Collections;
using UnityEngine.VFX;

[CreateAssetMenu(fileName = "HadesAbility", menuName = "Scriptable Objects/Abilities/HadesAbility")]
public class HadesAbility : DivinityAbility
{
    [SerializeField] private float soulLifetime;
    [SerializeField] private VisualEffect soulVFX;
    [SerializeField] private GameObject hadesHorns;
    private Transform parent;
    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        ClearSouls();

        PlayerSetup player = GameManager.Instance.player;
        if (hadesHorns != null && player != null)
        {
            Transform hornsAnchor = player.playerModel.transform.Find("Armature/mixamorig:Hips/mixamorig:Spine/mixamorig:Spine1/mixamorig:Spine2/mixamorig:Neck/mixamorig:Head/hornsAnchor");
            if (hornsAnchor == null) hornsAnchor = player.centerPoint != null ? player.centerPoint : player.transform;
            Vector3 worldPos = hornsAnchor.position;

            
            GameObject horns = Instantiate(hadesHorns, hornsAnchor);
            
            horns.transform.localRotation = Quaternion.identity;

            Destroy(horns, duration * PlayerData.Instance.coefDuration);
        }

        yield return new WaitForSeconds(duration * PlayerData.Instance.coefDuration);

        ClearSouls();
    }

    private class SoulRecord { public GameObject go; public float spawnTime; }
    private readonly System.Collections.Generic.List<SoulRecord> souls = new System.Collections.Generic.List<SoulRecord>();

    private void ClearSouls()
    {
        for (int i = 0; i < souls.Count; i++)
        {
            if (souls[i].go != null)
            {
                Destroy(souls[i].go);
            }
        }

        souls.Clear();
    }

    public void SpawnSoulAt(Vector3 worldPos)
    {
        PlayerSetup player = GameManager.Instance.player;
        if (soulVFX == null || player == null) return;

        Transform soulAnchor = player.transform.Find("soulAnchor");
        if (soulAnchor == null) soulAnchor = player.centerPoint != null ? player.centerPoint : player.transform;

        VisualEffect soulVfxInstance = Instantiate(soulVFX, player.playerModel.transform);
        soulVfxInstance.transform.localPosition = player.transform.InverseTransformPoint(worldPos);
        soulVfxInstance.transform.localRotation = Quaternion.identity;

        VisualEffect vfx = soulVfxInstance.GetComponent<VisualEffect>();
        if (vfx != null)
        {
            vfx.SetFloat("Duration", soulLifetime);
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant VisualEffect !");
        }

        souls.Add(new SoulRecord { go = soulVfxInstance.gameObject, spawnTime = Time.time });

        Destroy(soulVfxInstance.gameObject, soulLifetime);
    }

    public bool TryConsumeOldestSoul()
    {
        souls.RemoveAll(s => s.go == null);
        if (souls.Count == 0) return false;

        SoulRecord oldest = souls[0];
        for (int i = 1; i < souls.Count; i++)
        {
            if (souls[i].spawnTime < oldest.spawnTime) oldest = souls[i];
        }

        if (oldest.go != null)
        {
            Destroy(oldest.go);
        }

        souls.RemoveAll(s => s.go == null);
        return true;
    }

    private void OnEnable()
    {
        EnemyHealth.OnEnemyDied += HandleEnemyDied;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyDied -= HandleEnemyDied;
    }

    private void HandleEnemyDied()
    {
        PlayerSetup player = GameManager.Instance != null ? GameManager.Instance.player : null;
        if (player == null) return;

        AbilityHandler handler = player.GetComponent<AbilityHandler>();
        if (handler == null) return;

        if (!handler.IsAbilityActive(this)) return;

        Transform pAnchor = player.transform.Find("soulAnchor");
        if (pAnchor == null) pAnchor = player.centerPoint != null ? player.centerPoint : player.transform;

        SpawnSoulAt(pAnchor.position);
    }
}
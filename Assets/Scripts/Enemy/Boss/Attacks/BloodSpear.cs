using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "BloodSpear", menuName = "Scriptable Objects/Boss/BossAttacks/BloodSpear")]
public class BloodSpear : BossAttack
{
    [SerializeField] private GameObject bloodSpear;
    [SerializeField] private GameObject rangeAbility;
    private Transform parent;
    public override IEnumerator UseAttack(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;

        BossHealth bossHealth = runner != null ? runner.GetComponent<BossHealth>() : null;

        if (bloodSpear != null)
        {
            if (parent == null)
            {
                var container = new GameObject("BossAttacks");
                parent = container.transform;
            }

            Transform bloodSpearAnchor = runner.transform.Find("BloodSpearAnchor");
            if (bloodSpearAnchor == null) bloodSpearAnchor = runner.transform;

            // instantiate the spear as a child of the boss anchor so it follows boss rotations while charging
            var go = Object.Instantiate(bloodSpear, bloodSpearAnchor.position, bloodSpearAnchor.rotation, bloodSpearAnchor);
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            Material mat = renderer.materials[0];

            float currentProgression = .6f;
            
            GameObject rangeGo = null;
            Vector3 rangeTargetScale = new Vector3(radius, 0.05f, radius);
            if (rangeAbility != null)
            {
                rangeGo = Object.Instantiate(rangeAbility, player.transform.position, Quaternion.identity, player.playerModel);
                rangeGo.transform.localScale = Vector3.one * 0.01f;
            }

            float totalChargeTime = 1.6f;
            float chargeTimer = 0f;

            while (chargeTimer < totalChargeTime)
            {
                chargeTimer += Time.deltaTime;
                float t = Mathf.Clamp01(chargeTimer / totalChargeTime);
                
                // Calcule la progression de 0.6 à 1.0 sur la durée totale
                currentProgression = Mathf.Lerp(0.6f, 1.0f, t);
                mat.SetFloat("_Progression", currentProgression);

                Vector3 dir = player.transform.position - runner.transform.position;
                Vector3 dirSpear = player.transform.position - go.transform.position;
                if (dir.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(dir);
                    runner.transform.rotation = targetRot;
                    go.transform.rotation = Quaternion.LookRotation(dirSpear);
                }

                if (rangeGo != null)
                {
                    rangeGo.transform.localScale = Vector3.Lerp(Vector3.one * 0.01f, rangeTargetScale, t);
                    rangeGo.transform.position = player.transform.position;
                }

                // Si le boss meurt pendant la charge, nettoyer et sortir
                if (bossHealth != null && bossHealth.IsDead)
                {
                    if (rangeGo != null) Object.Destroy(rangeGo);
                    if (go != null) Object.Destroy(go);
                    yield break;
                }

                yield return null; 
            }

            if (rangeGo != null) rangeGo.transform.SetParent(null);

            if (bossHealth != null && bossHealth.IsDead)
            {
                if (rangeGo != null) Object.Destroy(rangeGo);
                if (go != null) Object.Destroy(go);
                yield break;
            }

            yield return new WaitForSeconds(.5f);

            var spear = go.GetComponent<BloodSpearScript>();
            if (spear == null) spear = go.AddComponent<BloodSpearScript>();

            Vector3 targetPos = rangeGo.transform.position;
            spear.Launch(targetPos, 150f, damage, radius, rangeGo.transform, rangeGo);
        }
        yield return null;
    }
}
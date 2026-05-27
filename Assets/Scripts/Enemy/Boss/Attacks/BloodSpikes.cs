using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "BloodSpikes", menuName = "Scriptable Objects/Boss/BossAttacks/BloodSpikes")]
public class BloodSpikes : BossAttack
{
    [SerializeField] private GameObject bloodSpikes;
    [SerializeField] private GameObject rangeAbility;
    private Transform parent;
    public override IEnumerator UseAttack(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;

        BossHealth bossHealth = runner != null ? runner.GetComponent<BossHealth>() : null;

        if (bloodSpikes != null)
        {
            if (parent == null)
            {
                var container = new GameObject("BossAttacks");
                parent = container.transform;
            }

            float currentProgression = 0f;
            
            GameObject rangeGo = null;
            Vector3 rangeTargetScale = new Vector3(radius, radius, radius);
            if (rangeAbility != null)
            {
                rangeGo = Object.Instantiate(rangeAbility, new Vector3 (player.transform.position.x, 0, player.transform.position.z), Quaternion.identity, parent);
                rangeGo.transform.localScale = Vector3.one * 0.01f;
            }

            float totalChargeTime = 1f;
            float chargeTimer = 0f;

            while (chargeTimer < totalChargeTime)
            {
                chargeTimer += Time.deltaTime;
                float t = Mathf.Clamp01(chargeTimer / totalChargeTime);
                
                currentProgression = Mathf.Lerp(0f, 1.0f, t);

                if (rangeGo != null)
                {
                    rangeGo.transform.localScale = Vector3.Lerp(Vector3.one * 0.01f, rangeTargetScale, t) * 5;
                }

                // Si le boss meurt pendant la charge, nettoyer et sortir
                if (bossHealth != null && bossHealth.IsDead)
                {
                    if (rangeGo != null) Object.Destroy(rangeGo);
                    yield break;
                }

                yield return null; 
            }

            if (bossHealth != null && bossHealth.IsDead)
            {
                if (rangeGo != null) Object.Destroy(rangeGo);
                yield break;
            }

            GameObject spikes = Object.Instantiate(bloodSpikes, rangeGo.transform.position, Quaternion.identity, parent);
            spikes.transform.localScale = rangeTargetScale;
            Destroy(rangeGo);

            if (player != null)
            {
                Vector3 pos = player.transform.position;
                if (Vector3.Distance(pos, spikes.transform.position) <= radius * 2.5)
                {
                    if (PlayerHealth.Instance != null)
                        PlayerHealth.Instance.TakeDamage(damage, spikes.transform);
                }
            }
            Destroy(spikes, .75f);
        }
        yield return null;
    }
}
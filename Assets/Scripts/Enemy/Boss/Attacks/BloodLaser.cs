using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "BloodLaser", menuName = "Scriptable Objects/Boss/BossAttacks/BloodLaser")]
public class BloodLaser : BossAttack
{
    [SerializeField] private GameObject bloodLaser;
    [SerializeField] private GameObject rangeAbility;
    [SerializeField] private float duration = 5f;
    [SerializeField] private float tickInterval = 0.5f;
    [SerializeField] private LayerMask blockingMask = ~0;
    
    private Transform parent;

    public override IEnumerator UseAttack(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;

        // Récupère l'état de vie du boss pour pouvoir annuler l'attaque si le boss meurt
        BossHealth bossHealth = runner != null ? runner.GetComponent<BossHealth>() : null;

        if (bloodLaser == null || player == null)
        {
            yield break;
        }

        if (parent == null)
        {
            var container = new GameObject("BossAttacks");
            parent = container.transform;
        }

        Transform bloodLaserAnchor = runner.transform.Find("BloodLaserAnchor");
        if (bloodLaserAnchor == null) bloodLaserAnchor = runner.transform;

        // --- 1. INDICATEUR DE PORTÉE ---
        GameObject rangeGo = null;
        if (rangeAbility != null)
        {
            Vector3 startGround = new Vector3(bloodLaserAnchor.position.x, 0f, bloodLaserAnchor.position.z);
            Vector3 targetGround = new Vector3(player.transform.position.x, 0f, player.transform.position.z);
            Vector3 dirGround = targetGround - startGround;
            float initialDist = dirGround.magnitude;
            
            dirGround = initialDist > 0.001f ? dirGround.normalized : bloodLaserAnchor.forward;

            rangeGo = Object.Instantiate(rangeAbility, startGround, Quaternion.LookRotation(dirGround), parent);
            rangeGo.transform.localScale = Vector3.one * 0.01f;
        }

        // --- 2. PHASE DE CHARGEMENT ---
        Quaternion aimRotation = bloodLaserAnchor.rotation;
        float totalChargeTime = 1.2f;
        float chargeTimer = 0f;
        
        while (chargeTimer < totalChargeTime)
        {
            chargeTimer += Time.deltaTime;
            float t = Mathf.Clamp01(chargeTimer / totalChargeTime);

            Vector3 dirToPlayer = player.transform.position - bloodLaserAnchor.position;
            if (dirToPlayer.sqrMagnitude > 0.0001f)
            {
                aimRotation = Quaternion.LookRotation(dirToPlayer);
            }

            if (rangeGo != null)
            {
                Vector3 startGround = new Vector3(bloodLaserAnchor.position.x, 0f, bloodLaserAnchor.position.z);
                Vector3 targetGround = new Vector3(player.transform.position.x, 0f, player.transform.position.z);
                Vector3 dg = targetGround - startGround;
                float dist = dg.magnitude;
                Vector3 dgn = dist > 0.001f ? dg.normalized : bloodLaserAnchor.forward;

                float currentLength = Mathf.Lerp(0.01f, Mathf.Max(dist, 0.1f), t);
                Vector3 mid = startGround + dgn * (currentLength * 0.5f);
                rangeGo.transform.position = mid + Vector3.up * 0.01f;
                rangeGo.transform.rotation = Quaternion.LookRotation(dgn);
                
                rangeGo.transform.localScale = new Vector3(2.5f, 0.25f, currentLength);
            }

            // Rotate le boss (yaw seulement) progressivement vers la direction visée
            float bossRotationSpeed = 360f / Mathf.Max(0.0001f, totalChargeTime);
            Quaternion targetBossRotation = Quaternion.Euler(0f, aimRotation.eulerAngles.y, 0f);
            runner.transform.rotation = Quaternion.RotateTowards(runner.transform.rotation, targetBossRotation, bossRotationSpeed * Time.deltaTime);

            // Si le boss est mort pendant la phase de charge, on nettoie et on sort
            if (bossHealth != null && bossHealth.IsDead)
            {
                if (rangeGo != null) Object.Destroy(rangeGo);
                yield break;
            }

            yield return null;
        }

        if (rangeGo != null)
        {
            Object.Destroy(rangeGo);
            yield return null; 
        }

        // --- 3. INSTANCIATION DU LASER ---
        GameObject laserGO = Object.Instantiate(bloodLaser, bloodLaserAnchor.position, aimRotation, bloodLaserAnchor);
        Transform laserTransform = laserGO.transform.Find("Laser");
        Transform impactTransform = laserGO.transform.Find("BloodLaserImpact");
        
        if (impactTransform != null) impactTransform.gameObject.SetActive(false);

        // CONFIGURATION INITIALE DU CYLINDRE
        float meshScaleZMultiplier = 1f;
        if (laserTransform != null)
        {
            MeshFilter mf = laserTransform.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                meshScaleZMultiplier = mf.sharedMesh.bounds.size.z;
            }
        }
        
        if (meshScaleZMultiplier < 0.001f) meshScaleZMultiplier = 1f;

        // --- 4. PHASE DE TIR ET RAYCAST ---
        float elapsed = 0f;
        float tickTimer = 0f;
        float maxRange = Mathf.Max(range, 50f);

        GameObject impactInstance = null;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            tickTimer += Time.deltaTime;

            // Si le boss est mort pendant le tir, on nettoie les effets et on quitte
            if (bossHealth != null && bossHealth.IsDead)
            {
                if (impactInstance != null)
                {
                    var ps = impactInstance.GetComponent<ParticleSystem>();
                    if (ps != null) ps.Stop();
                    Object.Destroy(impactInstance, 1.5f);
                }
                Object.Destroy(laserGO, 0.05f);
                yield break;
            }

            Vector3 start = bloodLaserAnchor.position;
            Vector3 toPlayer = player.centerPoint.position - start; 
            float distToPlayer = toPlayer.magnitude;
            Vector3 currentDir = distToPlayer > 0.0001f ? toPlayer.normalized : bloodLaserAnchor.forward;

            // Faire tourner le boss pour suivre la direction du laser (yaw seulement)
            Vector3 bossDir = new Vector3(currentDir.x, 0f, currentDir.z);
            if (bossDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetBossRot = Quaternion.LookRotation(bossDir);
                float fireRotationSpeed = 720f; // deg/s
                runner.transform.rotation = Quaternion.RotateTowards(runner.transform.rotation, targetBossRot, fireRotationSpeed * Time.deltaTime);
            }

            // Rotation globale du prefab vers la cible
            laserGO.transform.rotation = Quaternion.LookRotation(currentDir);
            laserGO.transform.position = start; 

            // Raycast pour trouver le point de collision réel
            RaycastHit[] hits = Physics.RaycastAll(start, currentDir, maxRange, blockingMask.value, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            Vector3 hitPoint = start + currentDir * maxRange; 
            bool hitPlayer = false;

            foreach (var h in hits)
            {
                if (h.collider == null) continue;
                if (h.collider.transform.IsChildOf(runner.transform) || h.collider.transform.IsChildOf(laserGO.transform)) continue; 
                if (impactInstance != null && h.collider.transform.IsChildOf(impactInstance.transform)) continue;

                hitPoint = h.point;
                if (h.collider.GetComponentInParent<PlayerHealth>() != null || h.collider.CompareTag("Player"))
                {
                    hitPlayer = true;
                }
                break; 
            }

            // Distance mathématique exacte calculée par le Raycast
            float actualLength = Vector3.Distance(start, hitPoint);

            // APPLICATION AU CYLINDRE SANS TOUCHER AU PIVOT
            if (laserTransform != null)
            {
                float meshLength = meshScaleZMultiplier;
                float parentScaleZ = laserTransform.parent != null ? laserTransform.parent.lossyScale.z : 1f;

                Vector3 currentScale = laserTransform.localScale;
                currentScale.z = actualLength / (meshLength * parentScaleZ);
                laserTransform.localScale = currentScale;
            }

            // Gestion de l'impact
            if (impactTransform != null)
            {
                if (impactInstance == null)
                {
                    Quaternion impactRotation = Quaternion.FromToRotation(Vector3.up, -currentDir);
                    impactInstance = Object.Instantiate(impactTransform.gameObject, hitPoint, impactRotation, parent);
                    impactInstance.SetActive(true);
                    var ps = impactInstance.GetComponent<ParticleSystem>();
                    if (ps != null) ps.Play();
                }
                else
                {
                    impactInstance.transform.position = hitPoint;
                    impactInstance.transform.rotation = Quaternion.FromToRotation(Vector3.up, -currentDir);
                }
            }

            // Dégâts
            if (hitPlayer && tickTimer >= tickInterval)
            {
                tickTimer = 0f;
                if (PlayerHealth.Instance != null)
                    PlayerHealth.Instance.TakeDamage(damage, laserGO.transform);
            }

            yield return null;
        }

        // --- 5. NETTOYAGE ---
        if (impactInstance != null) 
        {
            var ps = impactInstance.GetComponent<ParticleSystem>();
            if (ps != null) ps.Stop();
            Object.Destroy(impactInstance, 1.5f); 
        }
        
        Object.Destroy(laserGO, 0.05f);
    }
}
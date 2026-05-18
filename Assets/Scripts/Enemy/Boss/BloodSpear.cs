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

        if (bloodSpear != null)
        {
            if (parent == null)
            {
                var container = new GameObject("BossAttacks");
                parent = container.transform;
            }

            Transform bloodSpearAnchor = runner.transform.Find("Boss Model/BloodSpearAnchor");
            if (bloodSpearAnchor == null) bloodSpearAnchor = runner.transform;

            // instantiate the spear as a child of the boss anchor so it follows boss rotations while charging
            var go = Object.Instantiate(bloodSpear, bloodSpearAnchor.position, bloodSpearAnchor.rotation, bloodSpearAnchor);
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            Material mat = renderer.materials[0];

            float currentProgression = .6f;
            
            GameObject rangeGo = null;
            Vector3 rangeTargetScale = new Vector3(radius * 2f, 0.05f, radius * 2f);
            if (rangeAbility != null)
            {
                rangeGo = Object.Instantiate(rangeAbility, player.transform.position, Quaternion.identity, player.playerModel);
                rangeGo.transform.localScale = Vector3.one * 0.01f;
            }

            while (currentProgression < 1f)
            {
                float t = (currentProgression - 0.6f) / (1f - 0.6f);
                mat.SetFloat("_Progression", currentProgression);

                Vector3 dir = player.transform.position - runner.transform.position;
                if (dir.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(dir);
                    runner.transform.rotation = targetRot;
                }

                if (rangeGo != null)
                {
                    rangeGo.transform.localScale = Vector3.Lerp(Vector3.one * 0.01f, rangeTargetScale, Mathf.Clamp01(t));
                    rangeGo.transform.position = player.transform.position;
                }

                currentProgression += .01f;
                yield return new WaitForSeconds(.05f);
            }

            if (rangeGo != null)
            {
                rangeGo.transform.localScale = rangeTargetScale;
                rangeGo.transform.position = player.transform.position;
                rangeGo.transform.SetParent(null);
            }

            var spear = go.GetComponent<BloodSpearScript>();
            if (spear == null) spear = go.AddComponent<BloodSpearScript>();

            Vector3 targetPos = player.transform.position;
            spear.Launch(targetPos, 75f, damage, radius, runner.transform, rangeGo);
        }
        yield return null;
    }
}
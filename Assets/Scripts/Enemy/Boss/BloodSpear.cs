using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "BloodSpear", menuName = "Scriptable Objects/Boss/BossAttacks/BloodSpear")]
public class BloodSpear : BossAttack
{
    [SerializeField] private GameObject bloodSpear;
    private Transform parent;
    public override IEnumerator UseAttack(MonoBehaviour runner)
    {

        if (bloodSpear != null)
        {
            if (parent == null)
            {
                var container = new GameObject("BossAttacks");
                parent = container.transform;
            }
            var go = Object.Instantiate(bloodSpear, runner.transform.position, Quaternion.identity, parent);
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            Material mat = renderer.materials[0];

            float currentProgression = .6f;
            while (currentProgression < 1)
            {
                mat.SetFloat("Progression", currentProgression);
                currentProgression += .05f;
                yield return new WaitForSeconds(.1f);
            }

            //var spear = go.GetComponent<BloodSpearScript>();
            //if (spear == null) spear = go.AddComponent<BloodSpearScript>();
            //spear.Initialize();

            //while (spear);
        }
        yield return new WaitForSeconds(.5f);
    }
}
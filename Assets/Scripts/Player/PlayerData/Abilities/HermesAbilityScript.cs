using UnityEngine;
using System.Collections;

public class HermesAbilityScript : MonoBehaviour
{
    private float duration;
    private float trailLifetime;
    private float meshRefreshRate;
    private PlayerSetup target;
    private Material mat;
    private Transform parent;

    public void Initialize(PlayerSetup targetplayer, float duration, float lifetimeTrail, float refreshRate, Material mat_, Transform parent_)
    {
        target = targetplayer;
        trailLifetime = lifetimeTrail;
        meshRefreshRate = refreshRate;
        mat = mat_;
        parent = parent_;
        StopAllCoroutines();
        StartCoroutine(FollowAndDestroy(duration));
    }
    private IEnumerator FollowAndDestroy(float timeActive)
    {
        if (target != null) transform.position = target.transform.position;
        while (timeActive > 0)
        {
            timeActive -= meshRefreshRate;

            SkinnedMeshRenderer[] allMeshs = target.GetComponentsInChildren<SkinnedMeshRenderer>();

            foreach (SkinnedMeshRenderer smr in allMeshs)
            {
                GameObject gObj = new GameObject("Trail");
                gObj.transform.SetParent(parent);
                gObj.transform.SetPositionAndRotation(smr.transform.position, smr.transform.rotation);
                MeshRenderer mr = gObj.AddComponent<MeshRenderer>();
                MeshFilter mf = gObj.AddComponent<MeshFilter>();

                Mesh mesh = new Mesh();
                smr.BakeMesh(mesh);

                mf.mesh = mesh;
                mr.material = mat;
                
                StartCoroutine(AnimateMaterial(mr.material, 0, .06f, .05f));

                Destroy(gObj, trailLifetime);
            }

            yield return new WaitForSeconds(meshRefreshRate);
        }
        Destroy(gameObject);
    }

    private IEnumerator AnimateMaterial(Material mat, float goal, float rate, float refreshRate)
    {
        float valueToAnimate = mat.GetFloat("_Alpha");
        while (valueToAnimate > goal)
        {
            valueToAnimate -= rate;
            mat.SetFloat("_Alpha", valueToAnimate);
            yield return new WaitForSeconds(refreshRate);
        }
    }
}

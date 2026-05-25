using UnityEngine;
using System.Collections;
using UnityEngine.VFX;

[CreateAssetMenu(fileName = "AthenaAbility", menuName = "Scriptable Objects/Abilities/AthenaAbility")]
public class AthenaAbility : DivinityAbility
{
    [SerializeField] private GameObject spear;
    private Transform parent;
    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;
        if (spear == null || player == null) yield break;

        // Make player invulnerable while ability is active
        PlayerHealth ph = PlayerHealth.Instance;
        if (ph != null) ph.SetInvulnerable(true);

        Transform[] anchors = {
            player.playerModel.transform.Find("middleSpearAnchor") ?? player.transform,
            player.playerModel.transform.Find("leftSpearAnchor") ?? player.transform,
            player.playerModel.transform.Find("rightSpearAnchor") ?? player.transform
        };

        GameObject[] spawnedSpears = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            spawnedSpears[i] = Instantiate(spear, anchors[i].position, anchors[i].rotation, anchors[i]);
        }

        float timer = 0f;
        // Wait until duration elapses OR all three spears have been used (destroyed)
        while (timer < duration * PlayerData.Instance.coefDuration)
        {
            bool allUsed = true;
            for (int i = 0; i < 3; i++)
            {
                if (spawnedSpears[i] != null)
                {
                    allUsed = false;
                    break;
                }
            }
            if (allUsed) break;

            timer += Time.deltaTime;
            yield return null;
        }

        // Destroy any remaining spears (not fired) at the end of the ability
        for (int i = 0; i < 3; i++) if (spawnedSpears[i] != null) Destroy(spawnedSpears[i]);

        if (ph != null) ph.SetInvulnerable(false);
    }
}
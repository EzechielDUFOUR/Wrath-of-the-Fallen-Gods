using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "AresAbility", menuName = "Scriptable Objects/Abilities/AresAbility")]
public class AresAbility : DivinityAbility
{
    [Header("Shader Settings")]
    private static readonly int AresProperty = Shader.PropertyToID("_isAresAbilityActivated");
    [SerializeField] private float fadeDuration = 1.5f;
    
    [Header("Ability Stats")]
    [SerializeField] private float abilityDuration = 10f;
    [SerializeField] private float damageMultiplier = 2f;
    [SerializeField] private float speedMultiplier = 1.5f;
    [SerializeField] private float attackSpeedMultiplier = 1.5f;

    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        var playerComponent = GameManager.Instance.player;

        if (playerComponent == null) yield break;

        GameObject playerGO = playerComponent.gameObject;
        yield return AresRageRoutine(playerGO);
    }

    private IEnumerator AresRageRoutine(GameObject player)
    {
        // 1. Initialisation des matériaux
        SkinnedMeshRenderer[] allMeshs = player.GetComponentsInChildren<SkinnedMeshRenderer>();
        List<Material> targetMaterials = new List<Material>();
        foreach (SkinnedMeshRenderer smr in allMeshs) {
            targetMaterials.AddRange(smr.materials);
        }

        // 2. Calcul et application des Boosts (Stockage de l'offset)
        // On calcule combien on ajoute pour ne retirer que ça à la fin
        float damageOffset = PlayerData.Instance.coefDamage * (damageMultiplier - 1f);
        float speedOffset = PlayerData.Instance.coefMoveSpeed * (speedMultiplier - 1f);
        float attackSpeedOffset = PlayerData.Instance.coefAttackSpeed * (attackSpeedMultiplier - 1f);

        PlayerData.Instance.coefDamage += damageOffset;
        PlayerData.Instance.coefMoveSpeed += speedOffset;
        PlayerData.Instance.coefAttackSpeed += attackSpeedOffset;

        // 3. APPARITION LENTE du Shader
        yield return FadeShader(targetMaterials, 0f, 1f, fadeDuration);

        // 4. ATTENTE
        // On attend la durée totale moins les deux phases de fade
        float steadyDuration = Mathf.Max(0f, abilityDuration - (fadeDuration * 2));
        yield return new WaitForSeconds(steadyDuration);

        // 5. DISPARITION LENTE du Shader
        yield return FadeShader(targetMaterials, 1f, 0f, fadeDuration);

        // 6. Rétablissement des Stats (On retire l'offset précis)
        PlayerData.Instance.coefDamage -= damageOffset;
        PlayerData.Instance.coefMoveSpeed -= speedOffset;
        PlayerData.Instance.coefAttackSpeed -= attackSpeedOffset;
        
        Debug.Log("Rage d'Arès terminée proprement.");
    }

    private IEnumerator FadeShader(List<Material> materials, float start, float end, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float lerpValue = Mathf.Lerp(start, end, elapsed / duration);

            foreach (Material mat in materials)
            {
                if (mat != null && mat.HasProperty(AresProperty))
                    mat.SetFloat(AresProperty, lerpValue);
            }
            yield return null;
        }
    }
}
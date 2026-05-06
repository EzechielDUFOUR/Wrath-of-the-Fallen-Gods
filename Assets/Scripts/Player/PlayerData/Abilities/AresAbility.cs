using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "AresAbility", menuName = "Scriptable Objects/Abilities/AresAbility")]
public class AresAbility : DivinityAbility
{
    // Utilise le nom EXACT du paramètre "Reference" dans Shader Graph
    private static readonly int AresProperty = Shader.PropertyToID("_isAresAbilityActivated");

    public override void UseAbility()
    {
  
        var player = GameManager.Instance.player;

        if (player != null)
        {

            SkinnedMeshRenderer[] allMeshs = player.GetComponentsInChildren<SkinnedMeshRenderer>();
            
            // On crée une liste locale pour éviter de polluer le ScriptableObject
            List<Material> targetMaterials = new List<Material>();

            foreach (SkinnedMeshRenderer smr in allMeshs)
            {
                // .materials (au pluriel) crée des instances d'instance, 
                // c'est ce qu'il faut pour ne pas modifier le prefab d'origine
                targetMaterials.AddRange(smr.materials);
            }  

            // 3. Appliquer l'effet
            if (targetMaterials.Count > 0)
            {
                foreach (Material mat in targetMaterials)
                {
                    if (mat != null && mat.HasProperty(AresProperty))
                    {
                        mat.SetFloat(AresProperty, 1.0f);
                    }
                }
                Debug.Log($"Rage d'Arès activée sur {targetMaterials.Count} matériaux !");
            }
        }
        else 
        {
            Debug.LogWarning("AresAbility : Aucun objet avec le tag 'Player' trouvé.");
        }
    }
}
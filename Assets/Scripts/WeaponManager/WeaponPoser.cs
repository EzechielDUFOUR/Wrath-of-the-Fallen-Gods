using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WeaponPoser : MonoBehaviour
{
    public Rig fingerRig; // Ton RigLayer des doigts
    public MultiParentConstraint[] fingerConstraints; // Liste de tes 15 contraintes

    public void LinkWeapon(GameObject weapon)
    {
        // On cherche le dossier "Hand_Poser_R" sur l'arme
        Transform poserRoot = weapon.transform.Find("Hand_Poser_R");
        
        // On récupère toutes les targets de l'arme (dans l'ordre)
        Transform[] targets = poserRoot.GetComponentsInChildren<Transform>();
        // Note: targets[0] est le parent, les doigts commencent à targets[1]

        for (int i = 0; i < fingerConstraints.Length; i++)
        {
            var data = fingerConstraints[i].data.sourceObjects;
            data.SetTransform(0, targets[i + 1]); // On lie la contrainte à la target de l'arme
            fingerConstraints[i].data.sourceObjects = data;
        }

        // On force le Rig à se reconstruire pour valider les nouveaux liens
        GetComponent<RigBuilder>().Build();
        fingerRig.weight = 1f;
    }
}
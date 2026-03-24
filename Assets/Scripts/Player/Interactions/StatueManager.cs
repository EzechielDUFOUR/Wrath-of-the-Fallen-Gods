using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class StatueManager : MonoBehaviour
{
    public static StatueManager Instance {get; private set;}
    private List<Divinity> statuesActivated = new List<Divinity>();
    private void Awake()
    {
        if(Instance != null && Instance != this){
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RegisterStatue(Divinity divinity)
    {
        Debug.Log("Statue Registered");
        statuesActivated.Add(divinity); // on ajoute la divinité dans la liste des statues activées
        int count = statuesActivated.Count(d => d == divinity);
        if(count == 2) // si 2 statues du même type sont activées on appelle l'event
        {
            DivinityData data = DivinityManager.Instance.GetDivinityData(divinity);
            DivinityManager.Instance.secondaryDivinity = data;
            EventStatue();
            // ...
            // il faut désactiver la possibilité d'activer une statue quand on a déjà appelé l'event
            // (avec event ?)

            
        }
    }

    private void EventStatue()
    {
        // ...
        // Le joueur débloque une autre upgrade de niveau : celle liée à la divinité qu'il a prié 2 fois
        // Il débloque aussi la compétence associée
        // LES STATUES INSTANCIEES NE DOIVENT PAS AVOIR LA MAINDIVINITY DU PLAYER
        Debug.Log("All 2 Statues registered ! Event incoming");
        return;
    }
}

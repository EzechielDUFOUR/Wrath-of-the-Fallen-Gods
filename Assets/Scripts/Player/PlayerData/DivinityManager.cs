using UnityEngine;

public class DivinityManager : MonoBehaviour
{
    public static DivinityManager Instance {get; private set;}
    public DivinityData mainDivinity;
    public DivinityData secondaryDivinity = null;

    private void Awake()
    {
        if(Instance != null && Instance != this) // On vérifie si l'instance est unique. S'il y en a plusieurs on garde qu'une. Si y'en a pas on en crée.
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }



    // Grâce à ceci on va pouvoir drag le characterType qu'on veut dans characterManager et ça va influencer toutes les instances utilisant characterType
}

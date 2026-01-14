using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance {get; private set;}
    public CharacterData characterPicked;

    private void Awake()
    {
        if(Instance != null && Instance != this) // On vérifie si l'instance est unique. S'il y en a plusieurs on garde qu'une. Si y'en a pas on en crée.
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        //DontDestroyOnLoad(gameObject)         // On verra si c'est utile 
    }
    // Grâce à ceci on va pouvoir drag le characterType qu'on veut dans characterManager et ça va influencer toutes les instances utilisant characterType
}

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}
    public PlayerSetup player {get; private set;}
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    public void RegisterPlayer(PlayerSetup playerInstance)
    {
        player = playerInstance;
    }
}

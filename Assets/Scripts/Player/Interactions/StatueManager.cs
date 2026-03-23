using UnityEngine;

public class StatueManager : MonoBehaviour
{
    public static StatueManager Instance {get; private set;}
    private int statuesActivated;
    private void Awake()
    {
        if(Instance != null && Instance != this){
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RegisterStatue()
    {
        statuesActivated++;
        if(statuesActivated == 3)
        {
            EventStatue();
        }
    }

    private void EventStatue()
    {
        // ...
        return;
    }
}

using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;

public class StatueManager : MonoBehaviour
{
    public static StatueManager Instance {get; private set;}
    public event Action<Divinity> OnStatuesActivated;
    private List<Divinity> statuesActivated = new List<Divinity>();
    private bool eventHasBeenTriggered = false;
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
        if(eventHasBeenTriggered)
            return;

        Debug.Log("Statue Registered");
    
        statuesActivated.Add(divinity); // on ajoute la divinité dans la liste des statues activées
        int count = statuesActivated.Count(d => d == divinity);
        if(count == 1)
        {
            OnStatuesActivated?.Invoke(divinity);
        }
        else if(count == 2)
        {
            DivinityData data = DivinityManager.Instance.GetDivinityData(divinity);
            DivinityManager.Instance.secondaryDivinity = data;
            eventHasBeenTriggered = true;
        }
    }
}

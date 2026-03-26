using UnityEngine;
using System.Collections.Generic;

public class DivinityManager : MonoBehaviour
{
    public static DivinityManager Instance {get; private set;}
    [SerializeField] private List<DivinityData> allDivinitiesData;
    private Dictionary<Divinity, DivinityData> divinityDatabase;
    public DivinityData mainDivinity;
    public DivinityData secondaryDivinity = null;
    public GameData data;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        mainDivinity = data.selectedDivinity;
        divinityDatabase = new Dictionary<Divinity, DivinityData>();
        foreach(var data in allDivinitiesData){
            divinityDatabase.Add(data.divinityName, data);
        }
    }

    public DivinityData GetDivinityData(Divinity divinityEnum){
        return divinityDatabase[divinityEnum];
    }
}

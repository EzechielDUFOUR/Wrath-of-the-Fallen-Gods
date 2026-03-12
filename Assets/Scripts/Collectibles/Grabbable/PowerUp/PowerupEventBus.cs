using System;
using System.Collections.Generic;
using UnityEngine;

public class PowerupEventBus : MonoBehaviour
{
    public static PowerupEventBus Instance {get; private set;}
    private Dictionary<PowerupType.PowerupTypes, Action> events = new();
    // On crée un dictionary qui associe le powerup à sa méthode associée

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // On parcourt les éléments de l'enum contenant tous les types de powerup
        foreach(PowerupType.PowerupTypes type in System.Enum.GetValues(typeof(PowerupType.PowerupTypes)))
        {
            // On initialise le dictionnaire
            events.Add(type, null);
        }
    }

    public void Subscribe(PowerupType.PowerupTypes type, Action callback)
    {
        events[type] += callback;
    }

    public void Unsubscribe(PowerupType.PowerupTypes type, Action callback)
    {
        events[type] -= callback;
    }

    public void TriggerEvent(PowerupType.PowerupTypes type)
    {
        events[type]?.Invoke(); // On accède à l'event lié à au type de powerup
    }
}

// On définit toutes les méthodes permettant de gérer les événements liés aux powerups

// Le système initialise un dictionnaire qui associe chaque type de powerup à une liste de méthodes à appeler.
// Quand un objet souhaite réagir à un powerup, il s’abonne via Subscribe.
// Lorsqu’un powerup est collecté, le bus d’event déclenche l’event correspondant avec TriggerEvent, 
// ce qui appelle toutes les méthodes abonnées à ce type.
// Les objets peuvent se désabonner avec Unsubscribe pour éviter les callbacks inutiles.


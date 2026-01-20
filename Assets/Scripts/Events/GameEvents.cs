using System;
using UnityEngine;

public class GameEvents : MonoBehaviour
{
    public static event Action OnMagnetCollected; // On crée l'event
    public static void MagnetCollected()
    {
        OnMagnetCollected?.Invoke();
    }
    
    public static event Action OnJumpBoostCollected;
    public static void JumpBoostCollected()
    {
        OnJumpBoostCollected?.Invoke();
    }

    public static event Action OnSpeedBoostCollected;
    public static void SpeedBoostCollected()
    {
        OnSpeedBoostCollected?.Invoke();
    }

    public static event Action OnHeartBuffCollected;
    public static void HeartBuffCollected()
    {
        OnHeartBuffCollected?.Invoke();
    }
}

// GetBuff appelle MagnetCollected. Ici, ça invoque OnMagnetCollected, l'event ; il se déclenche.
// Les orbes d'xp réagissent ; elles sont abonnées via une méthode et le déclenchement de l'event déclenche cette
// méthode, qui attire toutes les orbes au joueur.

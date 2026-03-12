using UnityEngine;

public class PowerupType : MonoBehaviour
{
    public enum PowerupTypes
    {
        Magnet,
        SpeedPowerUp,
        HeartPowerUp,
    }

    // On définit tous les types de powerups. Ils seront réutilisés par PowerupEventBus, GetPowerUp, et PowerUpManager.
    // On peut accéder partout à cette enum publique
}

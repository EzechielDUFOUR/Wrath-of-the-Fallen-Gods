using UnityEngine;

public class PowerupType : MonoBehaviour
{
    public enum PowerupTypes
    {
        Magnet,
        SpeedBoost,
        JumpBoost,
        HeartBuff,
        FireBuff,
    }

    // On définit tous les types de powerups. Ils seront réutilisés par PowerupEventBus, GetBuff, et BuffManager.
    // On peut accéder partout à cette enum publique
}

using UnityEngine;

public class StoreData : MonoBehaviour
{
    [SerializeField] private KillCounter killCounter;
    [SerializeField] private UserData userData;
    void OnEnable() { PlayerHealth.OnPlayerDeath += StoreUserData; }
    void OnDisable() { PlayerHealth.OnPlayerDeath -= StoreUserData; }

    private void StoreUserData()
    {
        float killAmount = killCounter.kills;
        userData.killAmount = killAmount;
        if(userData.killAmount > userData.bestKillAmount) userData.bestKillAmount = userData.killAmount;
    }
}

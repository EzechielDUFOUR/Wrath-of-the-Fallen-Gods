using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    public Transform centerPoint;
    void Awake()
    {
        GameManager.Instance.RegisterPlayer(this);
    }
}

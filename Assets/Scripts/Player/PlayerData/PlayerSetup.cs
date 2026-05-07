using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    public Transform centerPoint;
    public Transform playerModel;
    void Awake()
    {
        GameManager.Instance.RegisterPlayer(this);
    }
}
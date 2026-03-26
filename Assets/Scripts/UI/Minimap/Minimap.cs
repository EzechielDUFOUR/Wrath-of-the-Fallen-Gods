using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minimap : MonoBehaviour
{
    void LateUpdate()
    {
        if (PlayerData.Instance == null) return; 

        Vector3 newPosition = PlayerData.Instance.transform.position;
        newPosition.y = transform.position.y;
        transform.position = newPosition;
    }
}
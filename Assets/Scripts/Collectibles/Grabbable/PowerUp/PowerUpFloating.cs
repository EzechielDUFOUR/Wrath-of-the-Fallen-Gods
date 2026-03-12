using System.Threading;
using UnityEngine;

public class PowerUpFloating : MonoBehaviour
{
    private float floatingTimer = 0f;
    private bool isAscending;

    void Start()
    {
        floatingTimer = 0f;
        isAscending = true;
    }
    void Update()
    {
        floatingTimer += Time.deltaTime;
        if(isAscending)
        {
            transform.Translate(Vector3.up * 0.3f * Time.deltaTime, Space.Self);
            if(floatingTimer >= 2)
                isAscending = !isAscending;
        }
        else
        {
            transform.Translate(Vector3.up * -0.3f * Time.deltaTime, Space.Self);
            if(floatingTimer >= 4)
            {
                floatingTimer = 0;
                isAscending = true;
            }

        }
        transform.Rotate(Vector3.up, 60f * Time.deltaTime); // up = axe de rotation
    }
}

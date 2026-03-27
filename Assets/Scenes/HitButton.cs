using UnityEngine;
using UnityEngine.UI;

public class HitButton : MonoBehaviour
{
    void Start()
        {
            // autorise le clic seulement si le fond n'est pas transparent
            // nécessite la propriété READ/WRITE enabled dans le sprite utilisé
            GetComponent<Image>().alphaHitTestMinimumThreshold = 0.1f;
        }
}

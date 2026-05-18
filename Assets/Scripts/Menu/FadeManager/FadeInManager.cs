using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeInManager : MonoBehaviour
{
    public Image imageNoire;
    public float dureeFondu = 2f; 

    void Start()
    {
        imageNoire.gameObject.SetActive(true); // vu que j'ai désac l'image dans la scène du menu
        StartCoroutine(FaireDisparaitreFondu());
    }

    private IEnumerator FaireDisparaitreFondu()
    {
        float tempsEcoule = 0f;
        Color couleur = imageNoire.color;

        while (tempsEcoule < dureeFondu)
        {
            tempsEcoule += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(tempsEcoule / dureeFondu);
            couleur.a = Mathf.SmoothStep(1f, 0f, t);
            imageNoire.color = couleur;
            yield return null;
        }

        couleur.a = 0f;
        imageNoire.color = couleur;
    }
}
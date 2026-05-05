using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeInManager : MonoBehaviour
{
    public Image imageNoire;
    public float dureeFondu = 3f; // 3 secondes pour apparaître c'est pas mal

    void Start()
    {
        // Start() s'exécute tout seul dès que la scène charge !
        StartCoroutine(FaireDisparaitreFondu());
    }

    private IEnumerator FaireDisparaitreFondu()
    {
        float tempsEcoule = 0f;
        Color couleur = imageNoire.color;

        // On part de tout noir vers transparent
        while (tempsEcoule < dureeFondu)
        {
            tempsEcoule += Time.deltaTime;
            // 1f - ... permet d'inverser le fondu !
            couleur.a = 1f - Mathf.Clamp01(tempsEcoule / dureeFondu);
            imageNoire.color = couleur;
            yield return null;
        }

        // A la fin, on désactive l'image pour qu'elle ne bloque pas tes clics en jeu
        imageNoire.gameObject.SetActive(false);
    }
}
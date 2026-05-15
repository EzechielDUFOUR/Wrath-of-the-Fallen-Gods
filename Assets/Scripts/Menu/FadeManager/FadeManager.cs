using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // OBLIGATOIRE pour changer de sc�ne !
using System.Collections;

public class FadeManager : MonoBehaviour
{
    public Image imageNoire;
    public float dureeFondu = 5f;
    public string nomDeLaSceneSuivante; // Tu taperas le nom de ta sc�ne ici dans l'Inspector

    // C'est �a qu'il faut lier � ton bouton Play
    public void LancerLeFondu()
    {
        StartCoroutine(FaireApparaitreFondu());
    }

    private IEnumerator FaireApparaitreFondu()
    {
        float tempsEcoule = 0f;
        Color couleur = imageNoire.color;

        // 1. L'�cran devient noir
        while (tempsEcoule < dureeFondu)
        {
            tempsEcoule += Time.deltaTime;
            couleur.a = Mathf.Clamp01(tempsEcoule / dureeFondu);
            imageNoire.color = couleur;
            yield return null;
        }

        // 2. SEULEMENT QUAND C'EST TOUT NOIR, on charge la suite !
        SceneManager.LoadScene(nomDeLaSceneSuivante);
    }
}
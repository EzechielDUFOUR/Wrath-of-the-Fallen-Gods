using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using System.Collections;

public class FadeManager : MonoBehaviour
{
    public Image imageNoire;
    public float dureeFondu = 5f;
    public string nomDeLaSceneSuivante; 

    public void LancerLeFondu()
    {
        StartCoroutine(FaireApparaitreFondu());
    }

    private IEnumerator FaireApparaitreFondu()
    {
        float tempsEcoule = 0f;
        Color couleur = imageNoire.color;

        while (tempsEcoule < dureeFondu)
        {
            tempsEcoule += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(tempsEcoule / dureeFondu);
            couleur.a = Mathf.SmoothStep(0f, 1f, t);
            imageNoire.color = couleur;
            yield return null;
        }

        SceneManager.LoadScene(nomDeLaSceneSuivante);
    }
}
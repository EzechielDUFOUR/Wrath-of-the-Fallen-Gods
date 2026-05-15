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
        // en gros les deux lignes du dessous servent à réduire la priorité de loading du fond pour réduire les freeze frames
        UnityEngine.ThreadPriority previousPriority = Application.backgroundLoadingPriority;
        Application.backgroundLoadingPriority = UnityEngine.ThreadPriority.Low;

        Scene sceneCourante = SceneManager.GetActiveScene();

        float tempsEcoule = 0f;
        Color couleur = imageNoire.color;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(nomDeLaSceneSuivante, LoadSceneMode.Single);
        asyncLoad.allowSceneActivation = false; 

        while (tempsEcoule < dureeFondu)
        {
            tempsEcoule += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(tempsEcoule / dureeFondu);
            couleur.a = Mathf.SmoothStep(0f, 1f, t);
            imageNoire.color = couleur;
            yield return null;
        }

        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        // délai en + c'est ghetto mais ça marche
        yield return null;
        yield return null;

        asyncLoad.allowSceneActivation = true;
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        Scene sceneSuivante = SceneManager.GetSceneByName(nomDeLaSceneSuivante);
        if (sceneSuivante.isLoaded)
        {
            SceneManager.SetActiveScene(sceneSuivante);
        }

        if (sceneCourante.isLoaded && sceneCourante != sceneSuivante)
        {
            yield return SceneManager.UnloadSceneAsync(sceneCourante);
        }

        // priorité de loading du fond remise à zéro
        Application.backgroundLoadingPriority = previousPriority;
    }
}
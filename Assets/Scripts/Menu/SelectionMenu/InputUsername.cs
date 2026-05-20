using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InputUsername : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputUsername;
    [SerializeField] private Button validateButton;
    [SerializeField] private UserData userData;
    [SerializeField] private FadeManager fadeManager;

    public void GetUsername()
    {
        string username = inputUsername?.text;
        userData.username = username;

        if (fadeManager != null)
        {
            fadeManager.nomDeLaSceneSuivante = "GameScene";
            fadeManager.LancerLeFondu();
        }
        else UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");

    }

}

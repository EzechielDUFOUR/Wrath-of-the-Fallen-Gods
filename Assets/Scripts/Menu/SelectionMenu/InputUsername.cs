using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InputUsername : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputUsername;
    [SerializeField] private Button validateButton;
    [SerializeField] private UserData userData;
    [SerializeField] private FadeManager fadeManager;
    [SerializeField] private TextMeshProUGUI text;

    void Awake()
    {
        if (text != null)
        {
            text.enableWordWrapping = true; 
        }
    }

    public void GetUsername()
    {
        string username = inputUsername?.text;
        username = SanitizeUsername(username);
        userData.username = username;

        if (fadeManager != null)
        {
            fadeManager.nomDeLaSceneSuivante = "GameScene";
            fadeManager.LancerLeFondu();
        }
        else UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");

    }

    public static string SanitizeUsername(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Remove accents by decomposing and stripping non-spacing marks
        string normalized = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in normalized)
        {
            var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (uc == UnicodeCategory.NonSpacingMark)
                continue;
            sb.Append(ch);
        }
        string withoutAccents = sb.ToString().Normalize(NormalizationForm.FormC);

        // Remove symbols: keep only letters and digits
        var outSb = new StringBuilder();
        foreach (char c in withoutAccents)
        {
            if (char.IsLetterOrDigit(c))
                outSb.Append(c);
        }

        return outSb.ToString().Trim();
    }

}

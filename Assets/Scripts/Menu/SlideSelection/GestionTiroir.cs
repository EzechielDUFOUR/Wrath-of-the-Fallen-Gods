using UnityEngine;
using TMPro;

public class GestionTiroir : MonoBehaviour
{
    [Header("Composants")]
    public RectTransform rectTiroir; // Glisser l'objet TiroirInfo ici
    public TextMeshProUGUI texteDescription; // Glisser le texte ici

    [Header("Positions")]
    public float positionX_Cachee = -300f; // Remplace par la valeur X où le cadre est caché
    public float positionX_Visible = 20f;  // Remplace par la valeur X où le cadre est visible
    public float vitesseAnimation = 10f;

    [Header("Données des Vases")]
    [TextArea]
    public string[] descriptionsVases; // Remplir les textes des vases dans l'ordre ici

    private bool estVisible = false;
    private Vector2 positionCible;

    void Start()
    {
        // Au démarrage, le tiroir est caché
        positionCible = new Vector2(positionX_Cachee, rectTiroir.anchoredPosition.y);
        rectTiroir.anchoredPosition = positionCible;
    }

    void Update()
    {
        // Déplace le tiroir de manière fluide vers la position cible
        rectTiroir.anchoredPosition = Vector2.Lerp(rectTiroir.anchoredPosition, positionCible, Time.deltaTime * vitesseAnimation);
    }

    // Fonction appelée par le bouton "?"
    public void ToggleTiroir()
    {
        estVisible = !estVisible;
        float positionXCible = estVisible ? positionX_Visible : positionX_Cachee;
        positionCible = new Vector2(positionXCible, rectTiroir.anchoredPosition.y);
    }

    // Fonction appelée quand on clique sur les flèches
    public void ChangerVase(int indexVase)
    {
        if (indexVase >= 0 && indexVase < descriptionsVases.Length)
        {
            texteDescription.text = descriptionsVases[indexVase];
        }
    }
}
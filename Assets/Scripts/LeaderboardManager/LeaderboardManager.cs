using System;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance { get; private set; }

    // L'ID que vous avez choisi sur le site de Unity
    private const string LeaderboardId = "HighScores"; 

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    async void Start()
    {
        // On s'abonne à l'événement de changement d'état du jeu pour détecter la fin de partie
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.OnStateChange += HandleStateChange;
        }

        // 1. Initialiser les services Unity au lancement
        try
        {
            await UnityServices.InitializeAsync();
            
            // 2. Connecter le joueur anonymement (nécessaire pour envoyer un score)
            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
                Debug.Log($"Joueur connecté anonymement avec l'ID : {AuthenticationService.Instance.PlayerId}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Erreur d'initialisation des services Unity : {e.Message}");
        }
    }

    private void OnDestroy()
    {
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.OnStateChange -= HandleStateChange;
        }
    }

    private void HandleStateChange(GameEvents.GameState state)
    {
        if (state == GameEvents.GameState.GameOver)
        {
            // Récupérer le chronomètre
            Chrono chrono = FindFirstObjectByType<Chrono>();
            if (chrono != null)
            {
                // On envoie le temps (en secondes) comme score
                EnvoyerScore(chrono.timer);
            }
            else
            {
                Debug.LogWarning("Impossible de trouver le Chrono pour envoyer le score.");
            }
        }
    }

    // 3. Fonction à appeler quand la partie se termine
    public async void EnvoyerScore(double score)
    {
        try
        {
            // On envoie le score au leaderboard Unity
            var playerEntry = await LeaderboardsService.Instance.AddPlayerScoreAsync(LeaderboardId, score);
            Debug.Log($"Score envoyé avec succès ! Temps : {score}s. Position actuelle : {playerEntry.Rank + 1}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Échec de l'envoi du score : {e.Message}");
        }
    }
}
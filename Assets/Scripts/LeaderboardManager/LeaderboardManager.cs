using System;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance { get; private set; }

    private const string LeaderboardTimeId = "HighScoresTime"; 
    private const string LeaderboardKillsId = "HighScoresKills"; 
    private bool isBossKilled;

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

    void OnEnable()  => BossHealth.OnBossDied += HandleBossDeath;
    void OnDisable() => BossHealth.OnBossDied -= HandleBossDeath;

    async void Start()
    {
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.OnStateChange += HandleStateChange;
        }

        try
        {
            await UnityServices.InitializeAsync();
            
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

    private async Task GenerateNewAnonymousPlayerAsync()
    {
        try
        {
            if (AuthenticationService.Instance.IsSignedIn)
            {
                AuthenticationService.Instance.SignOut();
            }
            // Clears the cached session token to force a brand new anonymous player
            AuthenticationService.Instance.ClearSessionToken();
            
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"New anonymous player generated for scores. ID: {AuthenticationService.Instance.PlayerId}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error generating new player: {e.Message}");
        }
    }

    private async void HandleBossDeath()
    {
        isBossKilled = true;
        
        await GenerateNewAnonymousPlayerAsync();

        Chrono chrono = FindFirstObjectByType<Chrono>();
        if (chrono != null)
        {
            SubmitTimeScore(chrono.timer);
        }
        else
        {
            Debug.LogWarning("Chrono not found to submit time score.");
        }

        KillCounter killCounter = FindFirstObjectByType<KillCounter>();
        if (killCounter != null)
        {
            SubmitKillsScore(killCounter.kills);
        }
        else
        {
            Debug.LogWarning("KillCounter not found to submit kills score.");
        }
    }

    private async void HandleStateChange(GameEvents.GameState state)
    {
        if (state == GameEvents.GameState.Gameplay)
        {
            isBossKilled = false; // Reset for the new run
        }

        if (state == GameEvents.GameState.GameOver && !isBossKilled)
        {
            await GenerateNewAnonymousPlayerAsync();

            KillCounter killCounter = FindFirstObjectByType<KillCounter>();
            if(killCounter != null)
            {
                SubmitKillsScore(killCounter.kills);
            }
            else
            {
                Debug.LogWarning("KillCounter not found to submit kills score.");
            }
        }
    }

    public async void SubmitTimeScore(double timeScore)
    {
        try
        {
            var playerEntry = await LeaderboardsService.Instance.AddPlayerScoreAsync(LeaderboardTimeId, timeScore);
            Debug.Log($"Time score submitted successfully! Time: {timeScore}s. Current Rank: {playerEntry.Rank + 1}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to submit time score: {e.Message}");
        }
    }

    public async void SubmitKillsScore(double killsScore)
    {
        try
        {
            var playerEntry = await LeaderboardsService.Instance.AddPlayerScoreAsync(LeaderboardKillsId, killsScore);
            Debug.Log($"Kills score submitted successfully! Kills: {killsScore}. Current Rank: {playerEntry.Rank + 1}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to submit kills score: {e.Message}");
        }
    }
}
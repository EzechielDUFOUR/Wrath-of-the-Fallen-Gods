using UnityEngine;
using System.Collections;

public class LeaderboardRedirect : MonoBehaviour
{
    public void OpenLeaderboard()
    {
        Application.OpenURL("http://localhost:3000/");
        Debug.Log("Debug Redirect");
    }
}
using UnityEngine;

public class Statue : MonoBehaviour, IInteractable, IInteractionPromptAnchor
{
    private bool isActivated = false;
    [SerializeField] private Transform[] promptAnchors;
    [SerializeField] private float fallbackHeight = 0.8f;
    public Divinity divinity; // géré aléatoirement lors de l'instanciation

    [SerializeField] private PlayerAnimationController playerAnim;

    void Start()
    {
        StatueManager.Instance.OnStatuesActivated += MakeUninteractable;
        PlayerSetup player = GameManager.Instance.player;
        if (player != null)
            playerAnim = player.GetComponentInChildren<PlayerAnimationController>();
    }

    void OnDisable()
    {
        StatueManager.Instance.OnStatuesActivated -= MakeUninteractable;
    }

    public void Interact()
    {
        if (CanInteract())
        {
            if (QuestManager.Instance != null) QuestManager.Instance.OnStatueInteracted();
            ActivateStatue(divinity);
            isActivated = true;
        }
    }

    public void MakeUninteractable(Divinity divinityToKeep)
    {
        if(divinity != divinityToKeep)
            isActivated = true;
    }

    public void ActivateStatue(Divinity divinity)
    {
        StatueManager.Instance.RegisterStatue(divinity);

        if (playerAnim == null && GameManager.Instance.player != null)
        {
            playerAnim = GameManager.Instance.player.GetComponentInChildren<PlayerAnimationController>();
        }
        
        if (playerAnim != null)
        {
            playerAnim.StartPrayingAnimation();
        }

        return;
    }

    

    public bool CanInteract()
    {
        return !isActivated;
    }

    public Vector3 GetPromptWorldPosition(Transform viewerCamera)
    {
        if (viewerCamera == null || promptAnchors == null || promptAnchors.Length == 0)
        {
            return transform.position + Vector3.up * fallbackHeight;
        }

        Transform bestAnchor = null;
        float highestVisibilityScore = float.MinValue;

        Vector3 cameraPosition = viewerCamera.position;
        Vector3 cameraForwardDirection = viewerCamera.forward;

        for (int i = 0; i < promptAnchors.Length; i++)
        {
            Transform currentAnchor = promptAnchors[i];
            if (currentAnchor == null) continue;

            Vector3 directionToAnchor = currentAnchor.position - cameraPosition;
            
            // Sécurité pour éviter la division par zéro lors de la normalisation
            if (directionToAnchor.sqrMagnitude < 0.0001f) continue;

            // Évalue à quel point la caméra regarde directement vers l'ancre (de -1 à 1)
            float facingAlignment = Vector3.Dot(cameraForwardDirection, directionToAnchor.normalized);
            
            // Pénalise les ancres plus éloignées
            float distancePenalty = directionToAnchor.sqrMagnitude * 0.01f;
            
            float anchorSuitabilityScore = facingAlignment - distancePenalty;

            if (anchorSuitabilityScore > highestVisibilityScore)
            {
                highestVisibilityScore = anchorSuitabilityScore;
                bestAnchor = currentAnchor;
            }
        }

        return bestAnchor != null ? bestAnchor.position : transform.position + Vector3.up * fallbackHeight;
    }
}

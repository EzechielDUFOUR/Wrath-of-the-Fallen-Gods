using UnityEngine;

public class PortalInteractable : MonoBehaviour, IInteractable, IInteractionPromptAnchor
{
    [SerializeField, FromContext("enemyParent")]
    private Transform enemyParent;
    [SerializeField, FromContext("indicatorParent")]
    private Transform indicatorParent;
    private bool isTriggered = false;
    [SerializeField] BossData bossData;
    [SerializeField] private float fallbackHeight = 1f;
    [SerializeField] private Transform promptAnchor;
    [SerializeField, FromContext("bossBarParent")] private Transform bossBarParent;
    

    public void Interact()
    {
        if (CanInteract())
        {
            if (QuestManager.Instance != null) QuestManager.Instance.OnBossPortalInteracted();
            TriggerPortal();
            isTriggered = true;
        }
    }

    public bool CanInteract()
    {
        return !isTriggered;
    }

    public void TriggerPortal()
    {
        // position de spawn à changer
        var go = Instantiate(bossData.bossPrefab, new Vector3(transform.position.x + 3f, 0, transform.position.z + 3f), Quaternion.identity, enemyParent);
        go.GetComponent<BossHealth>().indicatorParent = indicatorParent;
        go.GetComponent<BossHealth>().bossBarParent = bossBarParent;
    }

    public Vector3 GetPromptWorldPosition(Transform viewerCamera)
    {
        if (promptAnchor != null)
            return promptAnchor.position;
        else
            return transform.position + Vector3.up * fallbackHeight;
    }
}
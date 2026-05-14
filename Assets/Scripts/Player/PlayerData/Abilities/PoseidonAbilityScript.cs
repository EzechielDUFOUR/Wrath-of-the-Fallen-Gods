using UnityEngine;
using UnityEngine.VFX;

public class PoseidonAbilityScript : MonoBehaviour
{
    [SerializeField] private VisualEffect vfx;
    [SerializeField] private SphereCollider col;
    
    [SerializeField] private float duration = 5.0f; 
    [SerializeField] private float targetScale = 50f; 
    [SerializeField] private AnimationCurve growthCurve = AnimationCurve.Linear(0, 0, 1, 1);

    private float timer = 0f;

    public void Initialize(float duration)
    {
        this.duration = duration;
        vfx.SetFloat("Duration", duration);
        timer = 0f;
    }
    void Awake()
    {
        targetScale *= PlayerData.Instance.coefAttackRange;
    }
    void Update()
    {
        PlayerSetup player = GameManager.Instance.player;
        transform.position = player.centerPoint.position;
        
        if (timer < duration)
        {
            timer += Time.deltaTime;
            
            float normalizedTime = Mathf.Clamp01(timer / duration);
            
            float curveValue = growthCurve.Evaluate(normalizedTime);
            float currentScale = curveValue * targetScale;

            vfx.SetFloat("SphereRadius", currentScale);

            // Mise à jour du Collider
            col.transform.localScale = new Vector3(currentScale, currentScale, currentScale);
        }
        else Destroy(gameObject);
    }
}

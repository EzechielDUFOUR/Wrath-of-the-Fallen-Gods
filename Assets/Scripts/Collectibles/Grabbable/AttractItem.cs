using UnityEngine;

public class AttractItem : MonoBehaviour
{
    [SerializeField] private float attractRadius = 6f;
    [SerializeField] private Transform center;
    public LayerMask grabbableLayer, xpLayer;
    private LayerMask combinedMask;
    private Collider[] hits = new Collider[64];

    void Start()
    {
        combinedMask = grabbableLayer | xpLayer;
    }
    void Update()
    {
        // On compte tous les items grabbable
        int count = Physics.OverlapSphereNonAlloc(center.position, attractRadius, hits, combinedMask);
        for (int i = 0; i < count; i++)
        {
            GrabbableBehaviour grabbable = hits[i].GetComponent<GrabbableBehaviour>();
            if(grabbable != null)
            {
                grabbable.StartAttract(center);
            }
        }
    }
}

// Script attaché au player : il vérifie qui il doit grab. Ensuite il appelle la méthode startAttract() 
// de GrabbableBehaviour, qui attire l'item vers le player en modifiant sa position selon la vitesse actuelle du joueur
// après application des coef + buffs

using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class AttractItem : MonoBehaviour
{
    [SerializeField] private float attractRadius = 6f;
    public LayerMask grabbableLayer;
    private Collider[] hits = new Collider[64];

    void Update()
    {
        // On compte tous les items grabbable
        int count = Physics.OverlapSphereNonAlloc(transform.position, attractRadius, hits, grabbableLayer);
        for (int i = 0; i < count; i++)
        {
            GrabbableBehaviour grabbable = hits[i].GetComponent<GrabbableBehaviour>();
            if(grabbable != null)
            {
                grabbable.StartAttract(transform);
            }
        }
    }
}

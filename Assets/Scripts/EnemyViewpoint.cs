using UnityEngine;

public class EnemyViewpoint : MonoBehaviour
{
    [SerializeField] private float viewDistance = 10f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float eyeHeight = 1.5f;
    [SerializeField] private LayerMask obstacleMask = ~0;

    public bool CanSee(Transform target)
    {
        Vector3 eyes = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPoint = target.position + Vector3.up * 1f;
        Vector3 toTarget = targetPoint - eyes;

        if (toTarget.magnitude > viewDistance)
        {
            return false;
        }

        if (Vector3.Angle(transform.forward, toTarget) > viewAngle * 0.5f)
        {
            return false;
        }

        bool seen = false;
        
        if (Physics.Raycast(eyes, toTarget.normalized, out RaycastHit hit, viewDistance, obstacleMask))
        {
            seen = hit.transform == target || hit.transform.IsChildOf(target);
            Debug.DrawLine(eyes, hit.point, seen ? Color.green : Color.red);
        }

        return seen;
    }
}

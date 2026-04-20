using UnityEngine;

public class LineOfSight : MonoBehaviour
{
    [SerializeField] private float distance = 10f;
    [SerializeField] private float angle = 90f;

    public bool isInRange(Transform self, Transform target)
    {
        return Vector3.Distance(self.position, target.position) <= distance;
    }

    public bool isInAngle(Transform self, Transform target)
    {
        Vector3 dir = (target.position - self.position).normalized;
        return Vector3.Angle(self.forward, dir) <= angle / 2f;
    }

    public bool hasLineOfSight(Transform self, Transform target)
    {
        Vector3 origin = self.position + Vector3.up;
        Vector3 dir = (target.position - origin).normalized;

        RaycastHit hit;

        if (Physics.Raycast(origin, dir, out hit, distance))
        {
            return hit.transform == target;
        }

        return false;
    }
}
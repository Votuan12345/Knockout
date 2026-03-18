#if UNITY_EDITOR
using UnityEngine;

public class PlayerAttackGizmoDrawer : MonoBehaviour
{
    [SerializeField] private PlayerAttackController attackController;
    [SerializeField] private bool drawAlways = true;

    [Header("Debug")]
    [SerializeField] private Color coneColor = new Color(1f, 0f, 0f, 0.35f);
    [SerializeField] private Color rangeColor = new Color(1f, 1f, 0f, 0.15f);

    private void OnDrawGizmos()
    {
        if (!drawAlways || attackController == null)
            return;

        var source = attackController.CurrentConeSource;
        if (source == null)
            return;

        DrawCone(source);
    }

    private void DrawCone(IConeAttackSource source)
    {
        Vector3 origin = source.GetAttackOrigin();
        Vector3 forward = source.GetAttackForward().normalized;
        float range = source.Range;
        float angle = source.Angle;

        float halfAngle = angle * 0.5f;

        // Draw range sphere (same as OverlapSphere)
        Gizmos.color = rangeColor;
        Gizmos.DrawWireSphere(origin, range);

        Gizmos.color = coneColor;

        Vector3 leftDir = Quaternion.Euler(0, -halfAngle, 0) * forward;
        Vector3 rightDir = Quaternion.Euler(0, halfAngle, 0) * forward;

        Gizmos.DrawLine(origin, origin + leftDir * range);
        Gizmos.DrawLine(origin, origin + rightDir * range);

        // Draw arc
        int steps = 20;
        Vector3 prev = origin + leftDir * range;

        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            float a = Mathf.Lerp(-halfAngle, halfAngle, t);
            Vector3 dir = Quaternion.Euler(0, a, 0) * forward;
            Vector3 next = origin + dir * range;

            Gizmos.DrawLine(prev, next);
            prev = next;
        }

        // Forward line
        Gizmos.DrawLine(origin, origin + forward * range);
    }
}
#endif

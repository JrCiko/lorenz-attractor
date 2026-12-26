using UnityEngine;

public class Divergence : MonoBehaviour
{
    public Lorenz a, b;
    bool separated;

    private void LateUpdate()
    {
        if (separated) return;

        double dx = a.x - b.x;
        double dy = a.y - b.y;
        double dz = a.z - b.z;

        double distance = System.Math.Sqrt(dx * dx + dy * dy + dz * dz);

        if (distance > 1)
        {
            separated = true;
            Debug.Log($"Separated at t = {Time.timeSinceLevelLoad:F1}");
        }
    }
}

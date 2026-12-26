using UnityEngine;

public class Lorenz : MonoBehaviour
{
    public double x = 1, y = 1, z = 1;
    public double sigma = 10, rho = 28, beta = 8.0 / 3.0;
    public double dt = 0.005;

    private void Awake() => Draw();
    private void FixedUpdate()
    {
        for (int i = 0; i < 4; i++) Step();
        Draw();
    }
    void Step()
    {
        double dx = sigma * (y - x);
        double dy = x * (rho - z) - y;
        double dz = (x * y) - (beta * z);

        x = x + dt * dx;
        y = y + dt * dy;
        z = z + dt * dz;
    }
    void Draw() => transform.position = new Vector3((float)x, (float)z - 25f, (float)y) * 0.2f;
}

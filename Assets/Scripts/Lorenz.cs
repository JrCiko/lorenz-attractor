using UnityEngine;

public class Lorenz : MonoBehaviour
{
    public double x = 1, y = 1, z = 1;
    public double sigma = 10, rho = 28, beta = 8.0 / 3.0;
    public double dt = 0.005;

    public bool useRK4;
    (double x, double y, double z) F(double x, double y, double z) =>
    (sigma * (y - x), x * (rho - z) - y, x * y - beta * z);

    private void Awake() => Draw();
    private void FixedUpdate()
    {
        for (int i = 0; i < 4; i++) Step();
        Draw();
    }
    void Step()
    {
        if (useRK4) StepRK4();
        else StepEuler();
    }
    void StepEuler()
    {
        var k = F(x, y, z);
        x += dt * k.x;
        y += dt * k.y;
        z += dt * k.z;
    }
    void StepRK4()
    {
        double h = dt / 2;
        var k1 = F(x, y, z);
        var k2 = F(x + h * k1.x, y + h * k1.y, z + h * k1.z);
        var k3 = F(x + h * k2.x, y + h * k2.y, z + h * k2.z);
        var k4 = F(x + dt * k3.x, y + dt * k3.y, z + dt * k3.z);
        x += dt / 6 * (k1.x + 2 * k2.x + 2 * k3.x + k4.x);
        y += dt / 6 * (k1.y + 2 * k2.y + 2 * k3.y + k4.y);
        z += dt / 6 * (k1.z + 2 * k2.z + 2 * k3.z + k4.z);
    }
    void Draw() => transform.position = new Vector3((float)x, (float)z - 25f, (float)y) * 0.2f;
}

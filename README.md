# Lorenz Attractor

A Unity simulation of the Lorenz system, a simplified model of air
rising and sinking because of a temperature difference.

![Lorenz attractor](Images/lorenz.png)

## The model

$$x' = \sigma(y - x)$$

$$y' = x(\rho - z) - y$$

$$z' = xy - \beta z$$

with σ = 10, ρ = 28, β = 8/3.

The butterfly is not the path of the air. It is a graph of the
system's state over time.

## How it works

- The equations are solved with Euler's method or RK4 (`useRK4` in the
  Inspector), using a time step of 0.005.
- Unity's physics engine is not used. Unity only draws the result.
- The solver is in `Assets/Scripts/Lorenz.cs`. `Divergence.cs` measures
  when two spheres separate.

## Results

- **Sensitivity to initial conditions:** two spheres starting 1e-6 apart
  separated at t = 19.2. Starting 1000 times closer delayed this by only 6.6.
- **Euler vs RK4:** from the same starting point, the two methods separated
  at t = 0.2, because Euler's error is much larger.

## Run it

1. Clone the repository and open it with Unity Hub (made with Unity 6.7 LTS).
2. Open `Assets/Scenes/SampleScene` and press Play.
3. Change `rho` or `useRK4` in the Inspector to see different behavior.

## Next steps

- Reuse the RK4 solver for a double pendulum.

See [Log.md](Log.md) for details.
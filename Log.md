# Log

## 2026-12-27: First Lorenz simulation

**Did**
- Simulated the Lorenz system, a simplified model of air rising and sinking
  because of a temperature difference.
- Defined the state (`x`, `y`, `z`), the constants (`sigma`, `rho`, `beta`)
  and the time step `dt`.

**How it works**
- `Awake` calls `Draw` once to place the sphere at the starting state.
- Unity calls `FixedUpdate` repeatedly. Each call runs `Step` four times,
  then `Draw`.
- `Step` computes the derivatives and updates the state with Euler's method
  or RK4, depending on `useRK4`.
- `Draw` moves the sphere to the new state. The Trail Renderer draws its path.

**Saw**
- The path forms a butterfly. It is a graph of the system's state,
  not the path of the air itself.

**Experiment: sensitivity to initial conditions**

Both spheres use Euler's method.

| Initial difference in x | Separation time (distance > 1) |
|---|---|
| 1e-6 | 19.2 |
| 1e-9 | 25.8 |

- I expected the time to double. It grew by only 6.6.
- The difference grows exponentially, so
  λ ≈ ln(1000) / 6.6 ≈ 1.05. The known value is about 0.91.
- This is a rough estimate from only two runs.

**Experiment: Euler vs RK4**
- Same starting point, same dt = 0.005, different methods.
- They separated (distance > 1) at t = 0.2.
- Euler uses one slope per step. RK4 averages four, so it is far more accurate.
- Both draw the same butterfly shape, but not the same path.

**Next**
- Reuse the RK4 solver for a double pendulum.
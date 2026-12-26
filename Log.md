\# Log



\## 2026-12-27: First Lorenz simulation



\*\*Did\*\*

\- Simulated the Lorenz system, a simplified model of air rising and sinking

&#x20; because of a temperature difference.

\- Defined the state (`x`, `y`, `z`), the constants (`sigma`, `rho`, `beta`)

&#x20; and the time step `dt`.



\*\*How it works\*\*

\- `Awake` calls `Draw` once to place the sphere at the starting state.

\- Unity calls `FixedUpdate` repeatedly. Each call runs `Step` four times,

&#x20; then `Draw`.

\- `Step` computes the derivatives and updates the state with Euler's method.

\- `Draw` moves the sphere to the new state. The Trail Renderer draws its path.



\*\*Saw\*\*

\- The path forms a butterfly. It is a graph of the system's state,

&#x20; not the path of the air itself.



\*\*Next\*\*

\- Start two spheres with a tiny difference and record when they separate.

\- Compare Euler with RK4.


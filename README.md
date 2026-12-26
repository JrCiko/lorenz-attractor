\# Lorenz Attractor



A Unity simulation of the Lorenz system, a simplified model of air

rising and sinking because of a temperature difference.



!\[Lorenz attractor](Images/lorenz.png)



\## The model



$$x' = \\sigma(y - x)$$



$$y' = x(\\rho - z) - y$$



$$z' = xy - \\beta z$$



with σ = 10, ρ = 28, β = 8/3.



The butterfly is not the path of the air. It is a graph of the

system's state over time.



\## How it works



\- The equations are solved with Euler's method, using a time step of 0.005.

\- Unity's physics engine is not used. Unity only draws the result.

\- The main code is in `Assets/Scripts/Lorenz.cs`.



\## Run it



1\. Clone the repository and open it with Unity Hub.

2\. Open `Assets/Scenes/SampleScene` and press Play.

3\. Change `rho` in the Inspector to see different behavior.



\## Next steps



\- Measure how fast two almost identical starting points separate.

\- Compare Euler's method with RK4.



See \[LOG.md](LOG.md) for progress notes.


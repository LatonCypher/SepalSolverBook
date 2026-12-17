
Exercises: Ordinary Differential Equations
==========================================

These 40 exercises test your mastery of the entire Ordinary Differential Equations
chapter in SepalSolver, covering first-order initial value problems, coupled
first-order systems, higher-order ODE reductions, explicit Runge-Kutta solvers
(``Ode23``, ``Ode45``, ``Ode56``, ``Ode67``, ``Ode78``, ``Ode89``), stiff solvers
(``Ode32s``, ``Ode43s``, ``Ode85s``), implicit ODE solvers (``Ode32i``, ``Ode43i``,
``Ode85i``), differential-algebraic equation solvers (``Ode32a``, ``Ode43a``,
``Ode85a``), two-point boundary value problems via shooting, delay differential
equations (``Dde23``, ``Dde45``, ``Dde43s``), and animated dynamical simulations.

Exercise 1: First-Order Separable IVP and Analytical Verification (Guided)
--------------------------------------------------------------------------

Solve the first-order initial value problem describing Newton's law of cooling
with ambient temperature :math:`T_\infty = 22^\circ\text{C}`, cooling rate
:math:`k = 0.15\text{ min}^{-1}`, and initial temperature :math:`T(0) = 95^\circ\text{C}`:


.. math::

   \frac{dT}{dt} = -k(T - T_\infty), \qquad T(0) = 95, \qquad t \in [0, 30]



.. code-block:: csharp

   // Step 1: Set k = 0.15, T_inf = 22.0, and initial condition T0 = 95.0.

   // Step 2: Solve the IVP on [0, 30] using Ode45((t, T) => -k * (T - T_inf), [0, 30], T0).

   // Step 3: Evaluate the exact solution T_exact(t) = T_inf + (T0 - T_inf) * Exp(-k * t)
   //         at the solver time stamps and compute max(|T - T_exact|).

   // Step 4: Plot numerical and analytical temperature profiles together using PlotLib.


Exercise 2: Logistic Growth with Harvesting and Equilibria
----------------------------------------------------------

A fish population :math:`P(t)` obeys the logistic growth model with constant
harvesting rate :math:`H`:


.. math::

   \frac{dP}{dt} = r P \left(1 - \frac{P}{K}\right) - H, \qquad P(0) = P_0


With growth rate :math:`r = 0.4\text{ yr}^{-1}`, carrying capacity :math:`K = 1000`,
and harvesting :math:`H = 75\text{ yr}^{-1}`, integrate over :math:`t \in [0, 25]`
using ``Ode45`` for four initial populations :math:`P_0 \in \{200, 300, 600, 1200\}`.
Plot all four trajectories on one figure and verify that trajectories above
the unstable threshold :math:`P_- = 250` converge to the stable equilibrium
:math:`P_+ = 750`, whereas :math:`P_0 = 200` collapses to extinction.

Exercise 3: Non-Autonomous First-Order ODE with Periodic Forcing (Guided)
-------------------------------------------------------------------------

Solve the non-autonomous linear first-order differential equation with sinusoidal
input and verify the phase-lagged steady-state response:


.. math::

   \frac{dy}{dt} + 2y = 5\cos(3t), \qquad y(0) = 0, \qquad t \in [0, 10]



.. code-block:: csharp

   // Step 1: Define the right-hand side Func<double, double, double> f = (t, y) => 5.0 * Cos(3.0 * t) - 2.0 * y.

   // Step 2: Integrate over [0, 10] using Ode45 with initial value y0 = 0.0.

   // Step 3: Compare against the exact analytical solution:
   //         y_exact(t) = (10/13)*cos(3*t) + (15/13)*sin(3*t) - (10/13)*exp(-2*t).

   // Step 4: Print the maximum absolute error across the time span.


Exercise 4: Finite-Time Blow-Up Detection
-----------------------------------------

Consider the nonlinear IVP :math:`\frac{dy}{dt} = y^2` with :math:`y(0) = 1`,
whose exact solution :math:`y(t) = \frac{1}{1 - t}` exhibits a vertical asymptote
at :math:`t = 1`. Attempt to integrate from :math:`t = 0` to :math:`t = 1.2`
using ``Ode45`` and observe how adaptive step-size control shrinks the step
size near :math:`t \to 1^-`. Re-run on :math:`[0, 0.99]` and verify agreement
with :math:`y(0.99) = 100`.

Exercise 5: Explicit Solver Ladder Work-Precision Benchmark (Guided)
--------------------------------------------------------------------

SepalSolver provides a complete ladder of six explicit Runge-Kutta solvers:
``Ode23``, ``Ode45``, ``Ode56``, ``Ode67``, ``Ode78``, and ``Ode89``.
Benchmark all six solvers on the two-body Kepler orbital problem with eccentricity
:math:`e = 0.6` over 5 full orbital periods (:math:`T = 10\pi`):


.. math::

   \ddot{x} = -\frac{x}{(x^2 + y^2)^{3/2}}, \qquad \ddot{y} = -\frac{y}{(x^2 + y^2)^{3/2}}


with initial conditions :math:`x(0) = 1 - e`, :math:`y(0) = 0`, :math:`\dot{x}(0) = 0`,
:math:`\dot{y}(0) = \sqrt{\frac{1 + e}{1 - e}}`.


.. code-block:: csharp

   // Step 1: Rewrite the 2D Kepler equations as a 4-state first-order system
   //         Y = [x, y, vx, vy]^T.

   // Step 2: Set strict tolerances (e.g., RelTol = 1e-11, AbsTol = 1e-13) and solve
   //         over [0, 10 * pi] using Ode23, Ode45, Ode56, Ode67, Ode78, and Ode89.

   // Step 3: For each solver, record wall-clock runtime (Stopwatch), total step count,
   //         final position error ||r(10*pi) - r(0)||_2, and specific mechanical energy
   //         drift |E(10*pi) - E(0)| where E = 0.5*(vx^2 + vy^2) - 1/sqrt(x^2 + y^2).

   // Step 4: Print a comparative benchmark table highlighting the efficiency of high-order
   //         Verner pairs (Ode78, Ode89) at tight tolerances.


Exercise 6: Lotka-Volterra Predator-Prey Cycles and Phase Portrait
------------------------------------------------------------------

Model the coupled ecological interaction between prey :math:`x(t)` and
predators :math:`y(t)`:


.. math::

   \frac{dx}{dt} = \alpha x - \beta x y, \qquad \frac{dy}{dt} = \delta x y - \gamma y


Using :math:`\alpha = 1.1`, :math:`\beta = 0.4`, :math:`\delta = 0.1`,
:math:`\gamma = 0.4`, and initial populations :math:`(x_0, y_0) = (10, 2)`,
integrate over :math:`t \in [0, 40]` with ``Ode56``. Plot time series :math:`x(t)`
and :math:`y(t)` in subplot 1, plot the closed phase-plane orbit :math:`y` vs. :math:`x`
in subplot 2, and verify conservation of the Lyapunov invariant
:math:`V(x, y) = \delta x - \gamma \ln x + \beta y - \alpha \ln y`.

Exercise 7: Lorenz Chaotic Attractor and Sensitive Dependence (Guided)
----------------------------------------------------------------------

Integrate the 3D Lorenz atmospheric convection system using ``Ode67``:


.. math::

   \dot{x} = \sigma(y - x), \qquad \dot{y} = x(\rho - z) - y, \qquad \dot{z} = x y - \beta z


with classical chaotic parameters :math:`\sigma = 10`, :math:`\rho = 28`,
and :math:`\beta = 8/3` over :math:`t \in [0, 40]`.


.. code-block:: csharp

   // Step 1: Integrate from initial state u0 = [1.0, 1.0, 1.0] using Ode67 on [0, 40].

   // Step 2: Integrate a second trajectory v0 = [1.0 + 1e-8, 1.0, 1.0] using the
   //         same solver settings.

   // Step 3: Plot the divergence norm ||u(t) - v(t)||_2 on a semilog-y axis to measure
   //         exponential separation (positive Lyapunov exponent) and plot the 3D/2D
   //         butterfly projection (z vs. x).


Exercise 8: SIR Epidemic Model with Vaccination Pulse
-----------------------------------------------------

Solve the Susceptible-Infected-Recovered (SIR) compartmental system:


.. math::

   \frac{dS}{dt} = -\beta \frac{S I}{N}, \qquad
   \frac{dI}{dt} = \beta \frac{S I}{N} - \gamma I, \qquad
   \frac{dR}{dt} = \gamma I


for total population :math:`N = 10\,000`, infection rate :math:`\beta = 0.45\text{ day}^{-1}`,
recovery rate :math:`\gamma = 0.12\text{ day}^{-1}`, and initial state
:math:`(S_0, I_0, R_0) = (9990, 10, 0)` over :math:`t \in [0, 120]\text{ days}`.
Verify exact population conservation :math:`S(t) + I(t) + R(t) = N` at every step,
determine the peak infected count and day of peak, and plot all three curves.

Exercise 9: Three-Body Gravitational Figure-Eight Choreography (Guided)
-----------------------------------------------------------------------

Simulate the famous planar three-body equal-mass figure-eight periodic orbit
discovered by Moore, Chenciner, and Montgomery using high-order ``Ode89``:


.. math::

   \ddot{\mathbf{r}}_i = \sum_{j \ne i} \frac{\mathbf{r}_j - \mathbf{r}_i}{\|\mathbf{r}_j - \mathbf{r}_i\|_2^3}, \qquad i = 1, 2, 3



.. code-block:: csharp

   // Step 1: Set up the 12-state first-order vector [x1, y1, x2, y2, x3, y3, vx1, vy1, vx2, vy2, vx3, vy3].

   // Step 2: Initialize Chenciner-Montgomery symmetric initial conditions:
   //         r1 = (-0.97000436, 0.24308753), r2 = -r1, r3 = (0, 0),
   //         v3 = (-0.93240737, -0.86473146), v1 = -0.5 * v3, v2 = -0.5 * v3.

   // Step 3: Integrate over three full periods [0, 3 * 6.32591398] using Ode89 with
   //         RelTol = 1e-12, AbsTol = 1e-14.

   // Step 4: Plot the overlapping figure-eight orbits of all three bodies and verify
   //         total linear momentum and energy conservation.


Exercise 10: Chemical Reaction Network (Brusselator Oscillations)
-----------------------------------------------------------------

The autocatalytic Brusselator model is governed by:


.. math::

   \frac{dx}{dt} = A + x^2 y - (B + 1)x, \qquad \frac{dy}{dt} = B x - x^2 y


With :math:`A = 1.0`, test both subcritical (:math:`B = 1.5`, stable spiral)
and supercritical (:math:`B = 3.0`, sustained Hopf limit cycle) regimes
over :math:`t \in [0, 50]` starting from :math:`(x_0, y_0) = (1.5, 3.0)` using
``Ode45``. Plot phase portraits for both cases side by side.

Exercise 11: Second-Order Damped Harmonic Oscillator Reduction (Guided)
-----------------------------------------------------------------------

Reduce the second-order mechanical vibration equation :math:`m \ddot{x} + c \dot{x} + k x = F_0 \cos(\omega t)`
into a 2-state first-order system :math:`\mathbf{y} = [x, \dot{x}]^T` and
compare underdamped, critically damped, and overdamped free responses.


.. code-block:: csharp

   // Step 1: Set mass m = 2.0 kg, stiffness k = 32.0 N/m (natural frequency omega_n = 4 rad/s),
   //         and unforced input F0 = 0.

   // Step 2: Define the state derivative Func<double, ColVec, ColVec> returning
   //         [y[1], -(c / m) * y[1] - (k / m) * y[0]].

   // Step 3: Solve with Ode45 on [0, 5] from initial state [1.0, 0.0] for three
   //         damping values: c = 2.0 (underdamped), c = 16.0 (critical), and c = 30.0 (overdamped).

   // Step 4: Plot x(t) for all three damping regimes on one figure with a legend.


Exercise 12: Duffing Nonlinear Oscillator and Jump Resonance
------------------------------------------------------------

A hardening Duffing oscillator obeys the forced second-order ODE:


.. math::

   \ddot{x} + \delta \dot{x} + \alpha x + \beta x^3 = \gamma \cos(\omega t)


With :math:`\delta = 0.2`, :math:`\alpha = -1.0`, :math:`\beta = 1.0`,
:math:`\gamma = 0.3`, and :math:`\omega = 1.2`, convert to a first-order system
and integrate over :math:`t \in [0, 150]` using ``Ode78``. Discard the initial
transient (:math:`t < 50`) and plot the Poincaré section by sampling
:math:`(x(t_k), \dot{x}(t_k))` at stroboscopic intervals :math:`t_k = \frac{2\pi k}{\omega}`.

Exercise 13: Fourth-Order Euler-Bernoulli Beam Initial Value Problem (Guided)
-----------------------------------------------------------------------------

Convert the fourth-order differential equation :math:`y^{(4)}(x) - 16 y(x) = 0`
into a 4-variable first-order system :math:`\mathbf{z} = [y, y', y'', y''']^T`
and solve over :math:`x \in [0, \pi]` with initial conditions
:math:`y(0) = 1, y'(0) = 0, y''(0) = -4, y'''(0) = 0`.


.. code-block:: csharp

   // Step 1: Write the 4-state derivative vector [z[1], z[2], z[3], 16.0 * z[0]].

   // Step 2: Integrate from x = 0 to x = pi using Ode56.

   // Step 3: Compare the numerical solution against the exact analytical solution
   //         y_exact(x) = cos(2x) and verify max error < 1e-11.


Exercise 14: Coupled Double Pendulum Chaotic Energy Conservation
----------------------------------------------------------------

Derive and implement the 4-state first-order equations of motion
:math:`[\theta_1, \theta_2, \omega_1, \omega_2]^T` for a planar double pendulum
with lengths :math:`L_1 = L_2 = 1.0\text{ m}`, masses :math:`m_1 = m_2 = 1.0\text{ kg}`,
and :math:`g = 9.81\text{ m/s}^2`. Released from rest at
:math:`(\theta_1(0), \theta_2(0)) = (2.2, 2.5)\text{ rad}`, integrate over
:math:`t \in [0, 20]\text{ s}` using ``Ode89`` and plot the relative total
mechanical energy error :math:`|E(t) - E(0)| / |E(0)|` over time.

Exercise 15: Stiff Decay — Explicit Ode45 vs. Stiff Ode43s (Guided)
-------------------------------------------------------------------

Demonstrate numerical stiffness on a linear test problem with widely separated
eigenvalues (:math:`\lambda_1 = -1000`, :math:`\lambda_2 = -1`):


.. math::

   \frac{dy}{dt} = -1000(y - \cos t) - \sin t, \qquad y(0) = 1, \qquad t \in [0, 2]


whose exact solution is the smooth slow manifold :math:`y(t) = \cos t`.


.. code-block:: csharp

   // Step 1: Define the stiff right-hand side f(t, y) = -1000.0 * (y - Cos(t)) - Sin(t).

   // Step 2: Solve on [0, 2] using explicit Ode45 and record step count and runtime.

   // Step 3: Solve the exact same problem using SepalSolver's stiff solver Ode43s
   //         (and compare with Ode32s and Ode85s).

   // Step 4: Print a table comparing step counts and accuracy against y_exact(t) = cos(t),
   //         explaining why A-stable/L-stable implicit stepping avoids the CFL stability restriction.


Exercise 16: Robertson Stiff Chemical Kinetics Problem
------------------------------------------------------

Solve Robertson's classic 3-species stiff autocatalytic reaction system over
six decades of time :math:`t \in [0, 10^5]`:


.. math::

   \begin{aligned}
   \dot{y}_1 &= -0.04 y_1 + 10^4 y_2 y_3 \\
   \dot{y}_2 &= 0.04 y_1 - 10^4 y_2 y_3 - 3 \times 10^7 y_2^2 \\
   \dot{y}_3 &= 3 \times 10^7 y_2^2
   \end{aligned}


with :math:`y(0) = [1, 0, 0]^T`. Use ``Ode43s`` and ``Ode85s``, verify mass
conservation :math:`y_1 + y_2 + y_3 = 1`, and plot :math:`y_1(t)`,
:math:`10^4 y_2(t)`, and :math:`y_3(t)` against :math:`\log_{10}(t)` on a
semilog-x axis.

Exercise 17: Van der Pol Oscillator in the Stiff Relaxation Regime (Guided)
---------------------------------------------------------------------------

As the nonlinearity parameter :math:`\mu` becomes large (:math:`\mu = 1000`),
the Van der Pol equation develops sharp relaxation spikes separated by slow
drift phases:


.. math::

   \dot{y}_1 = y_2, \qquad \dot{y}_2 = \mu(1 - y_1^2)y_2 - y_1



.. code-block:: csharp

   // Step 1: Set mu = 1000.0 and initial conditions y0 = [2.0, 0.0] on t in [0, 3000].

   // Step 2: Integrate using Ode32s, Ode43s, and Ode85s, supplying the analytical
   //         Jacobian matrix J(t, y) to accelerate Newton iterations.

   // Step 3: Plot y1(t) over [0, 3000] and zoom into one sharp transition spike
   //         to inspect adaptive step clustering.


Exercise 18: Stiff RLC Circuit with Rapid Switching Transient
-------------------------------------------------------------

A series RLC circuit has inductance :math:`L = 10^{-6}\text{ H}`, resistance
:math:`R = 100\text{ }\Omega`, and capacitance :math:`C = 10^{-3}\text{ F}`
(yielding time constants differing by 8 orders of magnitude), driven by a
smoothed step voltage :math:`V_{\text{in}}(t) = 10\tanh(10^5 t)`. Formulate the
2-state ODE for capacitor voltage :math:`v_C` and inductor current :math:`i_L`,
integrate over :math:`t \in [0, 0.5]\text{ s}` using ``Ode43s``, and capture both
the microsecond current spike and millisecond capacitor charging curve.

Exercise 19: Fully Implicit ODEs — Clairaut's Equation via Ode43i (Guided)
--------------------------------------------------------------------------

SepalSolver solves fully implicit differential equations :math:`F(t, y, y') = 0`
directly without explicit algebraic inversion using ``Ode32i``, ``Ode43i``,
and ``Ode85i``. Solve Clairaut's nonlinear implicit ODE:


.. math::

   F(t, y, y') = y - t y' - (y')^2 = 0



.. code-block:: csharp

   // Step 1: Define the implicit residual F(t, y, yp) = y - t * yp - yp * yp.

   // Step 2: Choose consistent initial conditions at t0 = 1.0: if slope c = 2.0,
   //         then y0 = c * t0 + c^2 = 6.0 and yp0 = 2.0 satisfies F(1, 6, 2) = 0.

   // Step 3: Integrate on [1, 5] using Ode43i and verify that the numerical trajectory
   //         matches the straight-line family y(t) = 2*t + 4 to within 1e-10.


Exercise 20: Implicit Nonlinear Pendulum in Cartesian Coordinates (Ode32i / Ode85i)
-----------------------------------------------------------------------------------

Consider the implicit differential equation :math:`(y')^3 + t y' - y = 0` with
consistent initial values :math:`t_0 = 2`, :math:`y(2) = 3`, :math:`y'(2) = 1`.
Integrate on :math:`t \in [2, 8]` using both ``Ode32i`` and ``Ode85i``, check
the implicit residual :math:`|F(t, y(t), y'(t))|` along the trajectory, and
compare against the parametric analytical curve :math:`t(p) = -3p^2 + \dots`
linear branch :math:`y(t) = t + 1`.

Exercise 21: Index-1 Differential-Algebraic Equation (DAE) Circuit (Guided)
---------------------------------------------------------------------------

Solve a semi-explicit Index-1 DAE describing a nonlinear diode-resistor-capacitor
network using SepalSolver's DAE solver family (``Ode32a``, ``Ode43a``, ``Ode85a``):


.. math::

   \begin{aligned}
   C \frac{dv_1}{dt} &= \frac{V_{\text{in}}(t) - v_1}{R_1} - I_s \left(e^{(v_1 - v_2)/V_T} - 1\right) \\
   0 &= I_s \left(e^{(v_1 - v_2)/V_T} - 1\right) - \frac{v_2}{R_2}
   \end{aligned}



.. code-block:: csharp

   // Step 1: Define the singular mass matrix M = diag(C, 0) where row 2 has a zero
   //         diagonal entry enforcing the algebraic Kirchhoff current constraint.

   // Step 2: Compute consistent initial voltage v2(0) from v1(0) = 0 using Fzero so
   //         the algebraic equation residual is zero at t = 0.

   // Step 3: Integrate over [0, 0.05] with Ode43a using V_in(t) = 5 * sin(200 * pi * t)
   //         and verify that the algebraic constraint residual stays below 1e-11.


Exercise 22: Index-2 DAE — Constrained Planar Slider-Crank Kinematics
---------------------------------------------------------------------

Model a rigid link of length :math:`L = 1.0\text{ m}` whose endpoints slide
along the :math:`x`- and :math:`y`-axes under gravity, formulated as an Index-2
Hessenberg DAE with algebraic velocity/position constraint :math:`x^2 + y^2 - L^2 = 0`
and Lagrange multiplier :math:`\lambda(t)`. Solve on :math:`t \in [0, 5]\text{ s}`
using ``Ode43a`` and ``Ode85a``, and monitor both constraint drift
:math:`|x^2 + y^2 - L^2|` and multiplier accuracy :math:`\lambda(t)`.

Exercise 23: Index-3 DAE — Cartesian Pendulum Without Index Reduction (Guided)
------------------------------------------------------------------------------

Solve the classic Index-3 pendulum DAE directly in Cartesian coordinates
:math:`(x, y, u, v, \lambda)` using SepalSolver's high-index DAE engine
(``Ode32a``, ``Ode43a``, ``Ode85a``):


.. math::

   \dot{x} = u, \quad \dot{y} = v, \quad \dot{u} = -\lambda x, \quad \dot{v} = -\lambda y - g, \quad 0 = x^2 + y^2 - L^2



.. code-block:: csharp

   // Step 1: Set L = 1.0, g = 9.81, and define the 5x5 mass matrix M = diag(1, 1, 1, 1, 0).

   // Step 2: Set consistent initial conditions at angle theta0 = pi / 3 from rest:
   //         x0 = L*sin(theta0), y0 = -L*cos(theta0), u0 = 0, v0 = 0, lambda0 = -g*y0 / L^2.

   // Step 3: Integrate over [0, 10] using Ode43a and Ode85a.

   // Step 4: Plot the position constraint error |x(t)^2 + y(t)^2 - L^2| and verify
   //         that it remains tightly bounded without artificial Baumgarte stabilization.


Exercise 24: Index-3 Two-Link Robotic Manipulator DAE
-----------------------------------------------------

Formulate the equations of motion for a constrained planar two-link pendulum
in redundant Cartesian coordinates :math:`(x_1, y_1, x_2, y_2)` subject to
two holonomic rod constraints :math:`x_1^2 + y_1^2 - L_1^2 = 0` and
:math:`(x_2 - x_1)^2 + (y_2 - y_1)^2 - L_2^2 = 0` with two algebraic tension
multipliers :math:`(\lambda_1, \lambda_2)`. Solve this 10-state Index-3 DAE on
:math:`t \in [0, 6]\text{ s}` using ``Ode85a`` and verify both rod length constraints.

Exercise 25: Linear Two-Point Boundary Value Problem via Shooting (Guided)
--------------------------------------------------------------------------

Solve the second-order two-point boundary value problem (BVP) using the shooting
method by pairing ``Ode45`` with ``Fzero``:


.. math::

   y''(x) + 4 y(x) = 4x, \qquad y(0) = 1, \qquad y(\pi / 4) = 2



.. code-block:: csharp

   // Step 1: Parameterize the unknown initial slope s = y'(0) and write a shooting
   //         residual function R(s) that integrates [y, y'] from x = 0 to x = pi / 4
   //         with initial state [1.0, s] and returns y(pi / 4) - 2.0.

   // Step 2: Use Fzero to find the exact root s* such that R(s*) = 0.

   // Step 3: Integrate once more with s* and compare against the exact analytical
   //         solution y_exact(x) = cos(2x) + (2 - pi/4)*sin(2x) + x.


Exercise 26: Nonlinear Cooling Fin BVP with Radiative Heat Loss
---------------------------------------------------------------

A cylindrical fin of length :math:`L = 1.0\text{ m}` loses heat to surroundings
via both convection and fourth-power thermal radiation, governed by the dimensionless
nonlinear BVP:


.. math::

   \frac{d^2\theta}{dx^2} - N_c \theta - N_r \theta^4 = 0, \qquad \theta(0) = 1, \qquad \theta'(1) = 0


With :math:`N_c = 1.5` and :math:`N_r = 0.8`, use the shooting method (``Ode56`` +
``Fzero``) to find the base heat-flux slope :math:`\theta'(0)` that satisfies
the insulated tip condition :math:`\theta'(1) = 0`, and plot :math:`\theta(x)`.

Exercise 27: Bratu Eigenvalue BVP and Dual Branches (Guided)
------------------------------------------------------------

Solve the nonlinear Bratu boundary value problem :math:`u''(x) + \lambda e^{u(x)} = 0`
on :math:`x \in [0, 1]` with :math:`u(0) = u(1) = 0` for :math:`\lambda = 2.0`.
Because two solutions exist for :math:`0 < \lambda < 3.51383`, shooting from
different initial slopes :math:`s = u'(0)` uncovers both branches.


.. code-block:: csharp

   // Step 1: Write the shooting residual R(s) = u(1; s) using Ode45 on [0, 1] with
   //         initial state [0.0, s].

   // Step 2: Plot R(s) for s in [0, 12] to observe the two distinct zero crossings.

   // Step 3: Call Fzero on two separate brackets (around s ~ 1.2 and s ~ 8.3) to
   //         compute both the lower and upper Bratu solution profiles and plot them.


Exercise 28: Falkner-Skan Boundary Layer BVP on a Semi-Infinite Domain
----------------------------------------------------------------------

In fluid mechanics, laminar boundary-layer flow over a wedge satisfies the
third-order nonlinear Falkner-Skan equation:


.. math::

   f'''(\eta) + f(\eta) f''(\eta) + \beta \left(1 - [f'(\eta)]^2\right) = 0


subject to :math:`f(0) = 0`, :math:`f'(0) = 0`, and asymptotic freestream condition
:math:`f'(\eta_\infty) = 1` truncated at :math:`\eta_\infty = 8.0`. For the Blasius
flat-plate case (:math:`\beta = 0`), use shooting (``Ode67`` + ``Fzero``) to determine
the wall shear stress parameter :math:`f''(0) \approx 0.332057` and plot the
velocity profile :math:`f'(\eta)`.

Exercise 29: Retarded Delay Differential Equation and Method of Steps (Guided)
------------------------------------------------------------------------------

Solve the linear constant-delay differential equation with constant history
:math:`y(t) = 1` for :math:`t \le 0` using ``Dde23`` and ``Dde45``:


.. math::

   y'(t) = -y(t - 1), \qquad y(t) = 1 \text{ for } t \le 0, \qquad t \in [0, 5]



.. code-block:: csharp

   // Step 1: Define the delay lag tau = [1.0] and constant history function hist(t) = 1.0.

   // Step 2: Define the DDE right-hand side f(t, y, Z) = -Z[0], where Z[0] holds y(t - 1).

   // Step 3: Solve on [0, 5] using both Dde23 and Dde45, then verify the piecewise
   //         analytical solution on [0, 1] (y = 1 - t) and [1, 2] (y = 1 - t + (t-1)^2 / 2).

   // Step 4: Inspect the derivative discontinuity (breaking point) at t = 1.


Exercise 30: Hutchinson's Delayed Logistic Population Model
-----------------------------------------------------------

When carrying-capacity feedback in population dynamics experiences a maturation
delay :math:`\tau`, the logistic equation becomes Hutchinson's DDE:


.. math::

   \frac{dN}{dt} = r N(t) \left(1 - \frac{N(t - \tau)}{K}\right), \qquad N(t) = N_0 \text{ for } t \le 0


With :math:`r = 1.8`, :math:`K = 100`, :math:`\tau = 1.0`, and :math:`N_0 = 20`,
integrate over :math:`t \in [0, 25]` using ``Dde45``. Compare against the
undelayed (:math:`\tau = 0`) logistic curve and show how delay induces sustained
oscillatory cycles when :math:`r \tau > \pi / 2`.

Exercise 31: Mackey-Glass Chaotic Delay Differential Equation (Guided)
----------------------------------------------------------------------

The Mackey-Glass equation models physiological blood cell production with
feedback delay :math:`\tau`, transitioning from periodic oscillations to
infinite-dimensional chaos as :math:`\tau` increases:


.. math::

   \frac{dx}{dt} = \frac{\beta x(t - \tau)}{1 + [x(t - \tau)]^n} - \gamma x(t)



.. code-block:: csharp

   // Step 1: Set beta = 0.2, gamma = 0.1, n = 10, delay tau = 17.0, and constant
   //         history x(t) = 1.2 for t <= 0.

   // Step 2: Integrate over t in [0, 300] using Dde45.

   // Step 3: Plot x(t) vs. t in panel 1 and the delayed phase-space attractor
   //         x(t - tau) vs. x(t) for t >= 50 in panel 2.


Exercise 32: Multi-Delay SIR Epidemic Model with Temporary Immunity
-------------------------------------------------------------------

Model an infectious disease with two discrete delays: an incubation delay
:math:`\tau_1 = 3\text{ days}` and a waning-immunity delay :math:`\tau_2 = 20\text{ days}`:


.. math::

   \begin{aligned}
   \dot{S}(t) &= -\beta S(t) I(t - \tau_1) + \gamma I(t - \tau_2) \\
   \dot{I}(t) &= \beta S(t) I(t - \tau_1) - \gamma I(t) \\
   \dot{R}(t) &= \gamma I(t) - \gamma I(t - \tau_2)
   \end{aligned}


Using ``Dde45`` with lags ``[3.0, 20.0]``, :math:`\beta = 0.35`, :math:`\gamma = 0.15`,
and constant pre-outbreak history :math:`(S, I, R) = (0.99, 0.01, 0.0)` for
:math:`t \le 0`, simulate over :math:`t \in [0, 120]\text{ days}` and plot the
recurrent epidemic waves.

Exercise 33: Stiff Delay Differential Equation with Dde43s (Guided)
-------------------------------------------------------------------

When a delayed feedback system also contains fast reaction or damping time
scales, explicit DDE solvers become step-size limited. Use SepalSolver's
stiff DDE solver ``Dde43s`` on a stiff delayed relaxation system:


.. math::

   \begin{aligned}
   \dot{y}_1(t) &= -500 y_1(t) + 500 y_2(t - 0.5) + \sin(t) \\
   \dot{y}_2(t) &= y_1(t) - y_2(t)
   \end{aligned}



.. code-block:: csharp

   // Step 1: Set lag tau = [0.5] and constant history [0.0, 1.0] for t <= 0.

   // Step 2: Solve on t in [0, 10] using both explicit Dde45 and stiff Dde43s.

   // Step 3: Compare step counts and wall-clock execution time between Dde45 and Dde43s,
   //         and plot both state trajectories.


Exercise 34: Regenerative Machine-Tool Chatter Stability
--------------------------------------------------------

Machine-tool vibration (chatter) during metal cutting is governed by a
second-order DDE where the cutting force depends on the chip thickness
modulated by the tool position one spindle revolution earlier (:math:`\tau = 60 / \Omega`):


.. math::

   \ddot{x}(t) + 2\zeta\omega_n \dot{x}(t) + \omega_n^2 x(t) = -\frac{k_c}{m}\left[x(t) - x(t - \tau)\right]


With :math:`\omega_n = 150\text{ rad/s}`, :math:`\zeta = 0.03`, :math:`m = 1.0\text{ kg}`,
and spindle delay :math:`\tau = 0.05\text{ s}`, simulate an initial impulse
using ``Dde45`` for cutting stiffness :math:`k_c = 1500\text{ N/m}` (stable decay)
versus :math:`k_c = 4500\text{ N/m}` (unstable chatter growth).

Exercise 35: Animated Double Pendulum Motion in PlotLib (Guided)
----------------------------------------------------------------

Bring dynamical systems to life by creating a real-time frame-by-frame
animation of a swinging double pendulum using ``Ode78`` and ``PlotLib``.


.. code-block:: csharp

   // Step 1: Integrate the double pendulum equations over t in [0, 15] using Ode78
   //         and interpolate or sample states onto a uniform 30 FPS time grid (dt = 1/30).

   // Step 2: Compute Cartesian joint coordinates:
   //         x1 = L1 * sin(theta1), y1 = -L1 * cos(theta1),
   //         x2 = x1 + L2 * sin(theta2), y2 = y1 - L2 * cos(theta2).

   // Step 3: Inside an animation loop over each time frame, update the rod segments
   //         [(0,0) -> (x1,y1) -> (x2,y2)], bob markers, and a fading trail of the last
   //         60 positions of bob 2 with fixed axis limits [-2.2, 2.2] x [-2.2, 2.2].


Exercise 36: Animated Three-Body Choreographic Orbit
----------------------------------------------------

Using the figure-eight initial conditions from Exercise 9 (or a Lagrange
equilateral triangle orbit), integrate the three-body equations with ``Ode89``
and animate the three celestial bodies moving along their trajectories with
trailing orbital paths and velocity vectors.

Exercise 37: Animated Coupled Spring-Mass Normal Modes (Guided)
---------------------------------------------------------------

Simulate and animate a 3-mass, 4-spring linear chain clamped between two rigid
walls at :math:`x = 0` and :math:`x = 4L`:


.. math::

   m \ddot{u}_i = k (u_{i+1} - 2 u_i + u_{i-1}), \qquad i = 1, 2, 3, \quad u_0 = u_4 = 0



.. code-block:: csharp

   // Step 1: Set m = 1.0, k = 10.0, equilibrium spacing L = 2.0, and integrate the
   //         6-state system over t in [0, 20] using Ode45 from u(0) = [0.6, 0.0, -0.4].

   // Step 2: Resample onto a uniform animation grid with 25 frames per second.

   // Step 3: Animate the three masses oscillating horizontally along y = 0 connected
   //         by zig-zag spring segments between the left wall (x = 0) and right wall (x = 8).


Exercise 38: Animated Chua's Double-Scroll Electronic Chaos Attractor
---------------------------------------------------------------------

Chua's circuit is a minimal autonomous electronic oscillator exhibiting a
double-scroll strange attractor:


.. math::

   \dot{x} = \alpha\left(y - x - h(x)\right), \qquad
   \dot{y} = x - y + z, \qquad
   \dot{z} = -\beta y


where :math:`h(x) = m_1 x + \frac{1}{2}(m_0 - m_1)(|x + 1| - |x - 1|)`.
Using :math:`\alpha = 15.6`, :math:`\beta = 28.0`, :math:`m_0 = -1.143`, and
:math:`m_1 = -0.714`, integrate over :math:`t \in [0, 60]` with ``Ode67`` and
animate the trajectory tracing out both scrolls in the :math:`(x, y)` plane
with a moving head marker.

Exercise 39: Animated Inverted Pendulum Cart Stabilization (Guided)
-------------------------------------------------------------------

Simulate and animate a cart-pole system stabilized upright (:math:`\theta = 0`)
by a state-feedback PD/LQR controller :math:`F = -K [x, \dot{x}, \theta, \dot{\theta}]^T`
using ``Ode45`` and ``PlotLib``.


.. code-block:: csharp

   // Step 1: Define cart mass M = 1.5 kg, pole mass m = 0.2 kg, half-length l = 0.5 m,
   //         and feedback gain row vector K = [-2.0, -3.5, 35.0, 8.0].

   // Step 2: Integrate the nonlinear cart-pole ODEs with control force F = -K * state
   //         from an initial disturbance theta(0) = 0.35 rad over t in [0, 6] using Ode45.

   // Step 3: Animate the moving rectangular cart along the track (y = 0) and the
   //         attached pole pivoting upright as the controller damps out the sway.


Exercise 40: Comprehensive ODE / DAE / DDE Solver Selection Matrix
------------------------------------------------------------------

Build a unified diagnostic benchmark suite that solves five representative
problems using the appropriate SepalSolver engine and prints a consolidated
summary table of solver name, problem class, step count, wall-clock runtime,
and terminal verification error:
1. High-accuracy non-stiff orbital dynamics (``Ode89``)
2. Stiff chemical kinetics (``Ode85s``)
3. Implicit differential equation (``Ode43i``)
4. Index-3 constrained mechanical DAE (``Ode85a``)
5. Delayed chaotic feedback dynamics (``Dde45``)

Conclude with a concise engineering decision guide explaining when to select
explicit, stiff, implicit, DAE, or DDE solvers in SepalSolver.


Exercises: Ordinary Differential Equations
==========================================

These 40 exercises test your mastery of the entire Ordinary Differential Equations
chapter in SepalSolver, covering first-order initial value problems, coupled
first-order systems, higher-order ODE reductions, explicit Runge-Kutta solvers
(``Ode23``, ``Ode45``, ``Ode56``, ``Ode67``, ``Ode78``, ``Ode89``), stiff solvers
(``Ode32s``, ``Ode43s``, ``Ode85s``), implicit ODE solvers (``Ode32i``, ``Ode43i``,
``Ode85i``), differential-algebraic equation solvers (``Ode32a``, ``Ode43a``,
``Ode85a``), two-point boundary value problems via shooting, delay differential
equations (``Dde23``, ``Dde45``, ``Dde43s``), and animated dynamical simulations.

Exercise 1: First-Order Separable IVP and Analytical Verification (Guided)
--------------------------------------------------------------------------

Solve the first-order initial value problem describing Newton's law of cooling
with ambient temperature :math:`T_\infty = 22^\circ\text{C}`, cooling rate
:math:`k = 0.15\text{ min}^{-1}`, and initial temperature :math:`T(0) = 95^\circ\text{C}`:


.. math::

   \frac{dT}{dt} = -k(T - T_\infty), \qquad T(0) = 95, \qquad t \in [0, 30]



.. code-block:: csharp

   // Step 1: Set k = 0.15, T_inf = 22.0, and initial condition T0 = 95.0.

   // Step 2: Solve the IVP on [0, 30] using Ode45((t, T) => -k * (T - T_inf), [0, 30], T0).

   // Step 3: Evaluate the exact solution T_exact(t) = T_inf + (T0 - T_inf) * Exp(-k * t)
   //         at the solver time stamps and compute max(|T - T_exact|).

   // Step 4: Plot numerical and analytical temperature profiles together using PlotLib.


Exercise 2: Logistic Growth with Harvesting and Equilibria
----------------------------------------------------------

A fish population :math:`P(t)` obeys the logistic growth model with constant
harvesting rate :math:`H`:


.. math::

   \frac{dP}{dt} = r P \left(1 - \frac{P}{K}\right) - H, \qquad P(0) = P_0


With growth rate :math:`r = 0.4\text{ yr}^{-1}`, carrying capacity :math:`K = 1000`,
and harvesting :math:`H = 75\text{ yr}^{-1}`, integrate over :math:`t \in [0, 25]`
using ``Ode45`` for four initial populations :math:`P_0 \in \{200, 300, 600, 1200\}`.
Plot all four trajectories on one figure and verify that trajectories above
the unstable threshold :math:`P_- = 250` converge to the stable equilibrium
:math:`P_+ = 750`, whereas :math:`P_0 = 200` collapses to extinction.

Exercise 3: Non-Autonomous First-Order ODE with Periodic Forcing (Guided)
-------------------------------------------------------------------------

Solve the non-autonomous linear first-order differential equation with sinusoidal
input and verify the phase-lagged steady-state response:


.. math::

   \frac{dy}{dt} + 2y = 5\cos(3t), \qquad y(0) = 0, \qquad t \in [0, 10]



.. code-block:: csharp

   // Step 1: Define the right-hand side Func<double, double, double> f = (t, y) => 5.0 * Cos(3.0 * t) - 2.0 * y.

   // Step 2: Integrate over [0, 10] using Ode45 with initial value y0 = 0.0.

   // Step 3: Compare against the exact analytical solution:
   //         y_exact(t) = (10/13)*cos(3*t) + (15/13)*sin(3*t) - (10/13)*exp(-2*t).

   // Step 4: Print the maximum absolute error across the time span.


Exercise 4: Finite-Time Blow-Up Detection
-----------------------------------------

Consider the nonlinear IVP :math:`\frac{dy}{dt} = y^2` with :math:`y(0) = 1`,
whose exact solution :math:`y(t) = \frac{1}{1 - t}` exhibits a vertical asymptote
at :math:`t = 1`. Attempt to integrate from :math:`t = 0` to :math:`t = 1.2`
using ``Ode45`` and observe how adaptive step-size control shrinks the step
size near :math:`t \to 1^-`. Re-run on :math:`[0, 0.99]` and verify agreement
with :math:`y(0.99) = 100`.

Exercise 5: Explicit Solver Ladder Work-Precision Benchmark (Guided)
--------------------------------------------------------------------

SepalSolver provides a complete ladder of six explicit Runge-Kutta solvers:
``Ode23``, ``Ode45``, ``Ode56``, ``Ode67``, ``Ode78``, and ``Ode89``.
Benchmark all six solvers on the two-body Kepler orbital problem with eccentricity
:math:`e = 0.6` over 5 full orbital periods (:math:`T = 10\pi`):


.. math::

   \ddot{x} = -\frac{x}{(x^2 + y^2)^{3/2}}, \qquad \ddot{y} = -\frac{y}{(x^2 + y^2)^{3/2}}


with initial conditions :math:`x(0) = 1 - e`, :math:`y(0) = 0`, :math:`\dot{x}(0) = 0`,
:math:`\dot{y}(0) = \sqrt{\frac{1 + e}{1 - e}}`.


.. code-block:: csharp

   // Step 1: Rewrite the 2D Kepler equations as a 4-state first-order system
   //         Y = [x, y, vx, vy]^T.

   // Step 2: Set strict tolerances (e.g., RelTol = 1e-11, AbsTol = 1e-13) and solve
   //         over [0, 10 * pi] using Ode23, Ode45, Ode56, Ode67, Ode78, and Ode89.

   // Step 3: For each solver, record wall-clock runtime (Stopwatch), total step count,
   //         final position error ||r(10*pi) - r(0)||_2, and specific mechanical energy
   //         drift |E(10*pi) - E(0)| where E = 0.5*(vx^2 + vy^2) - 1/sqrt(x^2 + y^2).

   // Step 4: Print a comparative benchmark table highlighting the efficiency of high-order
   //         Verner pairs (Ode78, Ode89) at tight tolerances.


Exercise 6: Lotka-Volterra Predator-Prey Cycles and Phase Portrait
------------------------------------------------------------------

Model the coupled ecological interaction between prey :math:`x(t)` and
predators :math:`y(t)`:


.. math::

   \frac{dx}{dt} = \alpha x - \beta x y, \qquad \frac{dy}{dt} = \delta x y - \gamma y


Using :math:`\alpha = 1.1`, :math:`\beta = 0.4`, :math:`\delta = 0.1`,
:math:`\gamma = 0.4`, and initial populations :math:`(x_0, y_0) = (10, 2)`,
integrate over :math:`t \in [0, 40]` with ``Ode56``. Plot time series :math:`x(t)`
and :math:`y(t)` in subplot 1, plot the closed phase-plane orbit :math:`y` vs. :math:`x`
in subplot 2, and verify conservation of the Lyapunov invariant
:math:`V(x, y) = \delta x - \gamma \ln x + \beta y - \alpha \ln y`.

Exercise 7: Lorenz Chaotic Attractor and Sensitive Dependence (Guided)
----------------------------------------------------------------------

Integrate the 3D Lorenz atmospheric convection system using ``Ode67``:


.. math::

   \dot{x} = \sigma(y - x), \qquad \dot{y} = x(\rho - z) - y, \qquad \dot{z} = x y - \beta z


with classical chaotic parameters :math:`\sigma = 10`, :math:`\rho = 28`,
and :math:`\beta = 8/3` over :math:`t \in [0, 40]`.


.. code-block:: csharp

   // Step 1: Integrate from initial state u0 = [1.0, 1.0, 1.0] using Ode67 on [0, 40].

   // Step 2: Integrate a second trajectory v0 = [1.0 + 1e-8, 1.0, 1.0] using the
   //         same solver settings.

   // Step 3: Plot the divergence norm ||u(t) - v(t)||_2 on a semilog-y axis to measure
   //         exponential separation (positive Lyapunov exponent) and plot the 3D/2D
   //         butterfly projection (z vs. x).


Exercise 8: SIR Epidemic Model with Vaccination Pulse
-----------------------------------------------------

Solve the Susceptible-Infected-Recovered (SIR) compartmental system:


.. math::

   \frac{dS}{dt} = -\beta \frac{S I}{N}, \qquad
   \frac{dI}{dt} = \beta \frac{S I}{N} - \gamma I, \qquad
   \frac{dR}{dt} = \gamma I


for total population :math:`N = 10\,000`, infection rate :math:`\beta = 0.45\text{ day}^{-1}`,
recovery rate :math:`\gamma = 0.12\text{ day}^{-1}`, and initial state
:math:`(S_0, I_0, R_0) = (9990, 10, 0)` over :math:`t \in [0, 120]\text{ days}`.
Verify exact population conservation :math:`S(t) + I(t) + R(t) = N` at every step,
determine the peak infected count and day of peak, and plot all three curves.

Exercise 9: Three-Body Gravitational Figure-Eight Choreography (Guided)
-----------------------------------------------------------------------

Simulate the famous planar three-body equal-mass figure-eight periodic orbit
discovered by Moore, Chenciner, and Montgomery using high-order ``Ode89``:


.. math::

   \ddot{\mathbf{r}}_i = \sum_{j \ne i} \frac{\mathbf{r}_j - \mathbf{r}_i}{\|\mathbf{r}_j - \mathbf{r}_i\|_2^3}, \qquad i = 1, 2, 3



.. code-block:: csharp

   // Step 1: Set up the 12-state first-order vector [x1, y1, x2, y2, x3, y3, vx1, vy1, vx2, vy2, vx3, vy3].

   // Step 2: Initialize Chenciner-Montgomery symmetric initial conditions:
   //         r1 = (-0.97000436, 0.24308753), r2 = -r1, r3 = (0, 0),
   //         v3 = (-0.93240737, -0.86473146), v1 = -0.5 * v3, v2 = -0.5 * v3.

   // Step 3: Integrate over three full periods [0, 3 * 6.32591398] using Ode89 with
   //         RelTol = 1e-12, AbsTol = 1e-14.

   // Step 4: Plot the overlapping figure-eight orbits of all three bodies and verify
   //         total linear momentum and energy conservation.


Exercise 10: Chemical Reaction Network (Brusselator Oscillations)
-----------------------------------------------------------------

The autocatalytic Brusselator model is governed by:


.. math::

   \frac{dx}{dt} = A + x^2 y - (B + 1)x, \qquad \frac{dy}{dt} = B x - x^2 y


With :math:`A = 1.0`, test both subcritical (:math:`B = 1.5`, stable spiral)
and supercritical (:math:`B = 3.0`, sustained Hopf limit cycle) regimes
over :math:`t \in [0, 50]` starting from :math:`(x_0, y_0) = (1.5, 3.0)` using
``Ode45``. Plot phase portraits for both cases side by side.

Exercise 11: Second-Order Damped Harmonic Oscillator Reduction (Guided)
-----------------------------------------------------------------------

Reduce the second-order mechanical vibration equation :math:`m \ddot{x} + c \dot{x} + k x = F_0 \cos(\omega t)`
into a 2-state first-order system :math:`\mathbf{y} = [x, \dot{x}]^T` and
compare underdamped, critically damped, and overdamped free responses.


.. code-block:: csharp

   // Step 1: Set mass m = 2.0 kg, stiffness k = 32.0 N/m (natural frequency omega_n = 4 rad/s),
   //         and unforced input F0 = 0.

   // Step 2: Define the state derivative Func<double, ColVec, ColVec> returning
   //         [y[1], -(c / m) * y[1] - (k / m) * y[0]].

   // Step 3: Solve with Ode45 on [0, 5] from initial state [1.0, 0.0] for three
   //         damping values: c = 2.0 (underdamped), c = 16.0 (critical), and c = 30.0 (overdamped).

   // Step 4: Plot x(t) for all three damping regimes on one figure with a legend.


Exercise 12: Duffing Nonlinear Oscillator and Jump Resonance
------------------------------------------------------------

A hardening Duffing oscillator obeys the forced second-order ODE:


.. math::

   \ddot{x} + \delta \dot{x} + \alpha x + \beta x^3 = \gamma \cos(\omega t)


With :math:`\delta = 0.2`, :math:`\alpha = -1.0`, :math:`\beta = 1.0`,
:math:`\gamma = 0.3`, and :math:`\omega = 1.2`, convert to a first-order system
and integrate over :math:`t \in [0, 150]` using ``Ode78``. Discard the initial
transient (:math:`t < 50`) and plot the Poincaré section by sampling
:math:`(x(t_k), \dot{x}(t_k))` at stroboscopic intervals :math:`t_k = \frac{2\pi k}{\omega}`.

Exercise 13: Fourth-Order Euler-Bernoulli Beam Initial Value Problem (Guided)
-----------------------------------------------------------------------------

Convert the fourth-order differential equation :math:`y^{(4)}(x) - 16 y(x) = 0`
into a 4-variable first-order system :math:`\mathbf{z} = [y, y', y'', y''']^T`
and solve over :math:`x \in [0, \pi]` with initial conditions
:math:`y(0) = 1, y'(0) = 0, y''(0) = -4, y'''(0) = 0`.


.. code-block:: csharp

   // Step 1: Write the 4-state derivative vector [z[1], z[2], z[3], 16.0 * z[0]].

   // Step 2: Integrate from x = 0 to x = pi using Ode56.

   // Step 3: Compare the numerical solution against the exact analytical solution
   //         y_exact(x) = cos(2x) and verify max error < 1e-11.


Exercise 14: Coupled Double Pendulum Chaotic Energy Conservation
----------------------------------------------------------------

Derive and implement the 4-state first-order equations of motion
:math:`[\theta_1, \theta_2, \omega_1, \omega_2]^T` for a planar double pendulum
with lengths :math:`L_1 = L_2 = 1.0\text{ m}`, masses :math:`m_1 = m_2 = 1.0\text{ kg}`,
and :math:`g = 9.81\text{ m/s}^2`. Released from rest at
:math:`(\theta_1(0), \theta_2(0)) = (2.2, 2.5)\text{ rad}`, integrate over
:math:`t \in [0, 20]\text{ s}` using ``Ode89`` and plot the relative total
mechanical energy error :math:`|E(t) - E(0)| / |E(0)|` over time.

Exercise 15: Stiff Decay — Explicit Ode45 vs. Stiff Ode43s (Guided)
-------------------------------------------------------------------

Demonstrate numerical stiffness on a linear test problem with widely separated
eigenvalues (:math:`\lambda_1 = -1000`, :math:`\lambda_2 = -1`):


.. math::

   \frac{dy}{dt} = -1000(y - \cos t) - \sin t, \qquad y(0) = 1, \qquad t \in [0, 2]


whose exact solution is the smooth slow manifold :math:`y(t) = \cos t`.


.. code-block:: csharp

   // Step 1: Define the stiff right-hand side f(t, y) = -1000.0 * (y - Cos(t)) - Sin(t).

   // Step 2: Solve on [0, 2] using explicit Ode45 and record step count and runtime.

   // Step 3: Solve the exact same problem using SepalSolver's stiff solver Ode43s
   //         (and compare with Ode32s and Ode85s).

   // Step 4: Print a table comparing step counts and accuracy against y_exact(t) = cos(t),
   //         explaining why A-stable/L-stable implicit stepping avoids the CFL stability restriction.


Exercise 16: Robertson Stiff Chemical Kinetics Problem
------------------------------------------------------

Solve Robertson's classic 3-species stiff autocatalytic reaction system over
six decades of time :math:`t \in [0, 10^5]`:


.. math::

   \begin{aligned}
   \dot{y}_1 &= -0.04 y_1 + 10^4 y_2 y_3 \\
   \dot{y}_2 &= 0.04 y_1 - 10^4 y_2 y_3 - 3 \times 10^7 y_2^2 \\
   \dot{y}_3 &= 3 \times 10^7 y_2^2
   \end{aligned}


with :math:`y(0) = [1, 0, 0]^T`. Use ``Ode43s`` and ``Ode85s``, verify mass
conservation :math:`y_1 + y_2 + y_3 = 1`, and plot :math:`y_1(t)`,
:math:`10^4 y_2(t)`, and :math:`y_3(t)` against :math:`\log_{10}(t)` on a
semilog-x axis.

Exercise 17: Van der Pol Oscillator in the Stiff Relaxation Regime (Guided)
---------------------------------------------------------------------------

As the nonlinearity parameter :math:`\mu` becomes large (:math:`\mu = 1000`),
the Van der Pol equation develops sharp relaxation spikes separated by slow
drift phases:


.. math::

   \dot{y}_1 = y_2, \qquad \dot{y}_2 = \mu(1 - y_1^2)y_2 - y_1



.. code-block:: csharp

   // Step 1: Set mu = 1000.0 and initial conditions y0 = [2.0, 0.0] on t in [0, 3000].

   // Step 2: Integrate using Ode32s, Ode43s, and Ode85s, supplying the analytical
   //         Jacobian matrix J(t, y) to accelerate Newton iterations.

   // Step 3: Plot y1(t) over [0, 3000] and zoom into one sharp transition spike
   //         to inspect adaptive step clustering.


Exercise 18: Stiff RLC Circuit with Rapid Switching Transient
-------------------------------------------------------------

A series RLC circuit has inductance :math:`L = 10^{-6}\text{ H}`, resistance
:math:`R = 100\text{ }\Omega`, and capacitance :math:`C = 10^{-3}\text{ F}`
(yielding time constants differing by 8 orders of magnitude), driven by a
smoothed step voltage :math:`V_{\text{in}}(t) = 10\tanh(10^5 t)`. Formulate the
2-state ODE for capacitor voltage :math:`v_C` and inductor current :math:`i_L`,
integrate over :math:`t \in [0, 0.5]\text{ s}` using ``Ode43s``, and capture both
the microsecond current spike and millisecond capacitor charging curve.

Exercise 19: Fully Implicit ODEs — Clairaut's Equation via Ode43i (Guided)
--------------------------------------------------------------------------

SepalSolver solves fully implicit differential equations :math:`F(t, y, y') = 0`
directly without explicit algebraic inversion using ``Ode32i``, ``Ode43i``,
and ``Ode85i``. Solve Clairaut's nonlinear implicit ODE:


.. math::

   F(t, y, y') = y - t y' - (y')^2 = 0



.. code-block:: csharp

   // Step 1: Define the implicit residual F(t, y, yp) = y - t * yp - yp * yp.

   // Step 2: Choose consistent initial conditions at t0 = 1.0: if slope c = 2.0,
   //         then y0 = c * t0 + c^2 = 6.0 and yp0 = 2.0 satisfies F(1, 6, 2) = 0.

   // Step 3: Integrate on [1, 5] using Ode43i and verify that the numerical trajectory
   //         matches the straight-line family y(t) = 2*t + 4 to within 1e-10.


Exercise 20: Implicit Nonlinear Pendulum in Cartesian Coordinates (Ode32i / Ode85i)
-----------------------------------------------------------------------------------

Consider the implicit differential equation :math:`(y')^3 + t y' - y = 0` with
consistent initial values :math:`t_0 = 2`, :math:`y(2) = 3`, :math:`y'(2) = 1`.
Integrate on :math:`t \in [2, 8]` using both ``Ode32i`` and ``Ode85i``, check
the implicit residual :math:`|F(t, y(t), y'(t))|` along the trajectory, and
compare against the parametric analytical curve :math:`t(p) = -3p^2 + \dots`
linear branch :math:`y(t) = t + 1`.

Exercise 21: Index-1 Differential-Algebraic Equation (DAE) Circuit (Guided)
---------------------------------------------------------------------------

Solve a semi-explicit Index-1 DAE describing a nonlinear diode-resistor-capacitor
network using SepalSolver's DAE solver family (``Ode32a``, ``Ode43a``, ``Ode85a``):


.. math::

   \begin{aligned}
   C \frac{dv_1}{dt} &= \frac{V_{\text{in}}(t) - v_1}{R_1} - I_s \left(e^{(v_1 - v_2)/V_T} - 1\right) \\
   0 &= I_s \left(e^{(v_1 - v_2)/V_T} - 1\right) - \frac{v_2}{R_2}
   \end{aligned}



.. code-block:: csharp

   // Step 1: Define the singular mass matrix M = diag(C, 0) where row 2 has a zero
   //         diagonal entry enforcing the algebraic Kirchhoff current constraint.

   // Step 2: Compute consistent initial voltage v2(0) from v1(0) = 0 using Fzero so
   //         the algebraic equation residual is zero at t = 0.

   // Step 3: Integrate over [0, 0.05] with Ode43a using V_in(t) = 5 * sin(200 * pi * t)
   //         and verify that the algebraic constraint residual stays below 1e-11.


Exercise 22: Index-2 DAE — Constrained Planar Slider-Crank Kinematics
---------------------------------------------------------------------

Model a rigid link of length :math:`L = 1.0\text{ m}` whose endpoints slide
along the :math:`x`- and :math:`y`-axes under gravity, formulated as an Index-2
Hessenberg DAE with algebraic velocity/position constraint :math:`x^2 + y^2 - L^2 = 0`
and Lagrange multiplier :math:`\lambda(t)`. Solve on :math:`t \in [0, 5]\text{ s}`
using ``Ode43a`` and ``Ode85a``, and monitor both constraint drift
:math:`|x^2 + y^2 - L^2|` and multiplier accuracy :math:`\lambda(t)`.

Exercise 23: Index-3 DAE — Cartesian Pendulum Without Index Reduction (Guided)
------------------------------------------------------------------------------

Solve the classic Index-3 pendulum DAE directly in Cartesian coordinates
:math:`(x, y, u, v, \lambda)` using SepalSolver's high-index DAE engine
(``Ode32a``, ``Ode43a``, ``Ode85a``):


.. math::

   \dot{x} = u, \quad \dot{y} = v, \quad \dot{u} = -\lambda x, \quad \dot{v} = -\lambda y - g, \quad 0 = x^2 + y^2 - L^2



.. code-block:: csharp

   // Step 1: Set L = 1.0, g = 9.81, and define the 5x5 mass matrix M = diag(1, 1, 1, 1, 0).

   // Step 2: Set consistent initial conditions at angle theta0 = pi / 3 from rest:
   //         x0 = L*sin(theta0), y0 = -L*cos(theta0), u0 = 0, v0 = 0, lambda0 = -g*y0 / L^2.

   // Step 3: Integrate over [0, 10] using Ode43a and Ode85a.

   // Step 4: Plot the position constraint error |x(t)^2 + y(t)^2 - L^2| and verify
   //         that it remains tightly bounded without artificial Baumgarte stabilization.


Exercise 24: Index-3 Two-Link Robotic Manipulator DAE
-----------------------------------------------------

Formulate the equations of motion for a constrained planar two-link pendulum
in redundant Cartesian coordinates :math:`(x_1, y_1, x_2, y_2)` subject to
two holonomic rod constraints :math:`x_1^2 + y_1^2 - L_1^2 = 0` and
:math:`(x_2 - x_1)^2 + (y_2 - y_1)^2 - L_2^2 = 0` with two algebraic tension
multipliers :math:`(\lambda_1, \lambda_2)`. Solve this 10-state Index-3 DAE on
:math:`t \in [0, 6]\text{ s}` using ``Ode85a`` and verify both rod length constraints.

Exercise 25: Linear Two-Point Boundary Value Problem via Shooting (Guided)
--------------------------------------------------------------------------

Solve the second-order two-point boundary value problem (BVP) using the shooting
method by pairing ``Ode45`` with ``Fzero``:


.. math::

   y''(x) + 4 y(x) = 4x, \qquad y(0) = 1, \qquad y(\pi / 4) = 2



.. code-block:: csharp

   // Step 1: Parameterize the unknown initial slope s = y'(0) and write a shooting
   //         residual function R(s) that integrates [y, y'] from x = 0 to x = pi / 4
   //         with initial state [1.0, s] and returns y(pi / 4) - 2.0.

   // Step 2: Use Fzero to find the exact root s* such that R(s*) = 0.

   // Step 3: Integrate once more with s* and compare against the exact analytical
   //         solution y_exact(x) = cos(2x) + (2 - pi/4)*sin(2x) + x.


Exercise 26: Nonlinear Cooling Fin BVP with Radiative Heat Loss
---------------------------------------------------------------

A cylindrical fin of length :math:`L = 1.0\text{ m}` loses heat to surroundings
via both convection and fourth-power thermal radiation, governed by the dimensionless
nonlinear BVP:


.. math::

   \frac{d^2\theta}{dx^2} - N_c \theta - N_r \theta^4 = 0, \qquad \theta(0) = 1, \qquad \theta'(1) = 0


With :math:`N_c = 1.5` and :math:`N_r = 0.8`, use the shooting method (``Ode56`` +
``Fzero``) to find the base heat-flux slope :math:`\theta'(0)` that satisfies
the insulated tip condition :math:`\theta'(1) = 0`, and plot :math:`\theta(x)`.

Exercise 27: Bratu Eigenvalue BVP and Dual Branches (Guided)
------------------------------------------------------------

Solve the nonlinear Bratu boundary value problem :math:`u''(x) + \lambda e^{u(x)} = 0`
on :math:`x \in [0, 1]` with :math:`u(0) = u(1) = 0` for :math:`\lambda = 2.0`.
Because two solutions exist for :math:`0 < \lambda < 3.51383`, shooting from
different initial slopes :math:`s = u'(0)` uncovers both branches.


.. code-block:: csharp

   // Step 1: Write the shooting residual R(s) = u(1; s) using Ode45 on [0, 1] with
   //         initial state [0.0, s].

   // Step 2: Plot R(s) for s in [0, 12] to observe the two distinct zero crossings.

   // Step 3: Call Fzero on two separate brackets (around s ~ 1.2 and s ~ 8.3) to
   //         compute both the lower and upper Bratu solution profiles and plot them.


Exercise 28: Falkner-Skan Boundary Layer BVP on a Semi-Infinite Domain
----------------------------------------------------------------------

In fluid mechanics, laminar boundary-layer flow over a wedge satisfies the
third-order nonlinear Falkner-Skan equation:


.. math::

   f'''(\eta) + f(\eta) f''(\eta) + \beta \left(1 - [f'(\eta)]^2\right) = 0


subject to :math:`f(0) = 0`, :math:`f'(0) = 0`, and asymptotic freestream condition
:math:`f'(\eta_\infty) = 1` truncated at :math:`\eta_\infty = 8.0`. For the Blasius
flat-plate case (:math:`\beta = 0`), use shooting (``Ode67`` + ``Fzero``) to determine
the wall shear stress parameter :math:`f''(0) \approx 0.332057` and plot the
velocity profile :math:`f'(\eta)`.

Exercise 29: Retarded Delay Differential Equation and Method of Steps (Guided)
------------------------------------------------------------------------------

Solve the linear constant-delay differential equation with constant history
:math:`y(t) = 1` for :math:`t \le 0` using ``Dde23`` and ``Dde45``:


.. math::

   y'(t) = -y(t - 1), \qquad y(t) = 1 \text{ for } t \le 0, \qquad t \in [0, 5]



.. code-block:: csharp

   // Step 1: Define the delay lag tau = [1.0] and constant history function hist(t) = 1.0.

   // Step 2: Define the DDE right-hand side f(t, y, Z) = -Z[0], where Z[0] holds y(t - 1).

   // Step 3: Solve on [0, 5] using both Dde23 and Dde45, then verify the piecewise
   //         analytical solution on [0, 1] (y = 1 - t) and [1, 2] (y = 1 - t + (t-1)^2 / 2).

   // Step 4: Inspect the derivative discontinuity (breaking point) at t = 1.


Exercise 30: Hutchinson's Delayed Logistic Population Model
-----------------------------------------------------------

When carrying-capacity feedback in population dynamics experiences a maturation
delay :math:`\tau`, the logistic equation becomes Hutchinson's DDE:


.. math::

   \frac{dN}{dt} = r N(t) \left(1 - \frac{N(t - \tau)}{K}\right), \qquad N(t) = N_0 \text{ for } t \le 0


With :math:`r = 1.8`, :math:`K = 100`, :math:`\tau = 1.0`, and :math:`N_0 = 20`,
integrate over :math:`t \in [0, 25]` using ``Dde45``. Compare against the
undelayed (:math:`\tau = 0`) logistic curve and show how delay induces sustained
oscillatory cycles when :math:`r \tau > \pi / 2`.

Exercise 31: Mackey-Glass Chaotic Delay Differential Equation (Guided)
----------------------------------------------------------------------

The Mackey-Glass equation models physiological blood cell production with
feedback delay :math:`\tau`, transitioning from periodic oscillations to
infinite-dimensional chaos as :math:`\tau` increases:


.. math::

   \frac{dx}{dt} = \frac{\beta x(t - \tau)}{1 + [x(t - \tau)]^n} - \gamma x(t)



.. code-block:: csharp

   // Step 1: Set beta = 0.2, gamma = 0.1, n = 10, delay tau = 17.0, and constant
   //         history x(t) = 1.2 for t <= 0.

   // Step 2: Integrate over t in [0, 300] using Dde45.

   // Step 3: Plot x(t) vs. t in panel 1 and the delayed phase-space attractor
   //         x(t - tau) vs. x(t) for t >= 50 in panel 2.


Exercise 32: Multi-Delay SIR Epidemic Model with Temporary Immunity
-------------------------------------------------------------------

Model an infectious disease with two discrete delays: an incubation delay
:math:`\tau_1 = 3\text{ days}` and a waning-immunity delay :math:`\tau_2 = 20\text{ days}`:


.. math::

   \begin{aligned}
   \dot{S}(t) &= -\beta S(t) I(t - \tau_1) + \gamma I(t - \tau_2) \\
   \dot{I}(t) &= \beta S(t) I(t - \tau_1) - \gamma I(t) \\
   \dot{R}(t) &= \gamma I(t) - \gamma I(t - \tau_2)
   \end{aligned}


Using ``Dde45`` with lags ``[3.0, 20.0]``, :math:`\beta = 0.35`, :math:`\gamma = 0.15`,
and constant pre-outbreak history :math:`(S, I, R) = (0.99, 0.01, 0.0)` for
:math:`t \le 0`, simulate over :math:`t \in [0, 120]\text{ days}` and plot the
recurrent epidemic waves.

Exercise 33: Stiff Delay Differential Equation with Dde43s (Guided)
-------------------------------------------------------------------

When a delayed feedback system also contains fast reaction or damping time
scales, explicit DDE solvers become step-size limited. Use SepalSolver's
stiff DDE solver ``Dde43s`` on a stiff delayed relaxation system:


.. math::

   \begin{aligned}
   \dot{y}_1(t) &= -500 y_1(t) + 500 y_2(t - 0.5) + \sin(t) \\
   \dot{y}_2(t) &= y_1(t) - y_2(t)
   \end{aligned}



.. code-block:: csharp

   // Step 1: Set lag tau = [0.5] and constant history [0.0, 1.0] for t <= 0.

   // Step 2: Solve on t in [0, 10] using both explicit Dde45 and stiff Dde43s.

   // Step 3: Compare step counts and wall-clock execution time between Dde45 and Dde43s,
   //         and plot both state trajectories.


Exercise 34: Regenerative Machine-Tool Chatter Stability
--------------------------------------------------------

Machine-tool vibration (chatter) during metal cutting is governed by a
second-order DDE where the cutting force depends on the chip thickness
modulated by the tool position one spindle revolution earlier (:math:`\tau = 60 / \Omega`):


.. math::

   \ddot{x}(t) + 2\zeta\omega_n \dot{x}(t) + \omega_n^2 x(t) = -\frac{k_c}{m}\left[x(t) - x(t - \tau)\right]


With :math:`\omega_n = 150\text{ rad/s}`, :math:`\zeta = 0.03`, :math:`m = 1.0\text{ kg}`,
and spindle delay :math:`\tau = 0.05\text{ s}`, simulate an initial impulse
using ``Dde45`` for cutting stiffness :math:`k_c = 1500\text{ N/m}` (stable decay)
versus :math:`k_c = 4500\text{ N/m}` (unstable chatter growth).

Exercise 35: Animated Double Pendulum Motion in PlotLib (Guided)
----------------------------------------------------------------

Bring dynamical systems to life by creating a real-time frame-by-frame
animation of a swinging double pendulum using ``Ode78`` and ``PlotLib``.


.. code-block:: csharp

   // Step 1: Integrate the double pendulum equations over t in [0, 15] using Ode78
   //         and interpolate or sample states onto a uniform 30 FPS time grid (dt = 1/30).

   // Step 2: Compute Cartesian joint coordinates:
   //         x1 = L1 * sin(theta1), y1 = -L1 * cos(theta1),
   //         x2 = x1 + L2 * sin(theta2), y2 = y1 - L2 * cos(theta2).

   // Step 3: Inside an animation loop over each time frame, update the rod segments
   //         [(0,0) -> (x1,y1) -> (x2,y2)], bob markers, and a fading trail of the last
   //         60 positions of bob 2 with fixed axis limits [-2.2, 2.2] x [-2.2, 2.2].


Exercise 36: Animated Three-Body Choreographic Orbit
----------------------------------------------------

Using the figure-eight initial conditions from Exercise 9 (or a Lagrange
equilateral triangle orbit), integrate the three-body equations with ``Ode89``
and animate the three celestial bodies moving along their trajectories with
trailing orbital paths and velocity vectors.

Exercise 37: Animated Coupled Spring-Mass Normal Modes (Guided)
---------------------------------------------------------------

Simulate and animate a 3-mass, 4-spring linear chain clamped between two rigid
walls at :math:`x = 0` and :math:`x = 4L`:


.. math::

   m \ddot{u}_i = k (u_{i+1} - 2 u_i + u_{i-1}), \qquad i = 1, 2, 3, \quad u_0 = u_4 = 0



.. code-block:: csharp

   // Step 1: Set m = 1.0, k = 10.0, equilibrium spacing L = 2.0, and integrate the
   //         6-state system over t in [0, 20] using Ode45 from u(0) = [0.6, 0.0, -0.4].

   // Step 2: Resample onto a uniform animation grid with 25 frames per second.

   // Step 3: Animate the three masses oscillating horizontally along y = 0 connected
   //         by zig-zag spring segments between the left wall (x = 0) and right wall (x = 8).


Exercise 38: Animated Chua's Double-Scroll Electronic Chaos Attractor
---------------------------------------------------------------------

Chua's circuit is a minimal autonomous electronic oscillator exhibiting a
double-scroll strange attractor:


.. math::

   \dot{x} = \alpha\left(y - x - h(x)\right), \qquad
   \dot{y} = x - y + z, \qquad
   \dot{z} = -\beta y


where :math:`h(x) = m_1 x + \frac{1}{2}(m_0 - m_1)(|x + 1| - |x - 1|)`.
Using :math:`\alpha = 15.6`, :math:`\beta = 28.0`, :math:`m_0 = -1.143`, and
:math:`m_1 = -0.714`, integrate over :math:`t \in [0, 60]` with ``Ode67`` and
animate the trajectory tracing out both scrolls in the :math:`(x, y)` plane
with a moving head marker.

Exercise 39: Animated Inverted Pendulum Cart Stabilization (Guided)
-------------------------------------------------------------------

Simulate and animate a cart-pole system stabilized upright (:math:`\theta = 0`)
by a state-feedback PD/LQR controller :math:`F = -K [x, \dot{x}, \theta, \dot{\theta}]^T`
using ``Ode45`` and ``PlotLib``.


.. code-block:: csharp

   // Step 1: Define cart mass M = 1.5 kg, pole mass m = 0.2 kg, half-length l = 0.5 m,
   //         and feedback gain row vector K = [-2.0, -3.5, 35.0, 8.0].

   // Step 2: Integrate the nonlinear cart-pole ODEs with control force F = -K * state
   //         from an initial disturbance theta(0) = 0.35 rad over t in [0, 6] using Ode45.

   // Step 3: Animate the moving rectangular cart along the track (y = 0) and the
   //         attached pole pivoting upright as the controller damps out the sway.


Exercise 40: Comprehensive ODE / DAE / DDE Solver Selection Matrix
------------------------------------------------------------------

Build a unified diagnostic benchmark suite that solves five representative
problems using the appropriate SepalSolver engine and prints a consolidated
summary table of solver name, problem class, step count, wall-clock runtime,
and terminal verification error:
1. High-accuracy non-stiff orbital dynamics (``Ode89``)
2. Stiff chemical kinetics (``Ode85s``)
3. Implicit differential equation (``Ode43i``)
4. Index-3 constrained mechanical DAE (``Ode85a``)
5. Delayed chaotic feedback dynamics (``Dde45``)

Conclude with a concise engineering decision guide explaining when to select
explicit, stiff, implicit, DAE, or DDE solvers in SepalSolver.


Exercise
========


Exercises: Solution of Nonlinear System
=======================================

These exercises test your mastery of scalar root-finding (`Fzero`), coupled
nonlinear algebraic systems (`Fsolve`), parameterized equations, matrix
equations, finite-difference versus analytical Jacobians, and large sparse
nonlinear systems covered in Chapter 7.

Exercise 1: Scalar Root-Finding with Fzero and Bracketing (Guided)
------------------------------------------------------------------

Solve the transcendental equation :math:`f(x) = e^{-x} - \sin(x) = 0` on the
interval :math:`x \in [0, 4]` using SepalSolver's scalar root finder ``Fzero``.


.. code-block:: csharp

   // Step 1: Plot f(x) = exp(-x) - sin(x) over [0, 4] using PlotLib to visually
   //         locate the two positive roots.

   // Step 2: Call Fzero with a bracketing interval [0.0, 1.0] to find the first root,
   //         and [3.0, 4.0] to find the second root.

   // Step 3: Print both roots and verify that |f(x)| < 1e-13 at each solution.


Exercise 2: Colebrook-White Pipe Friction Factor
------------------------------------------------

In turbulent pipe flow, the Darcy friction factor :math:`f` satisfies the
implicit Colebrook-White equation:


.. math::

   \frac{1}{\sqrt{f}} = -2.0 \log_{10}\left(\frac{\varepsilon / D}{3.7} + \frac{2.51}{Re \sqrt{f}}\right)


For relative roughness :math:`\varepsilon / D = 0.0015` and Reynolds number
:math:`Re = 2.5 \times 10^5`, use ``Fzero`` on the bracket :math:`[0.005, 0.1]`
to compute :math:`f`, and compare your result against the explicit Haaland
approximation.

Exercise 3: Comparing Fzero and Fsolve on a Scalar Problem (Guided)
-------------------------------------------------------------------

Understand the algorithmic differences between bracketed 1D root-finding
(``Fzero``) and general multidimensional trust-region / Newton solvers (``Fsolve``)
on a polynomial with multiple roots.


.. math::

   g(x) = x^3 - 6x^2 + 11x - 6 = (x - 1)(x - 2)(x - 3)



.. code-block:: csharp

   // Step 1: Solve g(x) = 0 using Fzero with bracket [1.5, 2.5] to isolate x = 2.

   // Step 2: Solve the same equation using Fsolve starting from x0 = 1.6, and again
   //         starting from x0 = 2.4.

   // Step 3: Compare the iteration counts and observe how Fzero guarantees staying
   //         inside the bracket whereas Fsolve follows local slope direction.


Exercise 4: Solving a 2x2 Coupled Nonlinear System with Fsolve
--------------------------------------------------------------

Find the intersections of the unit circle and an exponential curve:


.. math::

   \begin{cases}
   x^2 + y^2 - 4 = 0 \\
   e^x + y - 1 = 0
   \end{cases}


Use ``Fsolve`` from two distinct initial guesses—:math:`(x_0, y_0) = (-1.8, 0.8)`
and :math:`(x_0, y_0) = (1.0, -1.7)`—to recover both real intersection points,
and verify that the residual norm :math:`\|F(x, y)\|_2 < 10^{-12}` at each root.

Exercise 5: Rosenbrock Banana System and Initial Guess Sensitivity (Guided)
---------------------------------------------------------------------------

Solve the classic 2-variable Rosenbrock system, which features a narrow curved
valley that challenges standard Newton iterations:


.. math::

   F_1(x, y) = 1 - x, \qquad F_2(x, y) = 10(y - x^2)



.. code-block:: csharp

   // Step 1: Define the vector residual function F(ColVec v) returning [1 - v[0], 10 * (v[1] - v[0]^2)].

   // Step 2: Call Fsolve starting from a poor initial guess v0 = [-1.2, 1.0].

   // Step 3: Print the converged solution (expected [1.0, 1.0]), final residual norm,
   //         and total function evaluations.


Exercise 6: Multidimensional Powell Singular System
---------------------------------------------------

Solve Powell's four-variable nonlinear system where the Jacobian becomes
singular at the root :math:`x^* = (0, 0, 0, 0)^T`:


.. math::

   \begin{aligned}
   F_1(x) &= x_1 + 10 x_2 \\
   F_2(x) &= \sqrt{5}(x_3 - x_4) \\
   F_3(x) &= (x_2 - 2 x_3)^2 \\
   F_4(x) &= \sqrt{10}(x_1 - x_4)^2
   \end{aligned}


Run ``Fsolve`` from :math:`x_0 = (3, -1, 0, 1)^T` and examine why convergence
slows down to linear order near the degenerate root compared to quadratic
convergence on non-singular systems.

Exercise 7: Parameterized Nonlinear Equations — Parameter Sweep (Guided)
------------------------------------------------------------------------

Solve a parameterized nonlinear equation across a sweep of operating values
without duplicating solver code, using C# closures or parameterized function
handles passed to ``Fsolve``.


.. math::

   \begin{cases}
   x_1 + x_2 - \alpha = 0 \\
   x_1^2 + x_2^2 - \beta = 0
   \end{cases}



.. code-block:: csharp

   // Step 1: Fix beta = 25.0 and define a parameter array alphaValues = [1.0, 3.0, 5.0, 7.0].

   // Step 2: Inside a loop over alpha, pass a closure F(x) capturing the current 'alpha'
   //         and 'beta' into Fsolve using initial guess [4.0, 1.0].

   // Step 3: Print a table of (alpha, x1, x2) and verify x1^2 + x2^2 == 25.0 for each case.


Exercise 8: Flash Vapor-Liquid Equilibrium (Rachford-Rice Equation)
-------------------------------------------------------------------

In chemical and petroleum process simulation, the vapor fraction :math:`\psi \in [0, 1]`
of a 4-component hydrocarbon mixture with feed mole fractions
:math:`z = [0.25, 0.35, 0.25, 0.15]` and equilibrium K-values
:math:`K = [3.2, 1.4, 0.65, 0.22]` satisfies the Rachford-Rice equation:


.. math::

   f(\psi) = \sum_{i=1}^{4} \frac{z_i (K_i - 1)}{1 + \psi (K_i - 1)} = 0


Solve for :math:`\psi` using ``Fzero`` on :math:`[0, 1]`, then compute the
resulting liquid mole fractions :math:`x_i` and vapor mole fractions :math:`y_i = K_i x_i`,
verifying that :math:`\sum x_i = \sum y_i = 1`.

Exercise 9: Solving Nonlinear Matrix Equations via Fsolve (Guided)
------------------------------------------------------------------

Compute the matrix square root :math:`X` of a positive-definite :math:`3 \times 3`
matrix :math:`A` by solving the nonlinear matrix equation :math:`X^2 - A = 0`
using ``Fsolve``.


.. math::

   F(X) = X^2 - A = 0, \qquad A = \begin{bmatrix} 5 & 2 & 1 \\ 2 & 6 & 2 \\ 1 & 2 & 7 \end{bmatrix}



.. code-block:: csharp

   // Step 1: Define the 3x3 symmetric positive-definite Matrix A.

   // Step 2: Write a residual mapping that reshapes a 9-element ColVec into a 3x3
   //         Matrix X, computes R = X * X - A, and flattens R back to a 9-element ColVec.

   // Step 3: Call Fsolve starting from the flattened 3x3 identity matrix Eye(3).

   // Step 4: Reshape the converged solution into Matrix X and verify ||X * X - A||_F < 1e-12.


Exercise 10: Continuous-Time Algebraic Riccati Matrix Equation
--------------------------------------------------------------

In optimal LQR control theory, the stabilizing feedback gain depends on the
symmetric positive-definite solution :math:`P` of the continuous-time
algebraic Riccati equation:


.. math::

   A^T P + P A - P B R^{-1} B^T P + Q = 0


For :math:`A = \begin{bmatrix} 0 & 1 \\ -2 & -3 \end{bmatrix}`,
:math:`B = \begin{bmatrix} 0 \\ 1 \end{bmatrix}`, :math:`Q = I_2`, and
:math:`R = [1]`, formulate the matrix residual for ``Fsolve`` starting from
:math:`P_0 = I_2`, solve for :math:`P`, and verify that the closed-loop matrix
:math:`A - B R^{-1} B^T P` has eigenvalues with strictly negative real parts.

Exercise 11: Finite-Difference Jacobian Step-Size Trade-Off (Guided)
--------------------------------------------------------------------

When analytical derivatives are unavailable, ``Fsolve`` approximates the
Jacobian :math:`J_{ij} = \frac{\partial F_i}{\partial x_j}` via forward
finite differences :math:`\frac{F_i(x + h e_j) - F_i(x)}{h}`. Explore the
balance between truncation error and floating-point cancellation across
different step sizes :math:`h`.


.. code-block:: csharp

   // Step 1: Define a nonlinear vector function F(x) in R^3, e.g.:
   //         F0 = sin(x0 * x1) + x2^2, F1 = exp(x0) - cos(x1 * x2), F2 = x0^3 + x1 - 2*x2.

   // Step 2: Compute the exact analytical Jacobian matrix J_exact at x = [1.0, 0.5, -0.8].

   // Step 3: Loop over step sizes h in { 1e-1, 1e-4, 1e-8, 1e-12, 1e-15 }, compute the
   //         forward-difference Jacobian J_fd, and print ||J_fd - J_exact||_F.

   // Step 4: Confirm that minimum error occurs near h ~ sqrt(eps_mach) ~ 1.5e-8.


Exercise 12: Supplying an Analytical Jacobian to Accelerate Fsolve
------------------------------------------------------------------

Consider a 10-variable coupled nonlinear system:


.. math::

   F_i(x) = (3 - 2x_i)x_i - x_{i-1} - 2x_{i+1} + 1 = 0, \qquad i = 1, \dots, 10


with boundary conventions :math:`x_0 = x_{11} = 0`. Solve this system twice
from :math:`x_0 = -\mathbf{1}_{10}`: first using default finite-difference
Jacobians, and second supplying the exact analytical Jacobian function.
Compare total residual function evaluations and wall-clock execution time.

Exercise 13: Large Sparse Nonlinear System — Dense vs. Sparse Jacobian (Guided)
-------------------------------------------------------------------------------

Discretize the 1D nonlinear Bratu boundary-value problem
:math:`u''(x) + \lambda e^{u(x)} = 0` on :math:`x \in [0, 1]` with
:math:`u(0) = u(1) = 0` and :math:`\lambda = 2.0` on an interior grid of
:math:`N = 400` nodes:


.. math::

   F_i(u) = \frac{u_{i-1} - 2u_i + u_{i+1}}{h^2} + \lambda e^{u_i} = 0, \qquad i = 1, \dots, N



.. code-block:: csharp

   // Step 1: Set N = 400, h = 1.0 / (N + 1), lambda = 2.0, and initial guess u0 = zeros(N, 1).

   // Step 2: Implement the residual function F(u) returning a ColVec of length N.

   // Step 3: Solve using Fsolve without sparsity information and measure elapsed time
   //         with Stopwatch.

   // Step 4: Supply the tridiagonal sparsity pattern (SparseMatrix) to Fsolve, re-solve,
   //         and record the speedup achieved by sparse Jacobian coloring/factorization.


Exercise 14: Sparsity Pattern Exploitation via Graph Coloring
-------------------------------------------------------------

For a 1D tridiagonal nonlinear system of size :math:`N = 1000`, explain why
exploiting the tridiagonal sparsity pattern reduces the number of residual
evaluations required to assemble a finite-difference Jacobian from :math:`1000`
evaluations per Newton step down to just :math:`3` evaluations per Newton step.
Verify this experimentally in SepalSolver by timing ``Fsolve`` with a
tridiagonal ``SparseMatrix`` sparsity pattern on :math:`N = 1000`.

Exercise 15: Large Sparse Analytical Jacobian for 2D Nonlinear Diffusion (Guided)
---------------------------------------------------------------------------------

Solve a 2D steady-state nonlinear reaction-diffusion equation
:math:`-\nabla^2 u + u^3 = f(x, y)` on the unit square :math:`[0, 1]^2` with
homogeneous Dirichlet boundary conditions on a :math:`40 \times 40` interior
grid (:math:`N = 1600` unknowns).


.. code-block:: csharp

   // Step 1: Build the 1600x1600 sparse 5-point discrete Laplacian matrix L and right-hand
   //         side source vector f where f(x, y) = 10 * sin(pi * x) * sin(pi * y).

   // Step 2: Define the nonlinear residual F(u) = L * u + u.^3 - f.

   // Step 3: Define the analytical sparse Jacobian J(u) = L + spdiags(3 * u.^2, 0, N, N).

   // Step 4: Solve F(u) = 0 with Fsolve using your analytical sparse Jacobian, verify
   //         ||F(u)||_inf < 1e-11, and plot the 2D solution field.


Exercise 16: Multi-Node Hydraulic Pipe Network Flow Balancing
-------------------------------------------------------------

A looped water distribution network has 5 junctions and 7 pipes. The head loss
across pipe :math:`k` carrying volumetric flow rate :math:`Q_k` obeys the
Darcy-Weisbach nonlinear resistance law :math:`\Delta H_k = R_k Q_k |Q_k|`.
Formulate the coupled system of nodal mass-conservation equations
(:math:`\sum Q_{\text{in}} - \sum Q_{\text{out}} = D_j`) and loop energy
conservation equations (:math:`\sum_{\text{loop}} R_k Q_k |Q_k| = 0`), solve
for all 7 pipe flow rates using ``Fsolve``, and verify loop closure residuals.

Exercise 17: Chemical Equilibrium of High-Temperature Gas Dissociation (Guided)
-------------------------------------------------------------------------------

Compute the equilibrium mole fractions :math:`(y_{\text{CO}_2}, y_{\text{CO}}, y_{\text{O}_2}, y_{\text{N}_2})`
of dissociating combustion gases at :math:`T = 2500\text{ K}` and :math:`P = 5\text{ atm}`
by solving the nonlinear equilibrium constant and atom-balance equations.


.. code-block:: csharp

   // Step 1: Write the 4 nonlinear residual equations combining the equilibrium
   //         relation K_p = (y_CO * sqrt(y_O2 * P)) / y_CO2, mole fraction sum
   //         y_CO2 + y_CO + y_O2 + y_N2 = 1, and C/O/N elemental conservation balances.

   // Step 2: Initialize a physically positive starting vector y0 = [0.1, 0.05, 0.05, 0.8].

   // Step 3: Solve using Fsolve and print all four equilibrium mole fractions.


Exercise 18: Inverse Kinematics of a 3-Link Planar Robotic Arm
--------------------------------------------------------------

A 3-link planar manipulator has link lengths :math:`L_1 = 1.2\text{ m}`,
:math:`L_2 = 0.9\text{ m}`, and :math:`L_3 = 0.5\text{ m}`. Its end-effector
pose :math:`(x_e, y_e, \phi_e)` is given by:


.. math::

   \begin{aligned}
   x_e &= L_1 \cos\theta_1 + L_2 \cos(\theta_1 + \theta_2) + L_3 \cos(\theta_1 + \theta_2 + \theta_3) \\
   y_e &= L_1 \sin\theta_1 + L_2 \sin(\theta_1 + \theta_2) + L_3 \sin(\theta_1 + \theta_2 + \theta_3) \\
   \phi_e &= \theta_1 + \theta_2 + \theta_3
   \end{aligned}


Use ``Fsolve`` to find joint angles :math:`(\theta_1, \theta_2, \theta_3)` that
place the end-effector at target pose :math:`(x_e, y_e, \phi_e) = (1.6, 1.1, \pi / 6)`,
and discover both the "elbow-up" and "elbow-down" configurations using two
distinct initial guesses.

Exercise 19: Homotopy Continuation for Difficult Nonlinear Systems (Guided)
---------------------------------------------------------------------------

When ``Fsolve`` diverges from a distant initial guess on a strongly nonlinear
problem, parameter continuation (homotopy) gradually deforms an easy system
:math:`G(x) = 0` into the target system :math:`F(x) = 0`:


.. math::

   H(x, \tau) = (1 - \tau) G(x) + \tau F(x) = 0, \qquad \tau \in [0, 1]



.. code-block:: csharp

   // Step 1: Define a difficult target system F(x) (such as Bratu's problem near
   //         the turning point lambda = 3.4) and an easy linear system G(x) = x - x_easy.

   // Step 2: Loop over homotopy parameter tau = 0.0, 0.2, 0.4, 0.6, 0.8, 1.0, using
   //         the converged solution from step (k-1) as the initial guess for step k.

   // Step 3: Verify that continuation converges smoothly at tau = 1.0 even when
   //         direct Fsolve from x_easy fails.


Exercise 20: Benchmark Comparison — Newton, Broyden, and Trust-Region Fsolve
----------------------------------------------------------------------------

Construct a benchmark suite of three nonlinear systems of dimension
:math:`n = 25`: (1) Trigonometric system, (2) Extended Powell singular
system, and (3) Discrete boundary-value system. Solve each system using
SepalSolver's ``Fsolve`` across multiple initial-guess scaling factors
(:math:`1\times, 5\times, 20\times` standard starting vector), recording
convergence success rate, iteration count, and final :math:`\|F(x)\|_2`.


Exercises: Solution of Nonlinear System
=======================================

These exercises test your mastery of scalar root-finding (`Fzero`), coupled
nonlinear algebraic systems (`Fsolve`), parameterized equations, matrix
equations, finite-difference versus analytical Jacobians, and large sparse
nonlinear systems covered in Chapter 7.

Exercise 1: Scalar Root-Finding with Fzero and Bracketing (Guided)
------------------------------------------------------------------

Solve the transcendental equation :math:`f(x) = e^{-x} - \sin(x) = 0` on the
interval :math:`x \in [0, 4]` using SepalSolver's scalar root finder ``Fzero``.


.. code-block:: csharp

   // Step 1: Plot f(x) = exp(-x) - sin(x) over [0, 4] using PlotLib to visually
   //         locate the two positive roots.

   // Step 2: Call Fzero with a bracketing interval [0.0, 1.0] to find the first root,
   //         and [3.0, 4.0] to find the second root.

   // Step 3: Print both roots and verify that |f(x)| < 1e-13 at each solution.


Exercise 2: Colebrook-White Pipe Friction Factor
------------------------------------------------

In turbulent pipe flow, the Darcy friction factor :math:`f` satisfies the
implicit Colebrook-White equation:


.. math::

   \frac{1}{\sqrt{f}} = -2.0 \log_{10}\left(\frac{\varepsilon / D}{3.7} + \frac{2.51}{Re \sqrt{f}}\right)


For relative roughness :math:`\varepsilon / D = 0.0015` and Reynolds number
:math:`Re = 2.5 \times 10^5`, use ``Fzero`` on the bracket :math:`[0.005, 0.1]`
to compute :math:`f`, and compare your result against the explicit Haaland
approximation.

Exercise 3: Comparing Fzero and Fsolve on a Scalar Problem (Guided)
-------------------------------------------------------------------

Understand the algorithmic differences between bracketed 1D root-finding
(``Fzero``) and general multidimensional trust-region / Newton solvers (``Fsolve``)
on a polynomial with multiple roots.


.. math::

   g(x) = x^3 - 6x^2 + 11x - 6 = (x - 1)(x - 2)(x - 3)



.. code-block:: csharp

   // Step 1: Solve g(x) = 0 using Fzero with bracket [1.5, 2.5] to isolate x = 2.

   // Step 2: Solve the same equation using Fsolve starting from x0 = 1.6, and again
   //         starting from x0 = 2.4.

   // Step 3: Compare the iteration counts and observe how Fzero guarantees staying
   //         inside the bracket whereas Fsolve follows local slope direction.


Exercise 4: Solving a 2x2 Coupled Nonlinear System with Fsolve
--------------------------------------------------------------

Find the intersections of the unit circle and an exponential curve:


.. math::

   \begin{cases}
   x^2 + y^2 - 4 = 0 \\
   e^x + y - 1 = 0
   \end{cases}


Use ``Fsolve`` from two distinct initial guesses—:math:`(x_0, y_0) = (-1.8, 0.8)`
and :math:`(x_0, y_0) = (1.0, -1.7)`—to recover both real intersection points,
and verify that the residual norm :math:`\|F(x, y)\|_2 < 10^{-12}` at each root.

Exercise 5: Rosenbrock Banana System and Initial Guess Sensitivity (Guided)
---------------------------------------------------------------------------

Solve the classic 2-variable Rosenbrock system, which features a narrow curved
valley that challenges standard Newton iterations:


.. math::

   F_1(x, y) = 1 - x, \qquad F_2(x, y) = 10(y - x^2)



.. code-block:: csharp

   // Step 1: Define the vector residual function F(ColVec v) returning [1 - v[0], 10 * (v[1] - v[0]^2)].

   // Step 2: Call Fsolve starting from a poor initial guess v0 = [-1.2, 1.0].

   // Step 3: Print the converged solution (expected [1.0, 1.0]), final residual norm,
   //         and total function evaluations.


Exercise 6: Multidimensional Powell Singular System
---------------------------------------------------

Solve Powell's four-variable nonlinear system where the Jacobian becomes
singular at the root :math:`x^* = (0, 0, 0, 0)^T`:


.. math::

   \begin{aligned}
   F_1(x) &= x_1 + 10 x_2 \\
   F_2(x) &= \sqrt{5}(x_3 - x_4) \\
   F_3(x) &= (x_2 - 2 x_3)^2 \\
   F_4(x) &= \sqrt{10}(x_1 - x_4)^2
   \end{aligned}


Run ``Fsolve`` from :math:`x_0 = (3, -1, 0, 1)^T` and examine why convergence
slows down to linear order near the degenerate root compared to quadratic
convergence on non-singular systems.

Exercise 7: Parameterized Nonlinear Equations — Parameter Sweep (Guided)
------------------------------------------------------------------------

Solve a parameterized nonlinear equation across a sweep of operating values
without duplicating solver code, using C# closures or parameterized function
handles passed to ``Fsolve``.


.. math::

   \begin{cases}
   x_1 + x_2 - \alpha = 0 \\
   x_1^2 + x_2^2 - \beta = 0
   \end{cases}



.. code-block:: csharp

   // Step 1: Fix beta = 25.0 and define a parameter array alphaValues = [1.0, 3.0, 5.0, 7.0].

   // Step 2: Inside a loop over alpha, pass a closure F(x) capturing the current 'alpha'
   //         and 'beta' into Fsolve using initial guess [4.0, 1.0].

   // Step 3: Print a table of (alpha, x1, x2) and verify x1^2 + x2^2 == 25.0 for each case.


Exercise 8: Flash Vapor-Liquid Equilibrium (Rachford-Rice Equation)
-------------------------------------------------------------------

In chemical and petroleum process simulation, the vapor fraction :math:`\psi \in [0, 1]`
of a 4-component hydrocarbon mixture with feed mole fractions
:math:`z = [0.25, 0.35, 0.25, 0.15]` and equilibrium K-values
:math:`K = [3.2, 1.4, 0.65, 0.22]` satisfies the Rachford-Rice equation:


.. math::

   f(\psi) = \sum_{i=1}^{4} \frac{z_i (K_i - 1)}{1 + \psi (K_i - 1)} = 0


Solve for :math:`\psi` using ``Fzero`` on :math:`[0, 1]`, then compute the
resulting liquid mole fractions :math:`x_i` and vapor mole fractions :math:`y_i = K_i x_i`,
verifying that :math:`\sum x_i = \sum y_i = 1`.

Exercise 9: Solving Nonlinear Matrix Equations via Fsolve (Guided)
------------------------------------------------------------------

Compute the matrix square root :math:`X` of a positive-definite :math:`3 \times 3`
matrix :math:`A` by solving the nonlinear matrix equation :math:`X^2 - A = 0`
using ``Fsolve``.


.. math::

   F(X) = X^2 - A = 0, \qquad A = \begin{bmatrix} 5 & 2 & 1 \\ 2 & 6 & 2 \\ 1 & 2 & 7 \end{bmatrix}



.. code-block:: csharp

   // Step 1: Define the 3x3 symmetric positive-definite Matrix A.

   // Step 2: Write a residual mapping that reshapes a 9-element ColVec into a 3x3
   //         Matrix X, computes R = X * X - A, and flattens R back to a 9-element ColVec.

   // Step 3: Call Fsolve starting from the flattened 3x3 identity matrix Eye(3).

   // Step 4: Reshape the converged solution into Matrix X and verify ||X * X - A||_F < 1e-12.


Exercise 10: Continuous-Time Algebraic Riccati Matrix Equation
--------------------------------------------------------------

In optimal LQR control theory, the stabilizing feedback gain depends on the
symmetric positive-definite solution :math:`P` of the continuous-time
algebraic Riccati equation:


.. math::

   A^T P + P A - P B R^{-1} B^T P + Q = 0


For :math:`A = \begin{bmatrix} 0 & 1 \\ -2 & -3 \end{bmatrix}`,
:math:`B = \begin{bmatrix} 0 \\ 1 \end{bmatrix}`, :math:`Q = I_2`, and
:math:`R = [1]`, formulate the matrix residual for ``Fsolve`` starting from
:math:`P_0 = I_2`, solve for :math:`P`, and verify that the closed-loop matrix
:math:`A - B R^{-1} B^T P` has eigenvalues with strictly negative real parts.

Exercise 11: Finite-Difference Jacobian Step-Size Trade-Off (Guided)
--------------------------------------------------------------------

When analytical derivatives are unavailable, ``Fsolve`` approximates the
Jacobian :math:`J_{ij} = \frac{\partial F_i}{\partial x_j}` via forward
finite differences :math:`\frac{F_i(x + h e_j) - F_i(x)}{h}`. Explore the
balance between truncation error and floating-point cancellation across
different step sizes :math:`h`.


.. code-block:: csharp

   // Step 1: Define a nonlinear vector function F(x) in R^3, e.g.:
   //         F0 = sin(x0 * x1) + x2^2, F1 = exp(x0) - cos(x1 * x2), F2 = x0^3 + x1 - 2*x2.

   // Step 2: Compute the exact analytical Jacobian matrix J_exact at x = [1.0, 0.5, -0.8].

   // Step 3: Loop over step sizes h in { 1e-1, 1e-4, 1e-8, 1e-12, 1e-15 }, compute the
   //         forward-difference Jacobian J_fd, and print ||J_fd - J_exact||_F.

   // Step 4: Confirm that minimum error occurs near h ~ sqrt(eps_mach) ~ 1.5e-8.


Exercise 12: Supplying an Analytical Jacobian to Accelerate Fsolve
------------------------------------------------------------------

Consider a 10-variable coupled nonlinear system:


.. math::

   F_i(x) = (3 - 2x_i)x_i - x_{i-1} - 2x_{i+1} + 1 = 0, \qquad i = 1, \dots, 10


with boundary conventions :math:`x_0 = x_{11} = 0`. Solve this system twice
from :math:`x_0 = -\mathbf{1}_{10}`: first using default finite-difference
Jacobians, and second supplying the exact analytical Jacobian function.
Compare total residual function evaluations and wall-clock execution time.

Exercise 13: Large Sparse Nonlinear System — Dense vs. Sparse Jacobian (Guided)
-------------------------------------------------------------------------------

Discretize the 1D nonlinear Bratu boundary-value problem
:math:`u''(x) + \lambda e^{u(x)} = 0` on :math:`x \in [0, 1]` with
:math:`u(0) = u(1) = 0` and :math:`\lambda = 2.0` on an interior grid of
:math:`N = 400` nodes:


.. math::

   F_i(u) = \frac{u_{i-1} - 2u_i + u_{i+1}}{h^2} + \lambda e^{u_i} = 0, \qquad i = 1, \dots, N



.. code-block:: csharp

   // Step 1: Set N = 400, h = 1.0 / (N + 1), lambda = 2.0, and initial guess u0 = zeros(N, 1).

   // Step 2: Implement the residual function F(u) returning a ColVec of length N.

   // Step 3: Solve using Fsolve without sparsity information and measure elapsed time
   //         with Stopwatch.

   // Step 4: Supply the tridiagonal sparsity pattern (SparseMatrix) to Fsolve, re-solve,
   //         and record the speedup achieved by sparse Jacobian coloring/factorization.


Exercise 14: Sparsity Pattern Exploitation via Graph Coloring
-------------------------------------------------------------

For a 1D tridiagonal nonlinear system of size :math:`N = 1000`, explain why
exploiting the tridiagonal sparsity pattern reduces the number of residual
evaluations required to assemble a finite-difference Jacobian from :math:`1000`
evaluations per Newton step down to just :math:`3` evaluations per Newton step.
Verify this experimentally in SepalSolver by timing ``Fsolve`` with a
tridiagonal ``SparseMatrix`` sparsity pattern on :math:`N = 1000`.

Exercise 15: Large Sparse Analytical Jacobian for 2D Nonlinear Diffusion (Guided)
---------------------------------------------------------------------------------

Solve a 2D steady-state nonlinear reaction-diffusion equation
:math:`-\nabla^2 u + u^3 = f(x, y)` on the unit square :math:`[0, 1]^2` with
homogeneous Dirichlet boundary conditions on a :math:`40 \times 40` interior
grid (:math:`N = 1600` unknowns).


.. code-block:: csharp

   // Step 1: Build the 1600x1600 sparse 5-point discrete Laplacian matrix L and right-hand
   //         side source vector f where f(x, y) = 10 * sin(pi * x) * sin(pi * y).

   // Step 2: Define the nonlinear residual F(u) = L * u + u.^3 - f.

   // Step 3: Define the analytical sparse Jacobian J(u) = L + spdiags(3 * u.^2, 0, N, N).

   // Step 4: Solve F(u) = 0 with Fsolve using your analytical sparse Jacobian, verify
   //         ||F(u)||_inf < 1e-11, and plot the 2D solution field.


Exercise 16: Multi-Node Hydraulic Pipe Network Flow Balancing
-------------------------------------------------------------

A looped water distribution network has 5 junctions and 7 pipes. The head loss
across pipe :math:`k` carrying volumetric flow rate :math:`Q_k` obeys the
Darcy-Weisbach nonlinear resistance law :math:`\Delta H_k = R_k Q_k |Q_k|`.
Formulate the coupled system of nodal mass-conservation equations
(:math:`\sum Q_{\text{in}} - \sum Q_{\text{out}} = D_j`) and loop energy
conservation equations (:math:`\sum_{\text{loop}} R_k Q_k |Q_k| = 0`), solve
for all 7 pipe flow rates using ``Fsolve``, and verify loop closure residuals.

Exercise 17: Chemical Equilibrium of High-Temperature Gas Dissociation (Guided)
-------------------------------------------------------------------------------

Compute the equilibrium mole fractions :math:`(y_{\text{CO}_2}, y_{\text{CO}}, y_{\text{O}_2}, y_{\text{N}_2})`
of dissociating combustion gases at :math:`T = 2500\text{ K}` and :math:`P = 5\text{ atm}`
by solving the nonlinear equilibrium constant and atom-balance equations.


.. code-block:: csharp

   // Step 1: Write the 4 nonlinear residual equations combining the equilibrium
   //         relation K_p = (y_CO * sqrt(y_O2 * P)) / y_CO2, mole fraction sum
   //         y_CO2 + y_CO + y_O2 + y_N2 = 1, and C/O/N elemental conservation balances.

   // Step 2: Initialize a physically positive starting vector y0 = [0.1, 0.05, 0.05, 0.8].

   // Step 3: Solve using Fsolve and print all four equilibrium mole fractions.


Exercise 18: Inverse Kinematics of a 3-Link Planar Robotic Arm
--------------------------------------------------------------

A 3-link planar manipulator has link lengths :math:`L_1 = 1.2\text{ m}`,
:math:`L_2 = 0.9\text{ m}`, and :math:`L_3 = 0.5\text{ m}`. Its end-effector
pose :math:`(x_e, y_e, \phi_e)` is given by:


.. math::

   \begin{aligned}
   x_e &= L_1 \cos\theta_1 + L_2 \cos(\theta_1 + \theta_2) + L_3 \cos(\theta_1 + \theta_2 + \theta_3) \\
   y_e &= L_1 \sin\theta_1 + L_2 \sin(\theta_1 + \theta_2) + L_3 \sin(\theta_1 + \theta_2 + \theta_3) \\
   \phi_e &= \theta_1 + \theta_2 + \theta_3
   \end{aligned}


Use ``Fsolve`` to find joint angles :math:`(\theta_1, \theta_2, \theta_3)` that
place the end-effector at target pose :math:`(x_e, y_e, \phi_e) = (1.6, 1.1, \pi / 6)`,
and discover both the "elbow-up" and "elbow-down" configurations using two
distinct initial guesses.

Exercise 19: Homotopy Continuation for Difficult Nonlinear Systems (Guided)
---------------------------------------------------------------------------

When ``Fsolve`` diverges from a distant initial guess on a strongly nonlinear
problem, parameter continuation (homotopy) gradually deforms an easy system
:math:`G(x) = 0` into the target system :math:`F(x) = 0`:


.. math::

   H(x, \tau) = (1 - \tau) G(x) + \tau F(x) = 0, \qquad \tau \in [0, 1]



.. code-block:: csharp

   // Step 1: Define a difficult target system F(x) (such as Bratu's problem near
   //         the turning point lambda = 3.4) and an easy linear system G(x) = x - x_easy.

   // Step 2: Loop over homotopy parameter tau = 0.0, 0.2, 0.4, 0.6, 0.8, 1.0, using
   //         the converged solution from step (k-1) as the initial guess for step k.

   // Step 3: Verify that continuation converges smoothly at tau = 1.0 even when
   //         direct Fsolve from x_easy fails.


Exercise 20: Benchmark Comparison — Newton, Broyden, and Trust-Region Fsolve
----------------------------------------------------------------------------

Construct a benchmark suite of three nonlinear systems of dimension
:math:`n = 25`: (1) Trigonometric system, (2) Extended Powell singular
system, and (3) Discrete boundary-value system. Solve each system using
SepalSolver's ``Fsolve`` across multiple initial-guess scaling factors
(:math:`1\times, 5\times, 20\times` standard starting vector), recording
convergence success rate, iteration count, and final :math:`\|F(x)\|_2`.


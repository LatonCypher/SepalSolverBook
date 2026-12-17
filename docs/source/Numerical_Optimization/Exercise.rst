
Exercises: Numerical Optimization
=================================

These 20 exercises test your mastery of Linear Programming (``Linprog``),
Mixed-Integer Linear Programming (``Intlinprog``), unconstrained and
constrained nonlinear optimization (``Fmincon``), unconstrained curve fitting
(``Lsqcurvefit``), and constrained curve fitting covered in Chapter 10.

Exercise 1: Two-Variable Production Linear Program (Guided)
-----------------------------------------------------------

A specialty chemical plant produces two grades of solvent, :math:`x_1` and
:math:`x_2` (in kiloliters/day), subject to reactor capacity, feedstock supply,
and blending limits:


.. math::

   \max_{x_1, x_2} \; 40 x_1 + 65 x_2 \quad \text{subject to} \quad
   \begin{cases}
   2 x_1 + 3 x_2 \le 120 \\
   4 x_1 + 2 x_2 \le 140 \\
   x_1 + x_2 \le 45 \\
   x_1, x_2 \ge 0
   \end{cases}



.. code-block:: csharp

   // Step 1: Rewrite the maximization objective as a minimization problem:
   //         ColVec f = [-40.0, -65.0].

   // Step 2: Assemble the 3x2 linear inequality matrix A and right-hand-side vector b,
   //         along with lower bounds lb = [0.0, 0.0].

   // Step 3: Solve using Linprog(f, A, b, null, null, lb, null) and print the optimal
   //         production rates (x1, x2) and maximum daily profit.

   // Step 4: Evaluate A * x - b to identify which constraints are active (binding) at
   //         the optimal vertex.


Exercise 2: Diet / Feed-Blending LP with Equality and Inequality Constraints
----------------------------------------------------------------------------

Formulate and solve a minimum-cost livestock feed mix combining four raw
ingredients (corn, soybean meal, limestone, and mineral premix) with unit
costs :math:`c = [0.22, 0.48, 0.08, 1.35]\text{ \$/kg}`. The total batch weight
must equal exactly :math:`100\text{ kg}` (:math:`\sum x_i = 100`), protein
content must be at least :math:`18\%`, calcium must lie between :math:`0.8\%`
and :math:`1.2\%`, and mineral premix must not exceed :math:`3\text{ kg}`.
Solve using ``Linprog`` and verify that all equality and inequality bounds
are satisfied to within :math:`10^{-12}`.

Exercise 3: Transportation Network Flow Optimization (Guided)
-------------------------------------------------------------

Minimize total shipping cost across a distribution network with 2 supply
warehouses (capacities :math:`[300, 450]` units) and 3 regional retail hubs
(demands :math:`[200, 250, 300]` units).


.. math::

   \min_{x_{ij} \ge 0} \sum_{i=1}^{2} \sum_{j=1}^{3} c_{ij} x_{ij}, \qquad
   C = \begin{bmatrix} 4.5 & 6.2 & 8.0 \\ 5.8 & 3.9 & 5.1 \end{bmatrix}



.. code-block:: csharp

   // Step 1: Flatten the 6 decision variables [x11, x12, x13, x21, x22, x23]^T
   //         and build the cost vector f = [4.5, 6.2, 8.0, 5.8, 3.9, 5.1].

   // Step 2: Construct the 5x6 equality constraint matrix Aeq enforcing supply row
   //         sums and demand column sums, with beq = [300, 450, 200, 250, 300]^T.

   // Step 3: Solve with Linprog and verify that total shipped volume equals 750 units
   //         with strictly non-negative allocations.


Exercise 4: Knapsack Problem via Binary Integer Programming (Intlinprog)
------------------------------------------------------------------------

An engineering expedition can carry at most :math:`W_{\max} = 22\text{ kg}` of
diagnostic equipment selected from 8 candidate instruments with weights
:math:`w = [4, 7, 5, 3, 8, 6, 2, 9]\text{ kg}` and scientific utility scores
:math:`v = [15, 28, 19, 12, 34, 23, 9, 36]`. Formulate a binary Mixed-Integer
Linear Program using ``Intlinprog`` with ``intcon = [0, 1, 2, 3, 4, 5, 6, 7]``,
lower bounds ``0``, and upper bounds ``1`` to maximize total utility, and
compare the integer optimum against the continuous LP relaxation.

Exercise 5: Generator Unit Commitment with Fixed Startup Costs (Guided)
-----------------------------------------------------------------------

Schedule three power generators to meet a grid load demand of :math:`D = 180\text{ MW}`.
Each generator :math:`i \in \{1, 2, 3\}` has a binary commitment variable
:math:`u_i \in \{0, 1\}` (incurring fixed startup cost :math:`F_i`) and a
continuous output :math:`p_i \in [P_{\min,i} u_i, P_{\max,i} u_i]` (incurring
variable fuel cost :math:`c_i p_i`):


.. math::

   \min_{p, u} \sum_{i=1}^{3} \left(c_i p_i + F_i u_i\right) \quad \text{s.t.} \quad
   \sum_{i=1}^{3} p_i = 180, \quad P_{\min,i} u_i \le p_i \le P_{\max,i} u_i, \quad u_i \in \{0, 1\}



.. code-block:: csharp

   // Step 1: Order decision variables as x = [p1, p2, p3, u1, u2, u3]^T, with variable
   //         costs c = [22, 28, 35] $/MWh and startup costs F = [400, 250, 150] $.

   // Step 2: Specify integer indices intcon = [3, 4, 5] with bounds [0, 1] for u_i,
   //         and encode semi-continuous linking inequalities p_i - Pmax_i * u_i <= 0
   //         and -p_i + Pmin_i * u_i <= 0 for Pmin = [40, 30, 20], Pmax = [120, 100, 80].

   // Step 3: Solve using Intlinprog and print which generators are committed and their
   //         optimal MW dispatch levels.


Exercise 6: Facility Location and Customer Assignment MILP
----------------------------------------------------------

A logistics company evaluates 3 candidate depot sites (fixed opening costs
:math:`[1200, 1500, 1000]`) to serve 4 customer zones (demands :math:`[80, 110, 90, 70]`).
Each open depot has capacity :math:`200` units, and unit transport costs from
depot :math:`i` to customer :math:`j` are given by a :math:`3 \times 4` matrix.
Formulate the coupled binary facility-opening and continuous shipment MILP,
solve with ``Intlinprog``, and report which depots open and the total system cost.

Exercise 7: Unconstrained Rosenbrock Optimization and Gradient Norm (Guided)
----------------------------------------------------------------------------

Minimize the classic non-convex 2D Rosenbrock banana function using SepalSolver's
nonlinear optimizer (``Fmincon``) with empty constraints:


.. math::

   \min_{x, y} f(x, y) = (1 - x)^2 + 100(y - x^2)^2



.. code-block:: csharp

   // Step 1: Define the scalar objective function Func<ColVec, double> f = v =>
   //         Pow(1.0 - v[0], 2) + 100.0 * Pow(v[1] - v[0] * v[0], 2).

   // Step 2: Run Fmincon starting from initial guess v0 = [-1.2, 1.0] with no bounds
   //         or linear/nonlinear constraints.

   // Step 3: Verify convergence to [1.0, 1.0] and check that the numerical gradient
   //         norm ||grad f(x*)||_2 is below 1e-8.


Exercise 8: Multi-Start Global Search on the Himmelblau Function
----------------------------------------------------------------

Himmelblau's function :math:`f(x, y) = (x^2 + y - 11)^2 + (x + y^2 - 7)^2`
possesses four identical global minima where :math:`f(x^*, y^*) = 0`. Launch
unconstrained ``Fmincon`` from a :math:`4 \times 4` grid of 16 starting points
across :math:`[-4, 4]^2`, cluster the converged solutions, and verify that all
four distinct global minimizers are recovered.

Exercise 9: Constrained Nonlinear Optimization with Fmincon (Guided)
--------------------------------------------------------------------

Minimize a quadratic objective subject to both a nonlinear circular inequality
constraint and a linear equality constraint using ``Fmincon``:


.. math::

   \min_{x_1, x_2} \; (x_1 - 2)^2 + (x_2 - 3)^2 \quad \text{s.t.} \quad
   \begin{cases}
   x_1^2 + x_2^2 \le 4 \\
   x_1 + x_2 = 2
   \end{cases}



.. code-block:: csharp

   // Step 1: Define the objective f(x) = (x[0] - 2)^2 + (x[1] - 3)^2.

   // Step 2: Define the linear equality Aeq = [1, 1], beq = [2], and the nonlinear
   //         inequality constraint c(x) = [x[0]^2 + x[1]^2 - 4] <= 0.

   // Step 3: Solve using Fmincon from feasible guess x0 = [1.0, 1.0] and verify
   //         both constraint satisfaction and objective value at the boundary optimum.


Exercise 10: Minimum-Weight Tubular Column Design (Engineering NLP)
-------------------------------------------------------------------

Design a hollow cylindrical steel column of length :math:`L = 2.5\text{ m}` to
support an axial compressive load :math:`P = 250\text{ kN}` without yielding
or Euler buckling, minimizing total material mass:


.. math::

   \min_{d, t} \; \rho \pi L d t \quad \text{s.t.} \quad
   \begin{cases}
   \frac{P}{\pi d t} \le \sigma_y \\
   P \le \frac{\pi^3 E d^3 t}{8 L^2} \\
   2.0\text{ cm} \le d \le 14.0\text{ cm}, \quad 0.2\text{ cm} \le t \le 0.8\text{ cm}
   \end{cases}


Using :math:`E = 207\text{ GPa}`, :math:`\sigma_y = 250\text{ MPa}`, and
:math:`\rho = 7850\text{ kg/m}^3`, solve for optimal mean diameter :math:`d` and
wall thickness :math:`t` via ``Fmincon`` and check which constraints are active.

Exercise 11: Polynomial vs. Fourier Curve Fitting Comparison (Guided)
---------------------------------------------------------------------

Compare global polynomial regression against discrete Fourier series fitting
on a periodic square-wave signal over :math:`x \in [-\pi, \pi]`, observing
boundary overshoot (Runge vs. Gibbs phenomena).


.. code-block:: csharp

   // Step 1: Generate 150 sample points x on [-pi, pi] and evaluate the square wave
   //         y = Sign(Sin(x)) + 0.05 * noise.

   // Step 2: Fit a degree-10 polynomial model and a 5-harmonic Fourier model
   //         a0 + sum_{k=1}^5 (a_k cos(k*x) + b_k sin(k*x)) via linear least squares.

   // Step 3: Plot both fitted curves against the noisy square wave in PlotLib and
   //         compare their root-mean-square errors (RMSE).


Exercise 12: Bi-Exponential Decay Curve Fitting and Ill-Conditioning
--------------------------------------------------------------------

Generate 80 synthetic measurements on :math:`t \in [0, 10]` from the bi-exponential
model :math:`y(t) = 4.5 e^{-1.8 t} + 2.0 e^{-0.25 t} + \varepsilon`, where
:math:`\varepsilon \sim \mathcal{N}(0, 0.05^2)`. Fit the four parameters
:math:`[A_1, \lambda_1, A_2, \lambda_2]` using ``Lsqcurvefit`` from two initial
guesses—one well-separated (:math:`[5, 2, 2, 0.3]`) and one near-degenerate
(:math:`[3, 0.8, 3, 0.7]`)—and compare parameter recovery accuracy and residual norms.

Exercise 13: Nonlinear Regression with 95% Confidence Shading (Guided)
----------------------------------------------------------------------

Fit a sigmoidal dose-response curve (Hill / logistic model) to noisy assay
measurements and propagate parameter covariance to plot 95% prediction/confidence
bands:


.. math::

   y(x; \theta) = \theta_1 + \frac{\theta_2 - \theta_1}{1 + \left(\frac{\theta_3}{x}\right)^{\theta_4}}



.. code-block:: csharp

   // Step 1: Generate 35 log-spaced concentrations x in [0.01, 100] and noisy responses
   //         using true parameters theta = [0.1, 1.0, 2.5, 1.8] with Gaussian noise.

   // Step 2: Fit theta_hat using Lsqcurvefit and compute the Jacobian J at theta_hat
   //         along with residual variance s^2 = ||r||^2 / (n - p).

   // Step 3: Estimate parameter covariance Cov = s^2 * Inv(J^T * J) and pointwise
   //         standard error se(x) = sqrt(diag(J_grid * Cov * J_grid^T)).

   // Step 4: Plot the data points, fitted sigmoidal curve, and shaded +/- 1.96 * se(x)
   //         confidence band using PlotLib.


Exercise 14: Michaelis-Menten Enzyme Kinetics Parameter Estimation
------------------------------------------------------------------

Reaction velocity :math:`v` as a function of substrate concentration :math:`[S]`
follows :math:`v([S]) = \frac{V_{\max} [S]}{K_m + [S]}`. Given 12 experimental
measurements of :math:`([S], v)` with heteroscedastic noise, compare direct
nonlinear curve fitting via ``Lsqcurvefit`` against classical Lineweaver-Burk
double-reciprocal linear regression (:math:`1/v` vs. :math:`1/[S]`), demonstrating
why nonlinear least squares avoids severe error distortion at low concentrations.

Exercise 15: Box-Constrained Curve Fitting for Physical Positivity (Guided)
---------------------------------------------------------------------------

Fit a three-component Gaussian mixture spectrum to noisy spectroscopy peaks
while enforcing strict lower and upper box bounds so amplitudes, peak centers,
and widths remain physically valid:


.. math::

   S(\lambda) = \sum_{k=1}^{3} A_k \exp\left(-\frac{(\lambda - \mu_k)^2}{2\sigma_k^2}\right)



.. code-block:: csharp

   // Step 1: Generate a synthetic spectrum over wavelength lambda in [400, 700] nm
   //         composed of three overlapping Gaussian peaks plus measurement noise.

   // Step 2: Set box bounds enforcing A_k >= 0, distinct non-overlapping wavelength
   //         intervals for mu_1, mu_2, mu_3, and sigma_k in [5, 50] nm.

   // Step 3: Fit all 9 parameters using bounded Lsqcurvefit / Fmincon and plot the
   //         total fitted spectrum alongside the three individual component peaks.


Exercise 16: Curve Fitting with Linear Inequality Ordering Constraints
----------------------------------------------------------------------

When fitting a multi-exponential decay model :math:`y(t) = \sum_{k=1}^{3} c_k e^{-r_k t}`,
label-switching symmetry causes solver ambiguity unless decay rates are ordered
:math:`r_1 \ge r_2 + 0.2` and :math:`r_2 \ge r_3 + 0.2` with :math:`r_3 \ge 0.05`.
Encode these linear inequality constraints :math:`A \theta \le b` and non-negative
weights :math:`c_k \ge 0`, fit a noisy 3-exponential dataset, and verify the
KKT complementarity condition :math:`\mu_i (A_i \theta^* - b_i) = 0` at the solution.

Exercise 17: Damped Harmonic Oscillator Fit with Nonlinear Energy-Decay Bounds (Guided)
---------------------------------------------------------------------------------------

Fit a damped sinusoidal vibration signal :math:`y(t) = A e^{-\zeta \omega_n t}\cos(\omega_d t + \phi)`
where :math:`\omega_d = \omega_n \sqrt{1 - \zeta^2}`, subject to a nonlinear
inequality constraint capping the maximum initial kinetic-plus-potential energy
:math:`\frac{1}{2} A^2 \omega_n^2 \le E_{\max}` and damping ratio :math:`0 < \zeta < 1`.


.. code-block:: csharp

   // Step 1: Simulate noisy accelerometer measurements on t in [0, 8] s with true
   //         parameters A = 2.5, zeta = 0.08, omega_n = 4.5, phi = 0.4.

   // Step 2: Formulate the nonlinear least-squares objective sum((y_model(t) - y_data)^2)
   //         and nonlinear inequality constraint c(theta) = 0.5 * A^2 * omega_n^2 - 60.0 <= 0.

   // Step 3: Solve using Fmincon and plot the fitted damped oscillation against data.


Exercise 18: Equality-Constrained Spline / Trajectory Fitting
-------------------------------------------------------------

Fit a degree-5 polynomial trajectory :math:`x(t) = \sum_{k=0}^{5} c_k t^k` to
30 noisy position sensor readings over :math:`t \in [0, 4]\text{ s}`, subject
to exact linear equality constraints enforcing start and end positions and
zero terminal velocities: :math:`x(0) = 0`, :math:`x(4) = 10`,
:math:`\dot{x}(0) = 0`, and :math:`\dot{x}(4) = 0`. Formulate the equality
system :math:`A_{\text{eq}} c = b_{\text{eq}}`, solve via constrained least
squares / ``Fmincon``, and verify that boundary residuals vanish to machine precision.

Exercise 19: Markowitz Mean-Variance Portfolio Optimization (Guided)
--------------------------------------------------------------------

Compute the efficient frontier of a 5-asset investment portfolio with expected
annual returns :math:`\mu` and covariance matrix :math:`\Sigma` by minimizing
portfolio variance subject to a target return :math:`R_{\text{target}}`, full
capital allocation, and no short-selling:


.. math::

   \min_{w} \; \frac{1}{2} w^T \Sigma w \quad \text{s.t.} \quad
   \sum_{i=1}^{5} w_i = 1, \quad \mu^T w \ge R_{\text{target}}, \quad w_i \ge 0



.. code-block:: csharp

   // Step 1: Define expected return vector mu = [0.06, 0.09, 0.12, 0.15, 0.18] and
   //         a 5x5 symmetric positive-definite covariance matrix Sigma.

   // Step 2: Sweep R_target across 20 evenly spaced values from 0.06 to 0.18, solving
   //         each quadratic program with Fmincon.

   // Step 3: Plot the Markowitz efficient frontier (expected return mu^T w vs.
   //         portfolio volatility sqrt(w^T Sigma w)) using PlotLib.


Exercise 20: Reservoir Production Optimization Under Facility Gas Constraints
-----------------------------------------------------------------------------

An oil and gas field operates 6 producing wells whose oil rates :math:`q_{o,i}`,
associated gas rates :math:`q_{g,i} = \text{GOR}_i \, q_{o,i}`, and water rates
:math:`q_{w,i} = \text{WOR}_i \, q_{o,i}` depend on choke/allocation fractions
:math:`x_i \in [0, 1]` with quadratic pressure-interference decline:


.. math::

   q_{o,i}(x_i) = Q_{\max,i} \left(x_i - 0.25 x_i^2\right)


Maximize total field oil production :math:`\sum_{i=1}^{6} q_{o,i}(x_i)` using
``Fmincon`` subject to total separator liquid handling capacity
:math:`\sum (q_{o,i} + q_{w,i}) \le L_{\max}` and total compressor/flare gas
limit :math:`\sum q_{g,i} \le G_{\max}`. Print optimal well allocations, total
oil rate, and shadow prices (Lagrange multipliers) on the facility constraints.


Exercises: Numerical Optimization
=================================

These 20 exercises test your mastery of Linear Programming (``Linprog``),
Mixed-Integer Linear Programming (``Intlinprog``), unconstrained and
constrained nonlinear optimization (``Fmincon``), unconstrained curve fitting
(``Lsqcurvefit``), and constrained curve fitting covered in Chapter 10.

Exercise 1: Two-Variable Production Linear Program (Guided)
-----------------------------------------------------------

A specialty chemical plant produces two grades of solvent, :math:`x_1` and
:math:`x_2` (in kiloliters/day), subject to reactor capacity, feedstock supply,
and blending limits:


.. math::

   \max_{x_1, x_2} \; 40 x_1 + 65 x_2 \quad \text{subject to} \quad
   \begin{cases}
   2 x_1 + 3 x_2 \le 120 \\
   4 x_1 + 2 x_2 \le 140 \\
   x_1 + x_2 \le 45 \\
   x_1, x_2 \ge 0
   \end{cases}



.. code-block:: csharp

   // Step 1: Rewrite the maximization objective as a minimization problem:
   //         ColVec f = [-40.0, -65.0].

   // Step 2: Assemble the 3x2 linear inequality matrix A and right-hand-side vector b,
   //         along with lower bounds lb = [0.0, 0.0].

   // Step 3: Solve using Linprog(f, A, b, null, null, lb, null) and print the optimal
   //         production rates (x1, x2) and maximum daily profit.

   // Step 4: Evaluate A * x - b to identify which constraints are active (binding) at
   //         the optimal vertex.


Exercise 2: Diet / Feed-Blending LP with Equality and Inequality Constraints
----------------------------------------------------------------------------

Formulate and solve a minimum-cost livestock feed mix combining four raw
ingredients (corn, soybean meal, limestone, and mineral premix) with unit
costs :math:`c = [0.22, 0.48, 0.08, 1.35]\text{ \$/kg}`. The total batch weight
must equal exactly :math:`100\text{ kg}` (:math:`\sum x_i = 100`), protein
content must be at least :math:`18\%`, calcium must lie between :math:`0.8\%`
and :math:`1.2\%`, and mineral premix must not exceed :math:`3\text{ kg}`.
Solve using ``Linprog`` and verify that all equality and inequality bounds
are satisfied to within :math:`10^{-12}`.

Exercise 3: Transportation Network Flow Optimization (Guided)
-------------------------------------------------------------

Minimize total shipping cost across a distribution network with 2 supply
warehouses (capacities :math:`[300, 450]` units) and 3 regional retail hubs
(demands :math:`[200, 250, 300]` units).


.. math::

   \min_{x_{ij} \ge 0} \sum_{i=1}^{2} \sum_{j=1}^{3} c_{ij} x_{ij}, \qquad
   C = \begin{bmatrix} 4.5 & 6.2 & 8.0 \\ 5.8 & 3.9 & 5.1 \end{bmatrix}



.. code-block:: csharp

   // Step 1: Flatten the 6 decision variables [x11, x12, x13, x21, x22, x23]^T
   //         and build the cost vector f = [4.5, 6.2, 8.0, 5.8, 3.9, 5.1].

   // Step 2: Construct the 5x6 equality constraint matrix Aeq enforcing supply row
   //         sums and demand column sums, with beq = [300, 450, 200, 250, 300]^T.

   // Step 3: Solve with Linprog and verify that total shipped volume equals 750 units
   //         with strictly non-negative allocations.


Exercise 4: Knapsack Problem via Binary Integer Programming (Intlinprog)
------------------------------------------------------------------------

An engineering expedition can carry at most :math:`W_{\max} = 22\text{ kg}` of
diagnostic equipment selected from 8 candidate instruments with weights
:math:`w = [4, 7, 5, 3, 8, 6, 2, 9]\text{ kg}` and scientific utility scores
:math:`v = [15, 28, 19, 12, 34, 23, 9, 36]`. Formulate a binary Mixed-Integer
Linear Program using ``Intlinprog`` with ``intcon = [0, 1, 2, 3, 4, 5, 6, 7]``,
lower bounds ``0``, and upper bounds ``1`` to maximize total utility, and
compare the integer optimum against the continuous LP relaxation.

Exercise 5: Generator Unit Commitment with Fixed Startup Costs (Guided)
-----------------------------------------------------------------------

Schedule three power generators to meet a grid load demand of :math:`D = 180\text{ MW}`.
Each generator :math:`i \in \{1, 2, 3\}` has a binary commitment variable
:math:`u_i \in \{0, 1\}` (incurring fixed startup cost :math:`F_i`) and a
continuous output :math:`p_i \in [P_{\min,i} u_i, P_{\max,i} u_i]` (incurring
variable fuel cost :math:`c_i p_i`):


.. math::

   \min_{p, u} \sum_{i=1}^{3} \left(c_i p_i + F_i u_i\right) \quad \text{s.t.} \quad
   \sum_{i=1}^{3} p_i = 180, \quad P_{\min,i} u_i \le p_i \le P_{\max,i} u_i, \quad u_i \in \{0, 1\}



.. code-block:: csharp

   // Step 1: Order decision variables as x = [p1, p2, p3, u1, u2, u3]^T, with variable
   //         costs c = [22, 28, 35] $/MWh and startup costs F = [400, 250, 150] $.

   // Step 2: Specify integer indices intcon = [3, 4, 5] with bounds [0, 1] for u_i,
   //         and encode semi-continuous linking inequalities p_i - Pmax_i * u_i <= 0
   //         and -p_i + Pmin_i * u_i <= 0 for Pmin = [40, 30, 20], Pmax = [120, 100, 80].

   // Step 3: Solve using Intlinprog and print which generators are committed and their
   //         optimal MW dispatch levels.


Exercise 6: Facility Location and Customer Assignment MILP
----------------------------------------------------------

A logistics company evaluates 3 candidate depot sites (fixed opening costs
:math:`[1200, 1500, 1000]`) to serve 4 customer zones (demands :math:`[80, 110, 90, 70]`).
Each open depot has capacity :math:`200` units, and unit transport costs from
depot :math:`i` to customer :math:`j` are given by a :math:`3 \times 4` matrix.
Formulate the coupled binary facility-opening and continuous shipment MILP,
solve with ``Intlinprog``, and report which depots open and the total system cost.

Exercise 7: Unconstrained Rosenbrock Optimization and Gradient Norm (Guided)
----------------------------------------------------------------------------

Minimize the classic non-convex 2D Rosenbrock banana function using SepalSolver's
nonlinear optimizer (``Fmincon``) with empty constraints:


.. math::

   \min_{x, y} f(x, y) = (1 - x)^2 + 100(y - x^2)^2



.. code-block:: csharp

   // Step 1: Define the scalar objective function Func<ColVec, double> f = v =>
   //         Pow(1.0 - v[0], 2) + 100.0 * Pow(v[1] - v[0] * v[0], 2).

   // Step 2: Run Fmincon starting from initial guess v0 = [-1.2, 1.0] with no bounds
   //         or linear/nonlinear constraints.

   // Step 3: Verify convergence to [1.0, 1.0] and check that the numerical gradient
   //         norm ||grad f(x*)||_2 is below 1e-8.


Exercise 8: Multi-Start Global Search on the Himmelblau Function
----------------------------------------------------------------

Himmelblau's function :math:`f(x, y) = (x^2 + y - 11)^2 + (x + y^2 - 7)^2`
possesses four identical global minima where :math:`f(x^*, y^*) = 0`. Launch
unconstrained ``Fmincon`` from a :math:`4 \times 4` grid of 16 starting points
across :math:`[-4, 4]^2`, cluster the converged solutions, and verify that all
four distinct global minimizers are recovered.

Exercise 9: Constrained Nonlinear Optimization with Fmincon (Guided)
--------------------------------------------------------------------

Minimize a quadratic objective subject to both a nonlinear circular inequality
constraint and a linear equality constraint using ``Fmincon``:


.. math::

   \min_{x_1, x_2} \; (x_1 - 2)^2 + (x_2 - 3)^2 \quad \text{s.t.} \quad
   \begin{cases}
   x_1^2 + x_2^2 \le 4 \\
   x_1 + x_2 = 2
   \end{cases}



.. code-block:: csharp

   // Step 1: Define the objective f(x) = (x[0] - 2)^2 + (x[1] - 3)^2.

   // Step 2: Define the linear equality Aeq = [1, 1], beq = [2], and the nonlinear
   //         inequality constraint c(x) = [x[0]^2 + x[1]^2 - 4] <= 0.

   // Step 3: Solve using Fmincon from feasible guess x0 = [1.0, 1.0] and verify
   //         both constraint satisfaction and objective value at the boundary optimum.


Exercise 10: Minimum-Weight Tubular Column Design (Engineering NLP)
-------------------------------------------------------------------

Design a hollow cylindrical steel column of length :math:`L = 2.5\text{ m}` to
support an axial compressive load :math:`P = 250\text{ kN}` without yielding
or Euler buckling, minimizing total material mass:


.. math::

   \min_{d, t} \; \rho \pi L d t \quad \text{s.t.} \quad
   \begin{cases}
   \frac{P}{\pi d t} \le \sigma_y \\
   P \le \frac{\pi^3 E d^3 t}{8 L^2} \\
   2.0\text{ cm} \le d \le 14.0\text{ cm}, \quad 0.2\text{ cm} \le t \le 0.8\text{ cm}
   \end{cases}


Using :math:`E = 207\text{ GPa}`, :math:`\sigma_y = 250\text{ MPa}`, and
:math:`\rho = 7850\text{ kg/m}^3`, solve for optimal mean diameter :math:`d` and
wall thickness :math:`t` via ``Fmincon`` and check which constraints are active.

Exercise 11: Polynomial vs. Fourier Curve Fitting Comparison (Guided)
---------------------------------------------------------------------

Compare global polynomial regression against discrete Fourier series fitting
on a periodic square-wave signal over :math:`x \in [-\pi, \pi]`, observing
boundary overshoot (Runge vs. Gibbs phenomena).


.. code-block:: csharp

   // Step 1: Generate 150 sample points x on [-pi, pi] and evaluate the square wave
   //         y = Sign(Sin(x)) + 0.05 * noise.

   // Step 2: Fit a degree-10 polynomial model and a 5-harmonic Fourier model
   //         a0 + sum_{k=1}^5 (a_k cos(k*x) + b_k sin(k*x)) via linear least squares.

   // Step 3: Plot both fitted curves against the noisy square wave in PlotLib and
   //         compare their root-mean-square errors (RMSE).


Exercise 12: Bi-Exponential Decay Curve Fitting and Ill-Conditioning
--------------------------------------------------------------------

Generate 80 synthetic measurements on :math:`t \in [0, 10]` from the bi-exponential
model :math:`y(t) = 4.5 e^{-1.8 t} + 2.0 e^{-0.25 t} + \varepsilon`, where
:math:`\varepsilon \sim \mathcal{N}(0, 0.05^2)`. Fit the four parameters
:math:`[A_1, \lambda_1, A_2, \lambda_2]` using ``Lsqcurvefit`` from two initial
guesses—one well-separated (:math:`[5, 2, 2, 0.3]`) and one near-degenerate
(:math:`[3, 0.8, 3, 0.7]`)—and compare parameter recovery accuracy and residual norms.

Exercise 13: Nonlinear Regression with 95% Confidence Shading (Guided)
----------------------------------------------------------------------

Fit a sigmoidal dose-response curve (Hill / logistic model) to noisy assay
measurements and propagate parameter covariance to plot 95% prediction/confidence
bands:


.. math::

   y(x; \theta) = \theta_1 + \frac{\theta_2 - \theta_1}{1 + \left(\frac{\theta_3}{x}\right)^{\theta_4}}



.. code-block:: csharp

   // Step 1: Generate 35 log-spaced concentrations x in [0.01, 100] and noisy responses
   //         using true parameters theta = [0.1, 1.0, 2.5, 1.8] with Gaussian noise.

   // Step 2: Fit theta_hat using Lsqcurvefit and compute the Jacobian J at theta_hat
   //         along with residual variance s^2 = ||r||^2 / (n - p).

   // Step 3: Estimate parameter covariance Cov = s^2 * Inv(J^T * J) and pointwise
   //         standard error se(x) = sqrt(diag(J_grid * Cov * J_grid^T)).

   // Step 4: Plot the data points, fitted sigmoidal curve, and shaded +/- 1.96 * se(x)
   //         confidence band using PlotLib.


Exercise 14: Michaelis-Menten Enzyme Kinetics Parameter Estimation
------------------------------------------------------------------

Reaction velocity :math:`v` as a function of substrate concentration :math:`[S]`
follows :math:`v([S]) = \frac{V_{\max} [S]}{K_m + [S]}`. Given 12 experimental
measurements of :math:`([S], v)` with heteroscedastic noise, compare direct
nonlinear curve fitting via ``Lsqcurvefit`` against classical Lineweaver-Burk
double-reciprocal linear regression (:math:`1/v` vs. :math:`1/[S]`), demonstrating
why nonlinear least squares avoids severe error distortion at low concentrations.

Exercise 15: Box-Constrained Curve Fitting for Physical Positivity (Guided)
---------------------------------------------------------------------------

Fit a three-component Gaussian mixture spectrum to noisy spectroscopy peaks
while enforcing strict lower and upper box bounds so amplitudes, peak centers,
and widths remain physically valid:


.. math::

   S(\lambda) = \sum_{k=1}^{3} A_k \exp\left(-\frac{(\lambda - \mu_k)^2}{2\sigma_k^2}\right)



.. code-block:: csharp

   // Step 1: Generate a synthetic spectrum over wavelength lambda in [400, 700] nm
   //         composed of three overlapping Gaussian peaks plus measurement noise.

   // Step 2: Set box bounds enforcing A_k >= 0, distinct non-overlapping wavelength
   //         intervals for mu_1, mu_2, mu_3, and sigma_k in [5, 50] nm.

   // Step 3: Fit all 9 parameters using bounded Lsqcurvefit / Fmincon and plot the
   //         total fitted spectrum alongside the three individual component peaks.


Exercise 16: Curve Fitting with Linear Inequality Ordering Constraints
----------------------------------------------------------------------

When fitting a multi-exponential decay model :math:`y(t) = \sum_{k=1}^{3} c_k e^{-r_k t}`,
label-switching symmetry causes solver ambiguity unless decay rates are ordered
:math:`r_1 \ge r_2 + 0.2` and :math:`r_2 \ge r_3 + 0.2` with :math:`r_3 \ge 0.05`.
Encode these linear inequality constraints :math:`A \theta \le b` and non-negative
weights :math:`c_k \ge 0`, fit a noisy 3-exponential dataset, and verify the
KKT complementarity condition :math:`\mu_i (A_i \theta^* - b_i) = 0` at the solution.

Exercise 17: Damped Harmonic Oscillator Fit with Nonlinear Energy-Decay Bounds (Guided)
---------------------------------------------------------------------------------------

Fit a damped sinusoidal vibration signal :math:`y(t) = A e^{-\zeta \omega_n t}\cos(\omega_d t + \phi)`
where :math:`\omega_d = \omega_n \sqrt{1 - \zeta^2}`, subject to a nonlinear
inequality constraint capping the maximum initial kinetic-plus-potential energy
:math:`\frac{1}{2} A^2 \omega_n^2 \le E_{\max}` and damping ratio :math:`0 < \zeta < 1`.


.. code-block:: csharp

   // Step 1: Simulate noisy accelerometer measurements on t in [0, 8] s with true
   //         parameters A = 2.5, zeta = 0.08, omega_n = 4.5, phi = 0.4.

   // Step 2: Formulate the nonlinear least-squares objective sum((y_model(t) - y_data)^2)
   //         and nonlinear inequality constraint c(theta) = 0.5 * A^2 * omega_n^2 - 60.0 <= 0.

   // Step 3: Solve using Fmincon and plot the fitted damped oscillation against data.


Exercise 18: Equality-Constrained Spline / Trajectory Fitting
-------------------------------------------------------------

Fit a degree-5 polynomial trajectory :math:`x(t) = \sum_{k=0}^{5} c_k t^k` to
30 noisy position sensor readings over :math:`t \in [0, 4]\text{ s}`, subject
to exact linear equality constraints enforcing start and end positions and
zero terminal velocities: :math:`x(0) = 0`, :math:`x(4) = 10`,
:math:`\dot{x}(0) = 0`, and :math:`\dot{x}(4) = 0`. Formulate the equality
system :math:`A_{\text{eq}} c = b_{\text{eq}}`, solve via constrained least
squares / ``Fmincon``, and verify that boundary residuals vanish to machine precision.

Exercise 19: Markowitz Mean-Variance Portfolio Optimization (Guided)
--------------------------------------------------------------------

Compute the efficient frontier of a 5-asset investment portfolio with expected
annual returns :math:`\mu` and covariance matrix :math:`\Sigma` by minimizing
portfolio variance subject to a target return :math:`R_{\text{target}}`, full
capital allocation, and no short-selling:


.. math::

   \min_{w} \; \frac{1}{2} w^T \Sigma w \quad \text{s.t.} \quad
   \sum_{i=1}^{5} w_i = 1, \quad \mu^T w \ge R_{\text{target}}, \quad w_i \ge 0



.. code-block:: csharp

   // Step 1: Define expected return vector mu = [0.06, 0.09, 0.12, 0.15, 0.18] and
   //         a 5x5 symmetric positive-definite covariance matrix Sigma.

   // Step 2: Sweep R_target across 20 evenly spaced values from 0.06 to 0.18, solving
   //         each quadratic program with Fmincon.

   // Step 3: Plot the Markowitz efficient frontier (expected return mu^T w vs.
   //         portfolio volatility sqrt(w^T Sigma w)) using PlotLib.


Exercise 20: Reservoir Production Optimization Under Facility Gas Constraints
-----------------------------------------------------------------------------

An oil and gas field operates 6 producing wells whose oil rates :math:`q_{o,i}`,
associated gas rates :math:`q_{g,i} = \text{GOR}_i \, q_{o,i}`, and water rates
:math:`q_{w,i} = \text{WOR}_i \, q_{o,i}` depend on choke/allocation fractions
:math:`x_i \in [0, 1]` with quadratic pressure-interference decline:


.. math::

   q_{o,i}(x_i) = Q_{\max,i} \left(x_i - 0.25 x_i^2\right)


Maximize total field oil production :math:`\sum_{i=1}^{6} q_{o,i}(x_i)` using
``Fmincon`` subject to total separator liquid handling capacity
:math:`\sum (q_{o,i} + q_{w,i}) \le L_{\max}` and total compressor/flare gas
limit :math:`\sum q_{g,i} \le G_{\max}`. Print optimal well allocations, total
oil rate, and shadow prices (Lagrange multipliers) on the facility constraints.


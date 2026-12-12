Exercise
========




Exercises: Interpolation
========================

These exercises test your mastery of 1D and 2D linear interpolation, global
versus piecewise polynomial interpolation, cubic Hermite splines, and Bézier
curves covered in Chapter 4.

Exercise 1: Manual 1D Linear Interpolation vs. SepalSolver (Guided)
-------------------------------------------------------------------

Implement piecewise linear interpolation between tabulated knots
:math:`(x_i, y_i)` using the point-slope formula:


.. math::

   y(x) = y_i + \frac{y_{i+1} - y_i}{x_{i+1} - x_i}(x - x_i), \qquad x \in [x_i, x_{i+1}]


Compare your manual implementation against SepalSolver's built-in 1D linear
interpolation across multiple interior query points.


.. code-block:: csharp

   // Step 1: Define sorted knot vectors ColVec x = [0.0, 1.5, 3.0, 5.0, 8.0]
   //         and ColVec y = [2.0, 5.0, 4.0, 10.0, 7.0].

   // Step 2: Define query points ColVec xq = [0.75, 2.25, 4.0, 6.5].

   // Step 3: Write a loop that locates the bracketing interval [x[i], x[i+1]] for
   //         each query point and evaluates the linear interpolation formula.

   // Step 4: Call SepalSolver's Interp1(x, y, xq) and verify that the maximum
   //         difference between your manual loop and Interp1 is below 1e-14.


Exercise 2: Extrapolation Behavior and Boundary Clamping
--------------------------------------------------------

Given experimental pressure-volume data sampled on :math:`V \in [1.0, 5.0]`,
evaluate linear interpolation at out-of-bounds query points :math:`V_q = 0.5`
and :math:`V_q = 6.0`. Compare constant boundary clamping against linear
slope extrapolation and explain when linear extrapolation introduces severe
physical errors.

Exercise 3: Grid Spacing Convergence of Linear Interpolation (Guided)
---------------------------------------------------------------------

Verify theoretically and numerically that piecewise linear interpolation of
a smooth function :math:`f \in C^2([a, b])` converges at second order
:math:`\mathcal{O}(h^2)` as the uniform knot spacing :math:`h` decreases.


.. math::

   \|f - I_h f\|_\infty \le \frac{h^2}{8} \max_{x \in [a, b]} |f''(x)|



.. code-block:: csharp

   // Step 1: Set f(x) = sin(x) on [0, pi] and build a fine evaluation grid 'xFine'
   //         with 1000 points.

   // Step 2: Loop over knot counts N in { 5, 10, 20, 40, 80 }, creating uniform
   //         knots 'xk' and exact values 'yk = sin(xk)'.

   // Step 3: Interpolate onto 'xFine' using Interp1 and record the maximum absolute
   //         error E(N) = max(|Interp1(xk, yk, xFine) - sin(xFine)|).

   // Step 4: Print E(N) and the ratio E(N) / E(2N), confirming that halving h
   //         reduces the error by approximately a factor of 4.


Exercise 4: Bilinear Interpolation on a 2D Thermal Grid (Guided)
----------------------------------------------------------------

Use SepalSolver's 2D linear interpolation routine (``Interp2``) to estimate
temperatures at interior coordinates on a coarse rectangular sensor grid.


.. code-block:: csharp

   // Step 1: Define grid axes ColVec x = [0.0, 1.0, 2.0, 3.0] and ColVec y = [0.0, 1.0, 2.0].

   // Step 2: Populate a 3x4 Matrix T representing T(x, y) = 20.0 + 5.0 * x - 3.0 * y + 2.0 * x * y
   //         at the grid intersections.

   // Step 3: Evaluate Interp2(x, y, T, xq, yq) at query points (0.5, 0.5), (1.25, 1.75),
   //         and (2.8, 0.4).

   // Step 4: Verify that Interp2 reproduces the exact bilinear surface to machine
   //         precision (< 1e-14).


Exercise 5: 2D Bilinear Lookup for Steam / Fluid Property Tables
----------------------------------------------------------------

Construct a :math:`6 \times 5` lookup table of dynamic viscosity :math:`\mu(T, P)`
sampled from the analytical model :math:`\mu(T, P) = 1.8 \times 10^{-3} e^{-0.02(T - 20)} (1 + 0.004 P)`
over :math:`T \in [20, 120]^\circ\text{C}` and :math:`P \in [1, 21]\text{ bar}`.
Interpolate :math:`\mu` onto a dense :math:`50 \times 50` query mesh using
``Interp2`` and compute the maximum relative percentage error across the domain.

Exercise 6: Non-Uniform Knot Spacing for Steep Gradients
--------------------------------------------------------

Approximate the boundary-layer profile :math:`u(x) = 1 - e^{-20x}` on
:math:`x \in [0, 1]` using 11 linear interpolation nodes. Compare the
maximum interpolation error obtained with 11 uniformly spaced knots against
11 quadratically clustered knots :math:`x_i = (i / 10)^2` concentrated near
:math:`x = 0`.

Exercise 7: Global Polynomial Interpolation and Runge's Phenomenon (Guided)
---------------------------------------------------------------------------

Demonstrate how high-degree global polynomial interpolation on equispaced
nodes develops severe edge oscillations when approximating Runge's function:


.. math::

   f(x) = \frac{1}{1 + 25x^2}, \qquad x \in [-1, 1]



.. code-block:: csharp

   // Step 1: Create 11 equispaced nodes 'xNodes' on [-1, 1] and evaluate yNodes = 1 / (1 + 25 * xNodes^2).

   // Step 2: Fit an exact interpolating polynomial of degree 10 using Polyfit(xNodes, yNodes, 10).

   // Step 3: Evaluate both the degree-10 polynomial and the true function on a 400-point
   //         grid 'xFine' on [-1, 1].

   // Step 4: Plot the true function, the degree-10 polynomial, and the 11 sample knots
   //         together using PlotLib, and report the maximum overshoot near x = +/- 0.95.


Exercise 8: Taming Runge's Phenomenon with Chebyshev Nodes
----------------------------------------------------------

Repeat the degree-10 global polynomial interpolation of
:math:`f(x) = \frac{1}{1 + 25x^2}` on :math:`[-1, 1]`, but replace the
equispaced knots with 11 Chebyshev-Gauss-Lobatto nodes:


.. math::

   x_k = \cos\left(\frac{k\pi}{10}\right), \qquad k = 0, 1, \dots, 10


Compare the maximum error against Exercise 7 and plot both interpolants side by side.

Exercise 9: Vandermonde Conditioning in High-Degree Interpolation (Guided)
--------------------------------------------------------------------------

Examine why solving for polynomial interpolant coefficients directly via a
monomial Vandermonde matrix becomes numerically unstable as the node count grows.


.. code-block:: csharp

   // Step 1: Loop over node counts n in { 5, 10, 15, 20 } on the interval [0, 1].

   // Step 2: Assemble the n x n Vandermonde matrix V where V[i, j] = x[i]^(n - 1 - j).

   // Step 3: Compute and print the 2-norm condition number of V for each n, observing
   //         how rapidly cond(V) grows toward 1e16.


Exercise 10: Local Piecewise Polynomial vs. Global Polynomial Interpolation
---------------------------------------------------------------------------

Sample 15 noisy data points from :math:`y(x) = \sin(2x) + 0.5\cos(5x)` on
:math:`[0, 2\pi]`. Compare a single global degree-14 polynomial interpolant
against piecewise cubic interpolation over local 4-point windows, highlighting
how local interpolation isolates perturbations to neighboring intervals.

Exercise 11: Cubic Hermite Basis Functions Verification (Guided)
----------------------------------------------------------------

On the unit interval :math:`t \in [0, 1]`, a cubic Hermite segment is defined
by four basis polynomials :math:`h_{00}, h_{10}, h_{01}, h_{11}`:


.. math::

   p(t) = (2t^3 - 3t^2 + 1)p_0 + (t^3 - 2t^2 + t)m_0 + (-2t^3 + 3t^2)p_1 + (t^3 - t^2)m_1



.. code-block:: csharp

   // Step 1: Define endpoint values p0 = 1.0, p1 = 3.0 and endpoint tangents
   //         m0 = 2.0, m1 = -4.0 on t in [0, 1].

   // Step 2: Evaluate p(t) and its analytical derivative p'(t) at t = 0 and t = 1
   //         to verify exact Kronecker boundary interpolation: p(0)=p0, p(1)=p1,
   //         p'(0)=m0, and p'(1)=m1.

   // Step 3: Compare your manual Hermite curve against SepalSolver's Hermite
   //         interpolation routine on a 100-point grid.


Exercise 12: Exploring Tangent Slope Impact on Hermite Splines
--------------------------------------------------------------

Fix four control waypoints :math:`(0, 0), (1, 2), (2, 1), (3, 3)`. Using
SepalSolver's Hermite spline interpolator, generate three curves that share
identical waypoint positions but use different derivative magnitudes:
(a) zero slopes :math:`m_i = 0`, (b) finite-difference secant slopes, and
(c) scaled slopes :math:`2.5 \times m_i`. Plot all three curves on one figure
to visualize tension and loop formation.

Exercise 13: Monotonicity-Preserving Slopes (PCHIP Style) vs. Overshoot (Guided)
--------------------------------------------------------------------------------

When interpolating step-like physical data (such as reservoir saturation fronts
or shock profiles), unconstrained spline tangents produce non-physical
overshoots. Enforce zero slopes at local extrema to preserve monotonicity.


.. code-block:: csharp

   // Step 1: Define step-profile knots x = [0, 1, 2, 3, 4, 5, 6]
   //         and y = [0.1, 0.1, 0.1, 0.9, 0.9, 0.9, 0.9].

   // Step 2: Compute central-difference slopes m_i = (y[i+1] - y[i-1]) / (x[i+1] - x[i-1])
   //         and construct a Hermite spline with those slopes.

   // Step 3: Construct a second Hermite spline where m_i is set to 0 whenever
   //         adjacent secant slopes have opposite signs or either secant is zero.

   // Step 4: Plot both curves on [0, 6] and verify that the monotonicity-preserving
   //         spline stays strictly bounded within [0.1, 0.9].


Exercise 14: Continuity Analysis — Hermite Spline vs. Natural Cubic Spline
--------------------------------------------------------------------------

Interpolate :math:`f(x) = e^{-x}\sin(3x)` on :math:`[0, 4]` using 9 knots
with both a piecewise cubic Hermite spline (using finite-difference slopes)
and a natural cubic spline. Numerically approximate the second derivative
:math:`S''(x)` across interior knots to verify that the natural cubic spline
maintains :math:`C^2` continuity while the Hermite spline is :math:`C^1` continuous.

Exercise 15: Quadratic Bézier Curve Construction and Convex Hull (Guided)
-------------------------------------------------------------------------

A quadratic Bézier curve defined by control points :math:`P_0, P_1, P_2` is
parameterized by :math:`t \in [0, 1]`:


.. math::

   B(t) = (1 - t)^2 P_0 + 2(1 - t)t P_1 + t^2 P_2



.. code-block:: csharp

   // Step 1: Define 2D control points P0 = (0.0, 0.0), P1 = (1.5, 4.0), and P2 = (4.0, 1.0).

   // Step 2: Evaluate B(t) at 100 points t in [0, 1] using both the Bernstein formula
   //         and SepalSolver's Bézier spline function.

   // Step 3: Plot the Bézier curve alongside the control polygon (P0 -> P1 -> P2)
   //         and verify visually that the curve lies strictly inside the triangle
   //         formed by P0, P1, and P2 (the convex hull property).


Exercise 16: De Casteljau's Recursive Subdivision Algorithm
-----------------------------------------------------------

Implement De Casteljau's geometric linear-interpolation algorithm for a
cubic Bézier curve with control points :math:`P_0 = (0, 0)`,
:math:`P_1 = (1, 3)`, :math:`P_2 = (3, 3)`, and :math:`P_3 = (4, 0)`.
Evaluate :math:`B(0.35)` via nested linear interpolations and confirm exact
agreement with the explicit cubic Bernstein polynomial expansion.

Exercise 17: Composite Bézier Spline with :math:`C^1` Smoothness (Guided)
-------------------------------------------------------------------------

Join two quadratic Bézier segments smoothly at an interior junction point so
that the composite path has a continuous tangent vector (:math:`C^1` continuity).


.. code-block:: csharp

   // Step 1: Define Segment 1 control points P0 = (0, 0), P1 = (1, 2), and P2 = (2, 2).

   // Step 2: Start Segment 2 at Q0 = P2 = (2, 2). To guarantee C^1 tangent continuity
   //         at the join, compute Q1 = 2 * P2 - P1 (collinear reflection of P1 across P2).

   // Step 3: Choose endpoint Q2 = (5, 0), evaluate both Bézier segments over t in [0, 1],
   //         and plot the combined curve and control polygons to confirm a smooth join.


Exercise 18: Cam Profile Synthesis via Hermite Splines
------------------------------------------------------

A mechanical cam follower must lift from :math:`y(0) = 0\text{ mm}` to a dwell
height of :math:`y(\pi) = 25\text{ mm}` and return to :math:`y(2\pi) = 0\text{ mm}`,
with zero velocity (:math:`y' = 0`) at :math:`\theta = 0, \pi, 2\pi` to prevent
impact shock. Construct the cam displacement profile :math:`y(\theta)` using
piecewise cubic Hermite interpolation, compute the velocity :math:`y'(\theta)`
and acceleration :math:`y''(\theta)`, and plot all three kinematic profiles.

Exercise 19: Parametric Trajectory Reconstruction from Sparse Waypoints (Guided)
--------------------------------------------------------------------------------

Reconstruct a smooth 2D autonomous vehicle path :math:`(x(s), y(s))` through
five survey waypoints parameterized by cumulative chord length :math:`s`.


.. code-block:: csharp

   // Step 1: Define waypoint coordinates X = [0, 2, 5, 6, 9] and Y = [0, 3, 2, 5, 4].

   // Step 2: Compute cumulative chord-length parameter s[0] = 0,
   //         s[i] = s[i-1] + sqrt((X[i] - X[i-1])^2 + (Y[i] - Y[i-1])^2).

   // Step 3: Construct separate Hermite splines for x(s) and y(s) over s in [0, s_max]
   //         and evaluate both on a dense 200-point grid.

   // Step 4: Plot the resulting smooth 2D trajectory Y(s) vs. X(s) overlaid with
   //         the original survey markers.


Exercise 20: Multi-Method Benchmark — Accuracy vs. Evaluation Speed
-------------------------------------------------------------------

Sample the damped chirp signal :math:`g(x) = e^{-0.3x}\cos(4x^2)` at 50
equispaced knots on :math:`x \in [0, 3]`, and evaluate three interpolants on
:math:`10\,000` query points: (1) piecewise linear interpolation (``Interp1``),
(2) cubic Hermite interpolation, and (3) degree-12 polynomial fit (``Polyfit``).
Measure execution time with ``Stopwatch`` and compute the :math:`L_2` and
:math:`L_\infty` errors against the exact function for each method.


Exercises: Interpolation
========================

These exercises test your mastery of 1D and 2D linear interpolation, global
versus piecewise polynomial interpolation, cubic Hermite splines, and Bézier
curves covered in Chapter 4.

Exercise 1: Manual 1D Linear Interpolation vs. SepalSolver (Guided)
-------------------------------------------------------------------

Implement piecewise linear interpolation between tabulated knots
:math:`(x_i, y_i)` using the point-slope formula:


.. math::

   y(x) = y_i + \frac{y_{i+1} - y_i}{x_{i+1} - x_i}(x - x_i), \qquad x \in [x_i, x_{i+1}]


Compare your manual implementation against SepalSolver's built-in 1D linear
interpolation across multiple interior query points.


.. code-block:: csharp

   // Step 1: Define sorted knot vectors ColVec x = [0.0, 1.5, 3.0, 5.0, 8.0]
   //         and ColVec y = [2.0, 5.0, 4.0, 10.0, 7.0].

   // Step 2: Define query points ColVec xq = [0.75, 2.25, 4.0, 6.5].

   // Step 3: Write a loop that locates the bracketing interval [x[i], x[i+1]] for
   //         each query point and evaluates the linear interpolation formula.

   // Step 4: Call SepalSolver's Interp1(x, y, xq) and verify that the maximum
   //         difference between your manual loop and Interp1 is below 1e-14.


Exercise 2: Extrapolation Behavior and Boundary Clamping
--------------------------------------------------------

Given experimental pressure-volume data sampled on :math:`V \in [1.0, 5.0]`,
evaluate linear interpolation at out-of-bounds query points :math:`V_q = 0.5`
and :math:`V_q = 6.0`. Compare constant boundary clamping against linear
slope extrapolation and explain when linear extrapolation introduces severe
physical errors.

Exercise 3: Grid Spacing Convergence of Linear Interpolation (Guided)
---------------------------------------------------------------------

Verify theoretically and numerically that piecewise linear interpolation of
a smooth function :math:`f \in C^2([a, b])` converges at second order
:math:`\mathcal{O}(h^2)` as the uniform knot spacing :math:`h` decreases.


.. math::

   \|f - I_h f\|_\infty \le \frac{h^2}{8} \max_{x \in [a, b]} |f''(x)|



.. code-block:: csharp

   // Step 1: Set f(x) = sin(x) on [0, pi] and build a fine evaluation grid 'xFine'
   //         with 1000 points.

   // Step 2: Loop over knot counts N in { 5, 10, 20, 40, 80 }, creating uniform
   //         knots 'xk' and exact values 'yk = sin(xk)'.

   // Step 3: Interpolate onto 'xFine' using Interp1 and record the maximum absolute
   //         error E(N) = max(|Interp1(xk, yk, xFine) - sin(xFine)|).

   // Step 4: Print E(N) and the ratio E(N) / E(2N), confirming that halving h
   //         reduces the error by approximately a factor of 4.


Exercise 4: Bilinear Interpolation on a 2D Thermal Grid (Guided)
----------------------------------------------------------------

Use SepalSolver's 2D linear interpolation routine (``Interp2``) to estimate
temperatures at interior coordinates on a coarse rectangular sensor grid.


.. code-block:: csharp

   // Step 1: Define grid axes ColVec x = [0.0, 1.0, 2.0, 3.0] and ColVec y = [0.0, 1.0, 2.0].

   // Step 2: Populate a 3x4 Matrix T representing T(x, y) = 20.0 + 5.0 * x - 3.0 * y + 2.0 * x * y
   //         at the grid intersections.

   // Step 3: Evaluate Interp2(x, y, T, xq, yq) at query points (0.5, 0.5), (1.25, 1.75),
   //         and (2.8, 0.4).

   // Step 4: Verify that Interp2 reproduces the exact bilinear surface to machine
   //         precision (< 1e-14).


Exercise 5: 2D Bilinear Lookup for Steam / Fluid Property Tables
----------------------------------------------------------------

Construct a :math:`6 \times 5` lookup table of dynamic viscosity :math:`\mu(T, P)`
sampled from the analytical model :math:`\mu(T, P) = 1.8 \times 10^{-3} e^{-0.02(T - 20)} (1 + 0.004 P)`
over :math:`T \in [20, 120]^\circ\text{C}` and :math:`P \in [1, 21]\text{ bar}`.
Interpolate :math:`\mu` onto a dense :math:`50 \times 50` query mesh using
``Interp2`` and compute the maximum relative percentage error across the domain.

Exercise 6: Non-Uniform Knot Spacing for Steep Gradients
--------------------------------------------------------

Approximate the boundary-layer profile :math:`u(x) = 1 - e^{-20x}` on
:math:`x \in [0, 1]` using 11 linear interpolation nodes. Compare the
maximum interpolation error obtained with 11 uniformly spaced knots against
11 quadratically clustered knots :math:`x_i = (i / 10)^2` concentrated near
:math:`x = 0`.

Exercise 7: Global Polynomial Interpolation and Runge's Phenomenon (Guided)
---------------------------------------------------------------------------

Demonstrate how high-degree global polynomial interpolation on equispaced
nodes develops severe edge oscillations when approximating Runge's function:


.. math::

   f(x) = \frac{1}{1 + 25x^2}, \qquad x \in [-1, 1]



.. code-block:: csharp

   // Step 1: Create 11 equispaced nodes 'xNodes' on [-1, 1] and evaluate yNodes = 1 / (1 + 25 * xNodes^2).

   // Step 2: Fit an exact interpolating polynomial of degree 10 using Polyfit(xNodes, yNodes, 10).

   // Step 3: Evaluate both the degree-10 polynomial and the true function on a 400-point
   //         grid 'xFine' on [-1, 1].

   // Step 4: Plot the true function, the degree-10 polynomial, and the 11 sample knots
   //         together using PlotLib, and report the maximum overshoot near x = +/- 0.95.


Exercise 8: Taming Runge's Phenomenon with Chebyshev Nodes
----------------------------------------------------------

Repeat the degree-10 global polynomial interpolation of
:math:`f(x) = \frac{1}{1 + 25x^2}` on :math:`[-1, 1]`, but replace the
equispaced knots with 11 Chebyshev-Gauss-Lobatto nodes:


.. math::

   x_k = \cos\left(\frac{k\pi}{10}\right), \qquad k = 0, 1, \dots, 10


Compare the maximum error against Exercise 7 and plot both interpolants side by side.

Exercise 9: Vandermonde Conditioning in High-Degree Interpolation (Guided)
--------------------------------------------------------------------------

Examine why solving for polynomial interpolant coefficients directly via a
monomial Vandermonde matrix becomes numerically unstable as the node count grows.


.. code-block:: csharp

   // Step 1: Loop over node counts n in { 5, 10, 15, 20 } on the interval [0, 1].

   // Step 2: Assemble the n x n Vandermonde matrix V where V[i, j] = x[i]^(n - 1 - j).

   // Step 3: Compute and print the 2-norm condition number of V for each n, observing
   //         how rapidly cond(V) grows toward 1e16.


Exercise 10: Local Piecewise Polynomial vs. Global Polynomial Interpolation
---------------------------------------------------------------------------

Sample 15 noisy data points from :math:`y(x) = \sin(2x) + 0.5\cos(5x)` on
:math:`[0, 2\pi]`. Compare a single global degree-14 polynomial interpolant
against piecewise cubic interpolation over local 4-point windows, highlighting
how local interpolation isolates perturbations to neighboring intervals.

Exercise 11: Cubic Hermite Basis Functions Verification (Guided)
----------------------------------------------------------------

On the unit interval :math:`t \in [0, 1]`, a cubic Hermite segment is defined
by four basis polynomials :math:`h_{00}, h_{10}, h_{01}, h_{11}`:


.. math::

   p(t) = (2t^3 - 3t^2 + 1)p_0 + (t^3 - 2t^2 + t)m_0 + (-2t^3 + 3t^2)p_1 + (t^3 - t^2)m_1



.. code-block:: csharp

   // Step 1: Define endpoint values p0 = 1.0, p1 = 3.0 and endpoint tangents
   //         m0 = 2.0, m1 = -4.0 on t in [0, 1].

   // Step 2: Evaluate p(t) and its analytical derivative p'(t) at t = 0 and t = 1
   //         to verify exact Kronecker boundary interpolation: p(0)=p0, p(1)=p1,
   //         p'(0)=m0, and p'(1)=m1.

   // Step 3: Compare your manual Hermite curve against SepalSolver's Hermite
   //         interpolation routine on a 100-point grid.


Exercise 12: Exploring Tangent Slope Impact on Hermite Splines
--------------------------------------------------------------

Fix four control waypoints :math:`(0, 0), (1, 2), (2, 1), (3, 3)`. Using
SepalSolver's Hermite spline interpolator, generate three curves that share
identical waypoint positions but use different derivative magnitudes:
(a) zero slopes :math:`m_i = 0`, (b) finite-difference secant slopes, and
(c) scaled slopes :math:`2.5 \times m_i`. Plot all three curves on one figure
to visualize tension and loop formation.

Exercise 13: Monotonicity-Preserving Slopes (PCHIP Style) vs. Overshoot (Guided)
--------------------------------------------------------------------------------

When interpolating step-like physical data (such as reservoir saturation fronts
or shock profiles), unconstrained spline tangents produce non-physical
overshoots. Enforce zero slopes at local extrema to preserve monotonicity.


.. code-block:: csharp

   // Step 1: Define step-profile knots x = [0, 1, 2, 3, 4, 5, 6]
   //         and y = [0.1, 0.1, 0.1, 0.9, 0.9, 0.9, 0.9].

   // Step 2: Compute central-difference slopes m_i = (y[i+1] - y[i-1]) / (x[i+1] - x[i-1])
   //         and construct a Hermite spline with those slopes.

   // Step 3: Construct a second Hermite spline where m_i is set to 0 whenever
   //         adjacent secant slopes have opposite signs or either secant is zero.

   // Step 4: Plot both curves on [0, 6] and verify that the monotonicity-preserving
   //         spline stays strictly bounded within [0.1, 0.9].


Exercise 14: Continuity Analysis — Hermite Spline vs. Natural Cubic Spline
--------------------------------------------------------------------------

Interpolate :math:`f(x) = e^{-x}\sin(3x)` on :math:`[0, 4]` using 9 knots
with both a piecewise cubic Hermite spline (using finite-difference slopes)
and a natural cubic spline. Numerically approximate the second derivative
:math:`S''(x)` across interior knots to verify that the natural cubic spline
maintains :math:`C^2` continuity while the Hermite spline is :math:`C^1` continuous.

Exercise 15: Quadratic Bézier Curve Construction and Convex Hull (Guided)
-------------------------------------------------------------------------

A quadratic Bézier curve defined by control points :math:`P_0, P_1, P_2` is
parameterized by :math:`t \in [0, 1]`:


.. math::

   B(t) = (1 - t)^2 P_0 + 2(1 - t)t P_1 + t^2 P_2



.. code-block:: csharp

   // Step 1: Define 2D control points P0 = (0.0, 0.0), P1 = (1.5, 4.0), and P2 = (4.0, 1.0).

   // Step 2: Evaluate B(t) at 100 points t in [0, 1] using both the Bernstein formula
   //         and SepalSolver's Bézier spline function.

   // Step 3: Plot the Bézier curve alongside the control polygon (P0 -> P1 -> P2)
   //         and verify visually that the curve lies strictly inside the triangle
   //         formed by P0, P1, and P2 (the convex hull property).


Exercise 16: De Casteljau's Recursive Subdivision Algorithm
-----------------------------------------------------------

Implement De Casteljau's geometric linear-interpolation algorithm for a
cubic Bézier curve with control points :math:`P_0 = (0, 0)`,
:math:`P_1 = (1, 3)`, :math:`P_2 = (3, 3)`, and :math:`P_3 = (4, 0)`.
Evaluate :math:`B(0.35)` via nested linear interpolations and confirm exact
agreement with the explicit cubic Bernstein polynomial expansion.

Exercise 17: Composite Bézier Spline with :math:`C^1` Smoothness (Guided)
-------------------------------------------------------------------------

Join two quadratic Bézier segments smoothly at an interior junction point so
that the composite path has a continuous tangent vector (:math:`C^1` continuity).


.. code-block:: csharp

   // Step 1: Define Segment 1 control points P0 = (0, 0), P1 = (1, 2), and P2 = (2, 2).

   // Step 2: Start Segment 2 at Q0 = P2 = (2, 2). To guarantee C^1 tangent continuity
   //         at the join, compute Q1 = 2 * P2 - P1 (collinear reflection of P1 across P2).

   // Step 3: Choose endpoint Q2 = (5, 0), evaluate both Bézier segments over t in [0, 1],
   //         and plot the combined curve and control polygons to confirm a smooth join.


Exercise 18: Cam Profile Synthesis via Hermite Splines
------------------------------------------------------

A mechanical cam follower must lift from :math:`y(0) = 0\text{ mm}` to a dwell
height of :math:`y(\pi) = 25\text{ mm}` and return to :math:`y(2\pi) = 0\text{ mm}`,
with zero velocity (:math:`y' = 0`) at :math:`\theta = 0, \pi, 2\pi` to prevent
impact shock. Construct the cam displacement profile :math:`y(\theta)` using
piecewise cubic Hermite interpolation, compute the velocity :math:`y'(\theta)`
and acceleration :math:`y''(\theta)`, and plot all three kinematic profiles.

Exercise 19: Parametric Trajectory Reconstruction from Sparse Waypoints (Guided)
--------------------------------------------------------------------------------

Reconstruct a smooth 2D autonomous vehicle path :math:`(x(s), y(s))` through
five survey waypoints parameterized by cumulative chord length :math:`s`.


.. code-block:: csharp

   // Step 1: Define waypoint coordinates X = [0, 2, 5, 6, 9] and Y = [0, 3, 2, 5, 4].

   // Step 2: Compute cumulative chord-length parameter s[0] = 0,
   //         s[i] = s[i-1] + sqrt((X[i] - X[i-1])^2 + (Y[i] - Y[i-1])^2).

   // Step 3: Construct separate Hermite splines for x(s) and y(s) over s in [0, s_max]
   //         and evaluate both on a dense 200-point grid.

   // Step 4: Plot the resulting smooth 2D trajectory Y(s) vs. X(s) overlaid with
   //         the original survey markers.


Exercise 20: Multi-Method Benchmark — Accuracy vs. Evaluation Speed
-------------------------------------------------------------------

Sample the damped chirp signal :math:`g(x) = e^{-0.3x}\cos(4x^2)` at 50
equispaced knots on :math:`x \in [0, 3]`, and evaluate three interpolants on
:math:`10\,000` query points: (1) piecewise linear interpolation (``Interp1``),
(2) cubic Hermite interpolation, and (3) degree-12 polynomial fit (``Polyfit``).
Measure execution time with ``Stopwatch`` and compute the :math:`L_2` and
:math:`L_\infty` errors against the exact function for each method.


Exercises: Interpolation
========================

These exercises test your mastery of 1D and 2D linear interpolation, global
versus piecewise polynomial interpolation, cubic Hermite splines, and Bézier
curves covered in Chapter 4.

Exercise 1: Manual 1D Linear Interpolation vs. SepalSolver (Guided)
-------------------------------------------------------------------

Implement piecewise linear interpolation between tabulated knots
:math:`(x_i, y_i)` using the point-slope formula:


.. math::

   y(x) = y_i + \frac{y_{i+1} - y_i}{x_{i+1} - x_i}(x - x_i), \qquad x \in [x_i, x_{i+1}]


Compare your manual implementation against SepalSolver's built-in 1D linear
interpolation across multiple interior query points.


.. code-block:: csharp

   // Step 1: Define sorted knot vectors ColVec x = [0.0, 1.5, 3.0, 5.0, 8.0]
   //         and ColVec y = [2.0, 5.0, 4.0, 10.0, 7.0].

   // Step 2: Define query points ColVec xq = [0.75, 2.25, 4.0, 6.5].

   // Step 3: Write a loop that locates the bracketing interval [x[i], x[i+1]] for
   //         each query point and evaluates the linear interpolation formula.

   // Step 4: Call SepalSolver's Interp1(x, y, xq) and verify that the maximum
   //         difference between your manual loop and Interp1 is below 1e-14.


Exercise 2: Extrapolation Behavior and Boundary Clamping
--------------------------------------------------------

Given experimental pressure-volume data sampled on :math:`V \in [1.0, 5.0]`,
evaluate linear interpolation at out-of-bounds query points :math:`V_q = 0.5`
and :math:`V_q = 6.0`. Compare constant boundary clamping against linear
slope extrapolation and explain when linear extrapolation introduces severe
physical errors.

Exercise 3: Grid Spacing Convergence of Linear Interpolation (Guided)
---------------------------------------------------------------------

Verify theoretically and numerically that piecewise linear interpolation of
a smooth function :math:`f \in C^2([a, b])` converges at second order
:math:`\mathcal{O}(h^2)` as the uniform knot spacing :math:`h` decreases.


.. math::

   \|f - I_h f\|_\infty \le \frac{h^2}{8} \max_{x \in [a, b]} |f''(x)|



.. code-block:: csharp

   // Step 1: Set f(x) = sin(x) on [0, pi] and build a fine evaluation grid 'xFine'
   //         with 1000 points.

   // Step 2: Loop over knot counts N in { 5, 10, 20, 40, 80 }, creating uniform
   //         knots 'xk' and exact values 'yk = sin(xk)'.

   // Step 3: Interpolate onto 'xFine' using Interp1 and record the maximum absolute
   //         error E(N) = max(|Interp1(xk, yk, xFine) - sin(xFine)|).

   // Step 4: Print E(N) and the ratio E(N) / E(2N), confirming that halving h
   //         reduces the error by approximately a factor of 4.


Exercise 4: Bilinear Interpolation on a 2D Thermal Grid (Guided)
----------------------------------------------------------------

Use SepalSolver's 2D linear interpolation routine (``Interp2``) to estimate
temperatures at interior coordinates on a coarse rectangular sensor grid.


.. code-block:: csharp

   // Step 1: Define grid axes ColVec x = [0.0, 1.0, 2.0, 3.0] and ColVec y = [0.0, 1.0, 2.0].

   // Step 2: Populate a 3x4 Matrix T representing T(x, y) = 20.0 + 5.0 * x - 3.0 * y + 2.0 * x * y
   //         at the grid intersections.

   // Step 3: Evaluate Interp2(x, y, T, xq, yq) at query points (0.5, 0.5), (1.25, 1.75),
   //         and (2.8, 0.4).

   // Step 4: Verify that Interp2 reproduces the exact bilinear surface to machine
   //         precision (< 1e-14).


Exercise 5: 2D Bilinear Lookup for Steam / Fluid Property Tables
----------------------------------------------------------------

Construct a :math:`6 \times 5` lookup table of dynamic viscosity :math:`\mu(T, P)`
sampled from the analytical model :math:`\mu(T, P) = 1.8 \times 10^{-3} e^{-0.02(T - 20)} (1 + 0.004 P)`
over :math:`T \in [20, 120]^\circ\text{C}` and :math:`P \in [1, 21]\text{ bar}`.
Interpolate :math:`\mu` onto a dense :math:`50 \times 50` query mesh using
``Interp2`` and compute the maximum relative percentage error across the domain.

Exercise 6: Non-Uniform Knot Spacing for Steep Gradients
--------------------------------------------------------

Approximate the boundary-layer profile :math:`u(x) = 1 - e^{-20x}` on
:math:`x \in [0, 1]` using 11 linear interpolation nodes. Compare the
maximum interpolation error obtained with 11 uniformly spaced knots against
11 quadratically clustered knots :math:`x_i = (i / 10)^2` concentrated near
:math:`x = 0`.

Exercise 7: Global Polynomial Interpolation and Runge's Phenomenon (Guided)
---------------------------------------------------------------------------

Demonstrate how high-degree global polynomial interpolation on equispaced
nodes develops severe edge oscillations when approximating Runge's function:


.. math::

   f(x) = \frac{1}{1 + 25x^2}, \qquad x \in [-1, 1]



.. code-block:: csharp

   // Step 1: Create 11 equispaced nodes 'xNodes' on [-1, 1] and evaluate yNodes = 1 / (1 + 25 * xNodes^2).

   // Step 2: Fit an exact interpolating polynomial of degree 10 using Polyfit(xNodes, yNodes, 10).

   // Step 3: Evaluate both the degree-10 polynomial and the true function on a 400-point
   //         grid 'xFine' on [-1, 1].

   // Step 4: Plot the true function, the degree-10 polynomial, and the 11 sample knots
   //         together using PlotLib, and report the maximum overshoot near x = +/- 0.95.


Exercise 8: Taming Runge's Phenomenon with Chebyshev Nodes
----------------------------------------------------------

Repeat the degree-10 global polynomial interpolation of
:math:`f(x) = \frac{1}{1 + 25x^2}` on :math:`[-1, 1]`, but replace the
equispaced knots with 11 Chebyshev-Gauss-Lobatto nodes:


.. math::

   x_k = \cos\left(\frac{k\pi}{10}\right), \qquad k = 0, 1, \dots, 10


Compare the maximum error against Exercise 7 and plot both interpolants side by side.

Exercise 9: Vandermonde Conditioning in High-Degree Interpolation (Guided)
--------------------------------------------------------------------------

Examine why solving for polynomial interpolant coefficients directly via a
monomial Vandermonde matrix becomes numerically unstable as the node count grows.


.. code-block:: csharp

   // Step 1: Loop over node counts n in { 5, 10, 15, 20 } on the interval [0, 1].

   // Step 2: Assemble the n x n Vandermonde matrix V where V[i, j] = x[i]^(n - 1 - j).

   // Step 3: Compute and print the 2-norm condition number of V for each n, observing
   //         how rapidly cond(V) grows toward 1e16.


Exercise 10: Local Piecewise Polynomial vs. Global Polynomial Interpolation
---------------------------------------------------------------------------

Sample 15 noisy data points from :math:`y(x) = \sin(2x) + 0.5\cos(5x)` on
:math:`[0, 2\pi]`. Compare a single global degree-14 polynomial interpolant
against piecewise cubic interpolation over local 4-point windows, highlighting
how local interpolation isolates perturbations to neighboring intervals.

Exercise 11: Cubic Hermite Basis Functions Verification (Guided)
----------------------------------------------------------------

On the unit interval :math:`t \in [0, 1]`, a cubic Hermite segment is defined
by four basis polynomials :math:`h_{00}, h_{10}, h_{01}, h_{11}`:


.. math::

   p(t) = (2t^3 - 3t^2 + 1)p_0 + (t^3 - 2t^2 + t)m_0 + (-2t^3 + 3t^2)p_1 + (t^3 - t^2)m_1



.. code-block:: csharp

   // Step 1: Define endpoint values p0 = 1.0, p1 = 3.0 and endpoint tangents
   //         m0 = 2.0, m1 = -4.0 on t in [0, 1].

   // Step 2: Evaluate p(t) and its analytical derivative p'(t) at t = 0 and t = 1
   //         to verify exact Kronecker boundary interpolation: p(0)=p0, p(1)=p1,
   //         p'(0)=m0, and p'(1)=m1.

   // Step 3: Compare your manual Hermite curve against SepalSolver's Hermite
   //         interpolation routine on a 100-point grid.


Exercise 12: Exploring Tangent Slope Impact on Hermite Splines
--------------------------------------------------------------

Fix four control waypoints :math:`(0, 0), (1, 2), (2, 1), (3, 3)`. Using
SepalSolver's Hermite spline interpolator, generate three curves that share
identical waypoint positions but use different derivative magnitudes:
(a) zero slopes :math:`m_i = 0`, (b) finite-difference secant slopes, and
(c) scaled slopes :math:`2.5 \times m_i`. Plot all three curves on one figure
to visualize tension and loop formation.

Exercise 13: Monotonicity-Preserving Slopes (PCHIP Style) vs. Overshoot (Guided)
--------------------------------------------------------------------------------

When interpolating step-like physical data (such as reservoir saturation fronts
or shock profiles), unconstrained spline tangents produce non-physical
overshoots. Enforce zero slopes at local extrema to preserve monotonicity.


.. code-block:: csharp

   // Step 1: Define step-profile knots x = [0, 1, 2, 3, 4, 5, 6]
   //         and y = [0.1, 0.1, 0.1, 0.9, 0.9, 0.9, 0.9].

   // Step 2: Compute central-difference slopes m_i = (y[i+1] - y[i-1]) / (x[i+1] - x[i-1])
   //         and construct a Hermite spline with those slopes.

   // Step 3: Construct a second Hermite spline where m_i is set to 0 whenever
   //         adjacent secant slopes have opposite signs or either secant is zero.

   // Step 4: Plot both curves on [0, 6] and verify that the monotonicity-preserving
   //         spline stays strictly bounded within [0.1, 0.9].


Exercise 14: Continuity Analysis — Hermite Spline vs. Natural Cubic Spline
--------------------------------------------------------------------------

Interpolate :math:`f(x) = e^{-x}\sin(3x)` on :math:`[0, 4]` using 9 knots
with both a piecewise cubic Hermite spline (using finite-difference slopes)
and a natural cubic spline. Numerically approximate the second derivative
:math:`S''(x)` across interior knots to verify that the natural cubic spline
maintains :math:`C^2` continuity while the Hermite spline is :math:`C^1` continuous.

Exercise 15: Quadratic Bézier Curve Construction and Convex Hull (Guided)
-------------------------------------------------------------------------

A quadratic Bézier curve defined by control points :math:`P_0, P_1, P_2` is
parameterized by :math:`t \in [0, 1]`:


.. math::

   B(t) = (1 - t)^2 P_0 + 2(1 - t)t P_1 + t^2 P_2



.. code-block:: csharp

   // Step 1: Define 2D control points P0 = (0.0, 0.0), P1 = (1.5, 4.0), and P2 = (4.0, 1.0).

   // Step 2: Evaluate B(t) at 100 points t in [0, 1] using both the Bernstein formula
   //         and SepalSolver's Bézier spline function.

   // Step 3: Plot the Bézier curve alongside the control polygon (P0 -> P1 -> P2)
   //         and verify visually that the curve lies strictly inside the triangle
   //         formed by P0, P1, and P2 (the convex hull property).


Exercise 16: De Casteljau's Recursive Subdivision Algorithm
-----------------------------------------------------------

Implement De Casteljau's geometric linear-interpolation algorithm for a
cubic Bézier curve with control points :math:`P_0 = (0, 0)`,
:math:`P_1 = (1, 3)`, :math:`P_2 = (3, 3)`, and :math:`P_3 = (4, 0)`.
Evaluate :math:`B(0.35)` via nested linear interpolations and confirm exact
agreement with the explicit cubic Bernstein polynomial expansion.

Exercise 17: Composite Bézier Spline with :math:`C^1` Smoothness (Guided)
-------------------------------------------------------------------------

Join two quadratic Bézier segments smoothly at an interior junction point so
that the composite path has a continuous tangent vector (:math:`C^1` continuity).


.. code-block:: csharp

   // Step 1: Define Segment 1 control points P0 = (0, 0), P1 = (1, 2), and P2 = (2, 2).

   // Step 2: Start Segment 2 at Q0 = P2 = (2, 2). To guarantee C^1 tangent continuity
   //         at the join, compute Q1 = 2 * P2 - P1 (collinear reflection of P1 across P2).

   // Step 3: Choose endpoint Q2 = (5, 0), evaluate both Bézier segments over t in [0, 1],
   //         and plot the combined curve and control polygons to confirm a smooth join.


Exercise 18: Cam Profile Synthesis via Hermite Splines
------------------------------------------------------

A mechanical cam follower must lift from :math:`y(0) = 0\text{ mm}` to a dwell
height of :math:`y(\pi) = 25\text{ mm}` and return to :math:`y(2\pi) = 0\text{ mm}`,
with zero velocity (:math:`y' = 0`) at :math:`\theta = 0, \pi, 2\pi` to prevent
impact shock. Construct the cam displacement profile :math:`y(\theta)` using
piecewise cubic Hermite interpolation, compute the velocity :math:`y'(\theta)`
and acceleration :math:`y''(\theta)`, and plot all three kinematic profiles.

Exercise 19: Parametric Trajectory Reconstruction from Sparse Waypoints (Guided)
--------------------------------------------------------------------------------

Reconstruct a smooth 2D autonomous vehicle path :math:`(x(s), y(s))` through
five survey waypoints parameterized by cumulative chord length :math:`s`.


.. code-block:: csharp

   // Step 1: Define waypoint coordinates X = [0, 2, 5, 6, 9] and Y = [0, 3, 2, 5, 4].

   // Step 2: Compute cumulative chord-length parameter s[0] = 0,
   //         s[i] = s[i-1] + sqrt((X[i] - X[i-1])^2 + (Y[i] - Y[i-1])^2).

   // Step 3: Construct separate Hermite splines for x(s) and y(s) over s in [0, s_max]
   //         and evaluate both on a dense 200-point grid.

   // Step 4: Plot the resulting smooth 2D trajectory Y(s) vs. X(s) overlaid with
   //         the original survey markers.


Exercise 20: Multi-Method Benchmark — Accuracy vs. Evaluation Speed
-------------------------------------------------------------------

Sample the damped chirp signal :math:`g(x) = e^{-0.3x}\cos(4x^2)` at 50
equispaced knots on :math:`x \in [0, 3]`, and evaluate three interpolants on
:math:`10\,000` query points: (1) piecewise linear interpolation (``Interp1``),
(2) cubic Hermite interpolation, and (3) degree-12 polynomial fit (``Polyfit``).
Measure execution time with ``Stopwatch`` and compute the :math:`L_2` and
:math:`L_\infty` errors against the exact function for each method.


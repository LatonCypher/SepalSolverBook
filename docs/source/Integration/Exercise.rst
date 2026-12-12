Exercise
========


Exercises: Integration
======================

These exercises test your mastery of composite Trapezoidal integration,
Gauss-Legendre quadrature (including 1D coordinate transformations and
multiple integrals), Gauss-Laguerre, Gauss-Hermite, Gauss-Chebyshev
quadratures, and exact polynomial integration covered in Chapter 8.

Exercise 1: Trapezoidal Integration on Tabulated Sensor Data (Guided)
---------------------------------------------------------------------

Compute the total distance traveled by a vehicle over :math:`t \in [0, 12]\text{ s}`
from discrete velocity measurements sampled at non-uniform intervals using
SepalSolver's trapezoidal integration routine (``Trapz``).


.. math::

   s = \int_{0}^{12} v(t)\,dt \approx \sum_{i=0}^{N-1} \frac{v_i + v_{i+1}}{2}(t_{i+1} - t_i)



.. code-block:: csharp

   // Step 1: Define non-uniform time stamps ColVec t = [0.0, 1.2, 2.5, 4.0, 6.5, 9.0, 12.0]
   //         and corresponding velocities ColVec v = [0.0, 4.8, 9.5, 14.0, 16.2, 12.5, 0.0].

   // Step 2: Compute the total distance 's' using SepalSolver's Trapz(t, v) function.

   // Step 3: Compute the cumulative distance profile s(t) using Cumtrapz(t, v) and
   //         plot both velocity v(t) and cumulative distance s(t) using PlotLib.


Exercise 2: Second-Order Convergence Rate of Composite Trapezoidal Rule
-----------------------------------------------------------------------

Evaluate the definite integral :math:`I = \int_{0}^{\pi} e^x \sin(x)\,dx = \frac{1 + e^\pi}{2}`
using composite trapezoidal quadrature with :math:`N = 10, 20, 40, 80, 160`
subintervals. Compute the absolute error :math:`E(N) = |I_N - I_{\text{exact}}|`
for each grid resolution, plot :math:`E(N)` versus step size :math:`h = \pi / N`
on a log-log scale, and verify that the slope is approximately :math:`2.0`
(:math:`\mathcal{O}(h^2)` convergence).

Exercise 3: Exactness of Gauss-Legendre Quadrature on Polynomials (Guided)
--------------------------------------------------------------------------

An :math:`n`-point Gauss-Legendre quadrature rule integrates polynomials of
degree up to :math:`2n - 1` exactly on :math:`[-1, 1]`. Verify this theoretical
degree of precision experimentally.


.. math::

   \int_{-1}^{1} P(x)\,dx = \sum_{i=1}^{n} w_i P(x_i)



.. code-block:: csharp

   // Step 1: Define a degree-7 polynomial P(x) = 8*x^7 - 5*x^5 + 3*x^4 - 2*x^2 + 4*x + 1
   //         whose exact integral on [-1, 1] is 2 * (3/5 - 2/3 + 1) = 28/15.

   // Step 2: Evaluate the integral on [-1, 1] using SepalSolver's Gauss-Legendre
   //         quadrature with n = 3 points (exact up to degree 5) and n = 4 points
   //         (exact up to degree 7).

   // Step 3: Print the errors for n = 3 and n = 4, confirming that n = 4 achieves
   //         machine precision (< 1e-14) while n = 3 exhibits truncation error.


Exercise 4: Affine Interval Transformation for Gauss-Legendre Quadrature
------------------------------------------------------------------------

Map a general finite interval :math:`[a, b] = [1.5, 4.5]` onto the canonical
Gauss-Legendre domain :math:`[-1, 1]` via :math:`x = \frac{b - a}{2}\xi + \frac{a + b}{2}`
and :math:`dx = \frac{b - a}{2}\,d\xi`. Evaluate:


.. math::

   I = \int_{1.5}^{4.5} \frac{\ln(x)}{x^2 + 1}\,dx


using :math:`n = 4, 8, 16` Gauss-Legendre nodes and verify convergence to at
least 13 significant digits.

Exercise 5: Double Integral over a Rectangular Domain via Gauss-Legendre (Guided)
---------------------------------------------------------------------------------

Compute the total mass :math:`M` and center of mass :math:`(\bar{x}, \bar{y})`
of a flat rectangular plate :math:`[0, 2] \times [0, 3]` with spatially varying
surface density :math:`\rho(x, y) = 1 + x^2 + 2xy`:


.. math::

   M = \int_{0}^{3} \int_{0}^{2} \rho(x, y)\,dx\,dy, \qquad
   \bar{x} = \frac{1}{M}\int_{0}^{3}\int_{0}^{2} x\,\rho(x, y)\,dx\,dy



.. code-block:: csharp

   // Step 1: Obtain 4-point Gauss-Legendre nodes and weights mapped to [0, 2] for x
   //         and [0, 3] for y.

   // Step 2: Write a nested double loop summing w_x[i] * w_y[j] * rho(x[i], y[j])
   //         to compute M, as well as the first moments M_x and M_y.

   // Step 3: Compute x_bar = M_x / M and y_bar = M_y / M and verify against the
   //         exact analytical values M = 32.0 and x_bar = 1.25.


Exercise 6: Double Integral over a Non-Rectangular Triangular Region
--------------------------------------------------------------------

Evaluate the iterated integral over a triangular domain bounded by
:math:`0 \le x \le 1` and :math:`0 \le y \le 1 - x`:


.. math::

   I = \int_{0}^{1} \int_{0}^{1 - x} e^{x + y}\,dy\,dx


Perform the inner integral with respect to :math:`y` on the variable interval
:math:`[0, 1 - x]` using 8-point Gauss-Legendre quadrature inside an outer
8-point Gauss-Legendre loop over :math:`x \in [0, 1]`, and verify your answer
against the exact value :math:`1.0`.

Exercise 7: Gauss-Laguerre Quadrature for Semi-Infinite Integrals (Guided)
--------------------------------------------------------------------------

Gauss-Laguerre quadrature approximates semi-infinite integrals weighted by
:math:`e^{-x}` on :math:`[0, \infty)` without truncating the upper integration
limit:


.. math::

   \int_{0}^{\infty} e^{-x} f(x)\,dx \approx \sum_{i=1}^{n} w_i f(x_i)



.. code-block:: csharp

   // Step 1: Evaluate the Laplace transform of sin(2x) at s = 1, i.e.,
   //         I = int_0^inf exp(-x) * sin(2*x) dx = 2 / (1^2 + 2^2) = 0.4.

   // Step 2: Call SepalSolver's Gauss-Laguerre quadrature with n = 5, 10, 20 nodes.

   // Step 3: Print the absolute error |I_n - 0.4| for each node count.


Exercise 8: Blackbody Radiation Total Emissive Power (Planck Integral)
----------------------------------------------------------------------

In radiative heat transfer, integrating Planck's spectral distribution over
all wavelengths leads to the dimensionless Bose-Einstein integral:


.. math::

   J = \int_{0}^{\infty} \frac{x^3}{e^x - 1}\,dx = \frac{\pi^4}{15}


Rewrite the integrand in Gauss-Laguerre form :math:`\int_0^\infty e^{-x} \left(\frac{x^3}{1 - e^{-x}}\right) dx`
(safeguarding :math:`x \to 0` where the limit is :math:`0`), evaluate it with
:math:`n = 16` and :math:`n = 32` Gauss-Laguerre nodes, and verify accuracy
against :math:`\pi^4 / 15`.

Exercise 9: Gauss-Hermite Quadrature for Gaussian Expectations (Guided)
-----------------------------------------------------------------------

Gauss-Hermite quadrature evaluates expectations under Gaussian weight
:math:`e^{-x^2}` over the entire real line :math:`(-\infty, \infty)`:


.. math::

   \int_{-\infty}^{\infty} e^{-x^2} f(x)\,dx \approx \sum_{i=1}^{n} w_i f(x_i)



.. code-block:: csharp

   // Step 1: Compute the fourth raw moment of a standard normal variable Z ~ N(0, 1):
   //         E[Z^4] = (1 / sqrt(2*pi)) * int_{-inf}^{inf} exp(-z^2 / 2) * z^4 dz.

   // Step 2: Apply the change of variables z = sqrt(2) * x so the integral matches
   //         the canonical Gauss-Hermite weight exp(-x^2).

   // Step 3: Evaluate with n = 3 Gauss-Hermite points and verify that the result
   //         equals the exact kurtosis value 3.0 to machine precision.


Exercise 10: Option Pricing Expectation via Gauss-Hermite Quadrature
--------------------------------------------------------------------

Under the Black-Scholes log-normal asset model, the terminal stock price at
maturity :math:`T` is :math:`S_T = S_0 \exp\left((r - \frac{1}{2}\sigma^2)T + \sigma\sqrt{T}\,Z\right)`
where :math:`Z \sim \mathcal{N}(0, 1)`. For :math:`S_0 = 100`, strike :math:`K = 105`,
risk-free rate :math:`r = 0.05`, volatility :math:`\sigma = 0.25`, and
:math:`T = 1.0\text{ yr}`, compute the European call price
:math:`C = e^{-rT}\,\mathbb{E}[\max(S_T - K, 0)]` using 32-point Gauss-Hermite
quadrature and compare against the closed-form Black-Scholes formula.

Exercise 11: Gauss-Chebyshev Quadrature for Endpoint Singularities (Guided)
---------------------------------------------------------------------------

Integrals containing inverse square-root endpoint singularities
:math:`(1 - x^2)^{-1/2}` converge slowly under standard rules, but
Gauss-Chebyshev quadrature of the first kind absorbs the singular weight
analytically with closed-form nodes and equal weights :math:`w_i = \pi / n`:


.. math::

   \int_{-1}^{1} \frac{f(x)}{\sqrt{1 - x^2}}\,dx \approx \frac{\pi}{n} \sum_{i=1}^{n} f\left(\cos\frac{(2i - 1)\pi}{2n}\right)



.. code-block:: csharp

   // Step 1: Evaluate I = int_{-1}^{1} cos(x) / sqrt(1 - x^2) dx = pi * J_0(1),
   //         where J_0 is the Bessel function of the first kind of order zero.

   // Step 2: Compute the integral using SepalSolver's Gauss-Chebyshev quadrature
   //         with n = 4, 8, 12 points.

   // Step 3: Compare against pi * BesselJ(0, 1.0) and verify rapid spectral convergence.


Exercise 12: Thin Airfoil Circulation Integral via Gauss-Chebyshev
------------------------------------------------------------------

In classical thin-airfoil aerodynamics, section lift and pitching moment
coefficients involve integrals of the form
:math:`A_1 = \frac{2}{\pi} \int_{0}^{\pi} \frac{dz_c}{dx} \cos\theta\,d\theta`,
which transform under :math:`x = \frac{1}{2}(1 - \cos\theta)` into Chebyshev-weighted
integrals on :math:`[-1, 1]`. Given a parabolic camber line :math:`z_c(x) = 4 m x(1 - x)`
with maximum camber :math:`m = 0.04`, compute the zero-lift angle of attack
:math:`\alpha_{L=0}` using Gauss-Chebyshev quadrature and verify that it
equals :math:`-2m` radians.

Exercise 13: Exact Polynomial Integration vs. Numerical Quadrature (Guided)
---------------------------------------------------------------------------

Compare SepalSolver's exact symbolic/coefficient-based polynomial integration
(``Polyint`` + ``Polyval``) against numerical quadrature on high-degree
polynomials.


.. code-block:: csharp

   // Step 1: Define a degree-9 polynomial P(x) with descending coefficients
   //         [1, -2, 3, -4, 5, -6, 7, -8, 9, -10].

   // Step 2: Compute the exact definite integral on [-1, 2] using Polyint and Polyval.

   // Step 3: Compute the same integral using 5-point Gauss-Legendre quadrature
   //         (which is exact up to degree 2*5 - 1 = 9) and confirm zero discrepancy.


Exercise 14: Computing Moment of Inertia of a Polynomial Cross-Section
----------------------------------------------------------------------

A structural beam cross-section has width profile :math:`b(y) = 0.12 - 0.8 y^2 + 4.0 y^4\text{ m}`
for :math:`y \in [-0.25, 0.25]\text{ m}`. Using polynomial multiplication
(``Conv``) and polynomial integration (``Polyint``), compute the cross-sectional
area :math:`A = \int_{-0.25}^{0.25} b(y)\,dy` and the area moment of inertia
:math:`I_x = \int_{-0.25}^{0.25} y^2 b(y)\,dy` exactly.

Exercise 15: Improper Integral via Coordinate Substitution (Guided)
-------------------------------------------------------------------

Evaluate an algebraic power-law integral on :math:`[0, \infty)` that lacks an
exponential :math:`e^{-x}` weight by mapping :math:`x = \frac{t}{1 - t}`
(:math:`dx = \frac{dt}{(1 - t)^2}`) onto the finite interval :math:`t \in [0, 1]`:


.. math::

   I = \int_{0}^{\infty} \frac{1}{1 + x^4}\,dx = \frac{\pi}{2\sqrt{2}}



.. code-block:: csharp

   // Step 1: Apply the transformation x = t / (1 - t) to rewrite the integrand
   //         g(t) = (1 / (1 + (t / (1 - t))^4)) / (1 - t)^2 for t in [0, 1).

   // Step 2: Integrate g(t) on [0, 1] using composite or high-order Gauss-Legendre
   //         quadrature (avoiding evaluation directly at the endpoint t = 1).

   // Step 3: Compare your numerical result against the exact value pi / (2 * sqrt(2)).


Exercise 16: Integrable Endpoint Singularity Removal
----------------------------------------------------

Consider the improper integral :math:`I = \int_{0}^{1} \frac{\cos(x)}{\sqrt{x}}\,dx`,
whose integrand blows up at :math:`x = 0`. Apply the change of variable
:math:`x = u^2` (:math:`dx = 2u\,du`) to transform it into a completely smooth
integral :math:`I = 2 \int_{0}^{1} \cos(u^2)\,du`, then evaluate it to 14
significant digits using 10-point Gauss-Legendre quadrature.

Exercise 17: Arc Length of an Elliptical Orbit (Guided)
-------------------------------------------------------

Compute the perimeter :math:`L` of an ellipse with semi-major axis :math:`a = 5.0`
and semi-minor axis :math:`b = 3.0` (eccentricity :math:`e = \sqrt{1 - b^2/a^2} = 0.8`)
using the complete elliptic integral of the second kind:


.. math::

   L = 4a \int_{0}^{\pi / 2} \sqrt{1 - e^2 \sin^2\theta}\,d\theta



.. code-block:: csharp

   // Step 1: Set a = 5.0, b = 3.0, and eccentricity e = sqrt(1.0 - (b / a)^2).

   // Step 2: Evaluate the integral over [0, pi / 2] using 12-point Gauss-Legendre
   //         quadrature and compare against Ramanujan's analytical perimeter approximation.

   // Step 3: Plot perimeter L versus eccentricity e for e in [0.0, 0.99].


Exercise 18: Highly Oscillatory Integral (Filon / Subdivided Gauss-Legendre)
----------------------------------------------------------------------------

Evaluate :math:`I = \int_{0}^{2\pi} e^{-0.5x} \cos(40x)\,dx` by subdividing
:math:`[0, 2\pi]` into :math:`M = 40` panels (one panel per oscillation period)
and applying 6-point Gauss-Legendre quadrature on each panel. Compare the
error and total function evaluations against applying a single global 60-point
Gauss-Legendre rule across the entire interval.

Exercise 19: Triple Integral for Volume and Mass of a Sphere Octant (Guided)
----------------------------------------------------------------------------

Extend tensor-product Gauss-Legendre quadrature to three dimensions to compute
the total mass of the positive octant (:math:`x, y, z \ge 0`) of a unit sphere
:math:`x^2 + y^2 + z^2 \le 1` with density :math:`\rho(x, y, z) = x + y + z + 1`:


.. math::

   M = \int_{0}^{1} \int_{0}^{\sqrt{1 - x^2}} \int_{0}^{\sqrt{1 - x^2 - y^2}} (x + y + z + 1)\,dz\,dy\,dx



.. code-block:: csharp

   // Step 1: Set n = 8 Gauss-Legendre quadrature points per dimension.

   // Step 2: Nest three loops: outer over x in [0, 1], middle over y in [0, sqrt(1 - x^2)],
   //         and inner over z in [0, sqrt(1 - x^2 - y^2)], scaling weights by each
   //         variable upper limit / 2.

   // Step 3: Verify that M converges to the exact analytical value pi / 6 + 3 * pi / 16.


Exercise 20: Quadrature Selection Diagnostic Suite
--------------------------------------------------

Write a benchmark comparison evaluating four distinct integrals with all four
Gaussian quadrature rules (Gauss-Legendre, Gauss-Laguerre, Gauss-Hermite, and
Gauss-Chebyshev) using :math:`n = 12` nodes each:
1. :math:`\int_{-1}^{1} \frac{1}{1 + x^2}\,dx`
2. :math:`\int_{0}^{\infty} x^2 e^{-x} \cos(x)\,dx`
3. :math:`\int_{-\infty}^{\infty} e^{-x^2} \cos(2x)\,dx`
4. :math:`\int_{-1}^{1} \frac{x^4}{\sqrt{1 - x^2}}\,dx`

Print a summary table comparing computed values against exact analytical results
and explain why matching the quadrature weight function to the integrand's
domain and singularity structure yields exponential accuracy.

Exercise 21: Surface Area of a Paraboloid of Revolution (Guided)
----------------------------------------------------------------

When a smooth curve :math:`y = f(x) \ge 0` on :math:`[a, b]` is revolved around
the :math:`x`-axis, the surface area of the resulting solid of revolution is
given by:


.. math::

   S = 2\pi \int_{a}^{b} f(x) \sqrt{1 + \left[f'(x)\right]^2}\,dx


Compute the lateral surface area of a parabolic dish generated by revolving
:math:`y = \sqrt{4px}` (with focal parameter :math:`p = 0.5`) over
:math:`x \in [0, 2]` around the :math:`x`-axis, and verify against the exact
analytical formula :math:`S = \frac{8\pi\sqrt{p}}{3}\left[(2 + p)^{3/2} - p^{3/2}\right]`.


.. code-block:: csharp

   // Step 1: Set p = 0.5 and note that for f(x) = sqrt(4 * p * x), the product
   //         f(x) * sqrt(1 + f'(x)^2) simplifies cleanly to 2 * sqrt(p * (x + p)).

   // Step 2: Evaluate the integral on [0, 2] using 8-point Gauss-Legendre quadrature
   //         mapped to [0, 2] and multiply by 2 * pi.

   // Step 3: Compare your numerical surface area against the exact analytical value
   //         and verify that the absolute error is below 1e-13.


Exercise 22: Numerical Proof — Volume of a Cylinder vs. Inscribed Cone
----------------------------------------------------------------------

Use disk integration of solids of revolution to demonstrate numerically that
the volume of a right circular cylinder of radius :math:`R = 2.5\text{ m}` and
height :math:`H = 6.0\text{ m}` is exactly three times the volume of a right
circular cone sharing the same base diameter and height:


.. math::

   V = \pi \int_{0}^{H} [r(x)]^2\,dx


where :math:`r_{\text{cyl}}(x) = R` for the cylinder and
:math:`r_{\text{cone}}(x) = \frac{R}{H} x` for the cone on :math:`x \in [0, H]`.

Your workflow must:
1. Evaluate both :math:`V_{\text{cyl}}` and :math:`V_{\text{cone}}` numerically
using 2-point Gauss-Legendre quadrature (and confirm why 2 points suffice for
degree-2 integrands) as well as composite trapezoidal integration with
:math:`N = 100` subintervals.
2. Compute the ratio :math:`V_{\text{cyl}} / V_{\text{cone}}` and verify that
it equals :math:`3.0` to machine precision under Gauss-Legendre quadrature,
while measuring the small discretization residual remaining in the trapezoidal rule.
3. Sweep across five pairs of :math:`(R, H)` values and print a verification table
confirming that :math:`V_{\text{cyl}} = 3 V_{\text{cone}}` holds universally.


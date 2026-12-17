
Exercises: Integration
======================

These exercises test your mastery of composite Trapezoidal integration
(``Trapz``, ``Cumtrapz``), adaptive Gauss-Legendre integration (``Integral``),
multi-dimensional integrals with constant and functional boundaries
(``Integral2``, ``Integral3``), specialized Gaussian quadratures
(``GaussLag``, ``GaussHer``, ``GaussChebf``, ``GaussChebg``), polynomial
integration (``Polyint``), and solids/surfaces of revolution covered in Chapter 8.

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

   // Step 2: Compute the total distance 's' using Trapz(t, v).

   // Step 3: Compute the cumulative distance profile using Cumtrapz(t, v) and
   //         plot both velocity v(t) and cumulative distance s(t) using PlotLib.


Exercise 2: Second-Order Convergence Rate of Composite Trapezoidal Rule
-----------------------------------------------------------------------

Evaluate the definite integral :math:`I = \int_{0}^{\pi} e^x \sin(x)\,dx = \frac{1 + e^\pi}{2}`
using ``Trapz`` on uniform grids with :math:`N = 10, 20, 40, 80, 160`
subintervals. Compute the absolute error :math:`E(N) = |I_N - I_{\text{exact}}|`
for each grid resolution, plot :math:`E(N)` versus step size :math:`h = \pi / N`
on a log-log scale, and verify that the slope is approximately :math:`2.0`
(:math:`\mathcal{O}(h^2)` convergence).

Exercise 3: Definite Integration with Integral and Polyval (Guided)
-------------------------------------------------------------------

Evaluate a polynomial and a transcendental integral over finite bounds using
SepalSolver's ``Integral`` routine and compare against exact calculus.


.. math::

   I_1 = \int_{-1}^{3} \left(2x^4 - 5x^2 + 3x + 4\right) dx, \qquad
   I_2 = \int_{1.5}^{4.5} \frac{\ln(x)}{x^2 + 1}\,dx



.. code-block:: csharp

   // Step 1: Evaluate I_1 using Integral(x => Polyval([2.0, 0.0, -5.0, 3.0, 4.0], x), -1, 3)
   //         and compare against the exact analytical value.

   // Step 2: Evaluate I_2 using Integral(x => Log(x) / (x * x + 1.0), 1.5, 4.5).

   // Step 3: Print both results formatted to 10 decimal places.


Exercise 4: Improper Integrals with Infinite Bounds Using Integral
------------------------------------------------------------------

Use ``Integral`` with ``inf`` as an integration limit to evaluate the following
convergent improper integrals and verify each against its exact closed-form value:


.. math::

   I_1 = \int_{0}^{\infty} \frac{1}{1 + x^4}\,dx = \frac{\pi}{2\sqrt{2}}, \qquad
   I_2 = \int_{0}^{\infty} x^2 e^{-x^2}\,dx = \frac{\sqrt{\pi}}{4}


Exercise 5: Double Integral over a Rectangular Domain via Integral2 (Guided)
----------------------------------------------------------------------------

Compute the total mass :math:`M` and center of mass :math:`(\bar{x}, \bar{y})`
of a flat rectangular plate :math:`[0, 2] \times [0, 3]` with spatially varying
surface density :math:`\rho(x, y) = 1 + x^2 + 2xy`:


.. math::

   M = \int_{0}^{2} \int_{0}^{3} \rho(x, y)\,dy\,dx, \qquad
   \bar{x} = \frac{1}{M}\int_{0}^{2}\int_{0}^{3} x\,\rho(x, y)\,dy\,dx



.. code-block:: csharp

   // Step 1: Define Func<double, double, double> rho = (x, y) => 1.0 + x * x + 2.0 * x * y.

   // Step 2: Compute total mass M = Integral2(rho, 0.0, 2.0, 0.0, 3.0) and first moment
   //         Mx = Integral2((x, y) => x * rho(x, y), 0.0, 2.0, 0.0, 3.0).

   // Step 3: Compute x_bar = Mx / M and verify against the exact values M = 32.0
   //         and x_bar = 1.25.


Exercise 6: Double Integral with Functional Boundaries via Integral2
--------------------------------------------------------------------

Evaluate the iterated integral over a triangular domain bounded by
:math:`0 \le x \le 1` and :math:`0 \le y \le 1 - x`:


.. math::

   I = \int_{0}^{1} \int_{0}^{1 - x} e^{x + y}\,dy\,dx


Pass the upper limit of :math:`y` as a lambda function ``x => 1.0 - x`` into
``Integral2``, and verify that the computed integral matches the exact
analytical value :math:`1.0` to within :math:`10^{-12}`.

Exercise 7: Gauss-Laguerre Quadrature and Degree Exactness (Guided)
-------------------------------------------------------------------

An :math:`n`-point Gauss-Laguerre rule integrates :math:`\int_{0}^{\infty} e^{-x} P(x)\,dx`
exactly whenever :math:`P(x)` is a polynomial of degree at most :math:`2n - 1`.
Verify this exactness bound using ``GaussLag``.


.. math::

   I = \int_{0}^{\infty} e^{-x} \left(x^5 - 4x^3 + 2x + 1\right) dx = 5! - 4(3!) + 2(1!) + 1 = 99



.. code-block:: csharp

   // Step 1: Define the polynomial integrand Func<double, double> f = x => Pow(x, 5) - 4 * Pow(x, 3) + 2 * x + 1.

   // Step 2: Evaluate GaussLag(f, 2) (exact up to degree 3) and GaussLag(f, 3)
   //         (exact up to degree 5).

   // Step 3: Compare both results against the exact value 99.0 and confirm that
   //         n = 3 achieves machine precision (< 1e-13).


Exercise 8: General Exponential Scaling and Planck Radiation Integral
---------------------------------------------------------------------

When a semi-infinite integral carries a general decay rate :math:`e^{-\alpha x}`
(:math:`\alpha > 0`), substituting :math:`u = \alpha x` yields
:math:`\int_{0}^{\infty} e^{-\alpha x} g(x)\,dx = \frac{1}{\alpha}\int_{0}^{\infty} e^{-u} g(u/\alpha)\,du`.

1. Evaluate :math:`\int_{0}^{\infty} x^2 e^{-3x}\,dx` using ``GaussLag`` and verify
that it equals :math:`\frac{2!}{3^3} = \frac{2}{27}`.
2. Evaluate the dimensionless blackbody radiation integral
:math:`J = \int_{0}^{\infty} \frac{x^3}{e^x - 1}\,dx = \frac{\pi^4}{15}` by rewriting
the integrand as :math:`e^{-x} \left(\frac{x^3}{1 - e^{-x}}\right)` (guarding
against division by zero near :math:`x = 0`) and calling ``GaussLag`` with
:math:`n = 16` and :math:`n = 32` points.

Exercise 9: Gauss-Hermite Quadrature for Gaussian Expectations (Guided)
-----------------------------------------------------------------------

Gauss-Hermite quadrature evaluates expectations under Gaussian weight
:math:`e^{-x^2}` over the entire real line :math:`(-\infty, \infty)` using
``GaussHer``:


.. math::

   \int_{-\infty}^{\infty} e^{-x^2} f(x)\,dx \approx \sum_{i=1}^{n} w_i f(x_i)



.. code-block:: csharp

   // Step 1: Compute the fourth raw moment of a standard normal variable Z ~ N(0, 1):
   //         E[Z^4] = (1 / sqrt(2*pi)) * int_{-inf}^{inf} exp(-z^2 / 2) * z^4 dz.

   // Step 2: Apply the change of variables z = sqrt(2) * x so the integral matches
   //         the canonical Gauss-Hermite weight exp(-x^2):
   //         E[Z^4] = (1 / sqrt(pi)) * int_{-inf}^{inf} exp(-x^2) * (sqrt(2) * x)^4 dx.

   // Step 3: Evaluate using GaussHer(x => 4.0 * Pow(x, 4), 3) / Sqrt(pi) and verify
   //         that the result equals the exact kurtosis value 3.0 to machine precision.


Exercise 10: Option Pricing Expectation via GaussHer
----------------------------------------------------

Under the Black-Scholes log-normal asset model, the terminal stock price at
maturity :math:`T` is :math:`S_T = S_0 \exp\left((r - \frac{1}{2}\sigma^2)T + \sigma\sqrt{T}\,Z\right)`
where :math:`Z \sim \mathcal{N}(0, 1)`. For :math:`S_0 = 100`, strike :math:`K = 105`,
risk-free rate :math:`r = 0.05`, volatility :math:`\sigma = 0.25`, and
:math:`T = 1.0\text{ yr}`, compute the European call price
:math:`C = e^{-rT}\,\mathbb{E}[\max(S_T - K, 0)]` using ``GaussHer`` with
:math:`n = 32` points and compare against the closed-form Black-Scholes formula.

Exercise 11: First- and Second-Kind Gauss-Chebyshev Quadrature (Guided)
-----------------------------------------------------------------------

Compare ``GaussChebf`` (weight :math:`(1 - x^2)^{-1/2}`) and ``GaussChebg``
(weight :math:`\sqrt{1 - x^2}`) on :math:`[-1, 1]` against exact analytical
Bessel and trigonometric identities:


.. math::

   I_1 = \int_{-1}^{1} \frac{\cos(x)}{\sqrt{1 - x^2}}\,dx = \pi J_0(1), \qquad
   I_2 = \int_{-1}^{1} \sqrt{1 - x^2}\, x^4\,dx = \frac{\pi}{16}



.. code-block:: csharp

   // Step 1: Evaluate I_1 using GaussChebf(x => Cos(x), n) for n = 4, 8, 12 and
   //         compare against pi * BesselJ(0, 1.0).

   // Step 2: Evaluate I_2 using GaussChebg(x => Pow(x, 4), 3) (exact up to degree 5)
   //         and verify agreement with pi / 16.0 to machine precision (< 1e-14).


Exercise 12: Thin Airfoil Circulation and Semicircular Moments via Gauss-Chebyshev
----------------------------------------------------------------------------------

In classical thin-airfoil aerodynamics, section lift and zero-lift angle of
attack involve Chebyshev-weighted integrals on :math:`[-1, 1]`:
1. Given a parabolic camber line :math:`z_c(x) = 4 m x(1 - x)` with maximum
camber :math:`m = 0.04` mapped to :math:`t \in [-1, 1]` via
:math:`x = \frac{1}{2}(1 - t)`, compute the zero-lift angle of attack
using ``GaussChebf`` and verify that it equals :math:`-2m` radians.
2. Compute the semicircular moment integral
:math:`\int_{-1}^{1} \sqrt{1 - x^2}\,(3x^2 + 2x + 1)\,dx` using ``GaussChebg``
and verify against its exact analytical value :math:`\frac{7\pi}{8}`.

Exercise 13: Exact Polynomial Integration vs. Integral (Guided)
---------------------------------------------------------------

Compare SepalSolver's exact coefficient-based polynomial integration
(``Polyint`` + ``Polyval``) against numerical quadrature (``Integral``) on
high-degree polynomials.


.. code-block:: csharp

   // Step 1: Define a degree-9 polynomial P(x) with descending coefficients
   //         double[] p = [1, -2, 3, -4, 5, -6, 7, -8, 9, -10].

   // Step 2: Compute the exact definite integral on [-1, 2] using Polyint and Polyval.

   // Step 3: Compute the same integral using Integral(x => Polyval(p, x), -1, 2)
   //         and confirm agreement to machine precision (< 1e-13).


Exercise 14: Moment of Inertia of a Polynomial Beam Cross-Section
-----------------------------------------------------------------

A structural beam cross-section has width profile :math:`b(y) = 0.12 - 0.8 y^2 + 4.0 y^4\text{ m}`
for :math:`y \in [-0.25, 0.25]\text{ m}`. Using polynomial multiplication
(``Conv``) and polynomial integration (``Polyint``), compute the cross-sectional
area :math:`A = \int_{-0.25}^{0.25} b(y)\,dy` and the area moment of inertia
:math:`I_x = \int_{-0.25}^{0.25} y^2 b(y)\,dy` exactly, and cross-check with ``Integral``.

Exercise 15: Integrable Endpoint Singularity Removal (Guided)
-------------------------------------------------------------

Consider the improper integral :math:`I = \int_{0}^{1} \frac{\cos(x)}{\sqrt{x}}\,dx`,
whose integrand blows up at :math:`x = 0`. Apply the change of variable
:math:`x = u^2` (:math:`dx = 2u\,du`) to remove the singularity analytically.


.. math::

   I = \int_{0}^{1} \frac{\cos(x)}{\sqrt{x}}\,dx = 2 \int_{0}^{1} \cos(u^2)\,du



.. code-block:: csharp

   // Step 1: Evaluate the transformed smooth integral 2.0 * Integral(u => Cos(u * u), 0, 1).

   // Step 2: Compare against calling Integral(x => Cos(x) / Sqrt(x), 0, 1) directly
   //         and compare accuracy and evaluation efficiency.


Exercise 16: Arc Length of an Elliptical Orbit
----------------------------------------------

Compute the perimeter :math:`L` of an ellipse with semi-major axis :math:`a = 5.0`
and semi-minor axis :math:`b = 3.0` (eccentricity :math:`e = \sqrt{1 - b^2/a^2} = 0.8`)
using ``Integral`` on the complete elliptic integral of the second kind:


.. math::

   L = 4a \int_{0}^{\pi / 2} \sqrt{1 - e^2 \sin^2\theta}\,d\theta


Compare your result against Ramanujan's analytical perimeter approximation and
plot perimeter :math:`L` versus eccentricity :math:`e \in [0.0, 0.99]`.

Exercise 17: Triple Integral for Volume and Mass of a Sphere Octant (Guided)
----------------------------------------------------------------------------

Use ``Integral3`` with functional boundaries to compute the total mass of the
positive octant (:math:`x, y, z \ge 0`) of a unit sphere :math:`x^2 + y^2 + z^2 \le 1`
with density :math:`\rho(x, y, z) = x + y + z + 1`:


.. math::

   M = \int_{0}^{1} \int_{0}^{\sqrt{1 - x^2}} \int_{0}^{\sqrt{1 - x^2 - y^2}} (x + y + z + 1)\,dz\,dy\,dx



.. code-block:: csharp

   // Step 1: Define Func<double, double, double, double> rho = (x, y, z) => x + y + z + 1.0.

   // Step 2: Define functional upper bounds Func<double, double> y2 = x => Sqrt(Max(0.0, 1.0 - x * x))
   //         and Func<double, double, double> z2 = (x, y) => Sqrt(Max(0.0, 1.0 - x * x - y * y)).

   // Step 3: Call Integral3(rho, 0.0, 1.0, 0.0, y2, 0.0, z2) and verify agreement with
   //         the exact analytical value pi / 6.0 + 3.0 * pi / 16.0.


Exercise 18: Volume of a Torus via Disk/Washer Integration
----------------------------------------------------------

A torus with major radius :math:`R = 5.0` and minor radius :math:`r = 2.0` is
formed by revolving the circle :math:`(x - R)^2 + y^2 = r^2` around the
:math:`y`-axis. Using the washer method
:math:`V = \pi \int_{-r}^{r} \left[\left(R + \sqrt{r^2 - y^2}\right)^2 - \left(R - \sqrt{r^2 - y^2}\right)^2\right] dy`,
compute the volume with ``Integral`` (and cross-check using ``GaussChebg``) to
verify Pappus's centroid theorem :math:`V = 2\pi^2 R r^2`.

Exercise 19: Surface Area of a Paraboloid of Revolution (Guided)
----------------------------------------------------------------

When a smooth curve :math:`y = f(x) \ge 0` on :math:`[a, b]` is revolved around
the :math:`x`-axis, the surface area of the resulting solid of revolution is:


.. math::

   S = 2\pi \int_{a}^{b} f(x) \sqrt{1 + \left[f'(x)\right]^2}\,dx


Compute the lateral surface area of a parabolic reflector generated by revolving
:math:`y = \sqrt{4px}` (with focal parameter :math:`p = 0.5`) over
:math:`x \in [0, 2]` around the :math:`x`-axis, and verify against the exact
analytical formula :math:`S = \frac{8\pi\sqrt{p}}{3}\left[(2 + p)^{3/2} - p^{3/2}\right]`.


.. code-block:: csharp

   // Step 1: Set p = 0.5 and note that for f(x) = Sqrt(4.0 * p * x), the product
   //         f(x) * Sqrt(1 + df(x)^2) simplifies cleanly to 2.0 * Sqrt(p * (x + p)).

   // Step 2: Evaluate S = 2.0 * pi * Integral(x => 2.0 * Sqrt(p * (x + p)), 0.0, 2.0).

   // Step 3: Compare your numerical surface area against the exact analytical value
   //         and verify that the absolute error is below 1e-13.


Exercise 20: Numerical Proof — Volume of a Cylinder vs. Inscribed Cone
----------------------------------------------------------------------

Use disk integration of solids of revolution to demonstrate numerically that
the volume of a right circular cylinder of radius :math:`R = 2.5\text{ m}` and
height :math:`H = 6.0\text{ m}` is typically three times the volume of a right
circular cone sharing the same base diameter and height:


.. math::

   V = \pi \int_{0}^{H} [r(x)]^2\,dx


where :math:`r_{\text{cyl}}(x) = R` for the cylinder and
:math:`r_{\text{cone}}(x) = \frac{R}{H} x` for the cone on :math:`x \in [0, H]`.

Your workflow must:
1. Evaluate both :math:`V_{\text{cyl}}` and :math:`V_{\text{cone}}` numerically
using ``Integral`` as well as ``Trapz`` on a uniform grid with :math:`N = 100`
subintervals.
2. Compute the ratio :math:`V_{\text{cyl}} / V_{\text{cone}}` and verify that
it equals :math:`3.0` to machine precision under ``Integral``, while
measuring the small discretization residual remaining in ``Trapz``.
3. Sweep across five pairs of :math:`(R, H)` values and print a verification table
confirming that :math:`V_{\text{cyl}} = 3 V_{\text{cone}}` holds across all dimensions.

Exercise 21: Surface Area of a Sphere and Ellipsoid Zone
--------------------------------------------------------

Revolve the upper semicircle :math:`y = \sqrt{R^2 - x^2}` (:math:`R = 3.0`)
around the :math:`x`-axis over a spherical zone :math:`x \in [-1.5, 2.0]` and
compute its lateral surface area using ``Integral`` and the surface of
revolution formula :math:`S = 2\pi \int_{a}^{b} y\sqrt{1 + (y')^2}\,dx`.
Verify that the area depends solely on the zone height :math:`h = b - a`
(:math:`S = 2\pi R h`), and confirm the full sphere area :math:`4\pi R^2`
when integrating over :math:`[-R, R]`.

Exercise 22: Quadrature Selection Diagnostic Suite
--------------------------------------------------

Write a benchmark comparison evaluating five distinct integrals using the
specialized SepalSolver routines (``Integral``, ``GaussLag``, ``GaussHer``,
``GaussChebf``, and ``GaussChebg``):
1. :math:`\int_{-1}^{1} \frac{1}{1 + x^2}\,dx = \frac{\pi}{2}` (``Integral``)
2. :math:`\int_{0}^{\infty} x^2 e^{-x} \cos(x)\,dx = -\frac{1}{2}` (``GaussLag``)
3. :math:`\int_{-\infty}^{\infty} e^{-x^2} \cos(2x)\,dx = \frac{\sqrt{\pi}}{e}` (``GaussHer``)
4. :math:`\int_{-1}^{1} \frac{x^4}{\sqrt{1 - x^2}}\,dx = \frac{3\pi}{8}` (``GaussChebf``)
5. :math:`\int_{-1}^{1} \sqrt{1 - x^2}\, x^2\,dx = \frac{\pi}{8}` (``GaussChebg``)

Print a summary table comparing computed values against exact analytical results
and explain why matching the quadrature weight function to the integrand's
domain and singularity structure yields rapid convergence.


Exercises: Integration
======================

These exercises test your mastery of composite Trapezoidal integration
(``Trapz``, ``Cumtrapz``), adaptive Gauss-Legendre integration (``Integral``),
multi-dimensional integrals with constant and functional boundaries
(``Integral2``, ``Integral3``), specialized Gaussian quadratures
(``GaussLag``, ``GaussHer``, ``GaussChebf``, ``GaussChebg``), polynomial
integration (``Polyint``), and solids/surfaces of revolution covered in Chapter 8.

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

   // Step 2: Compute the total distance 's' using Trapz(t, v).

   // Step 3: Compute the cumulative distance profile using Cumtrapz(t, v) and
   //         plot both velocity v(t) and cumulative distance s(t) using PlotLib.


Exercise 2: Second-Order Convergence Rate of Composite Trapezoidal Rule
-----------------------------------------------------------------------

Evaluate the definite integral :math:`I = \int_{0}^{\pi} e^x \sin(x)\,dx = \frac{1 + e^\pi}{2}`
using ``Trapz`` on uniform grids with :math:`N = 10, 20, 40, 80, 160`
subintervals. Compute the absolute error :math:`E(N) = |I_N - I_{\text{exact}}|`
for each grid resolution, plot :math:`E(N)` versus step size :math:`h = \pi / N`
on a log-log scale, and verify that the slope is approximately :math:`2.0`
(:math:`\mathcal{O}(h^2)` convergence).

Exercise 3: Definite Integration with Integral and Polyval (Guided)
-------------------------------------------------------------------

Evaluate a polynomial and a transcendental integral over finite bounds using
SepalSolver's ``Integral`` routine and compare against exact calculus.


.. math::

   I_1 = \int_{-1}^{3} \left(2x^4 - 5x^2 + 3x + 4\right) dx, \qquad
   I_2 = \int_{1.5}^{4.5} \frac{\ln(x)}{x^2 + 1}\,dx



.. code-block:: csharp

   // Step 1: Evaluate I_1 using Integral(x => Polyval([2.0, 0.0, -5.0, 3.0, 4.0], x), -1, 3)
   //         and compare against the exact analytical value.

   // Step 2: Evaluate I_2 using Integral(x => Log(x) / (x * x + 1.0), 1.5, 4.5).

   // Step 3: Print both results formatted to 10 decimal places.


Exercise 4: Improper Integrals with Infinite Bounds Using Integral
------------------------------------------------------------------

Use ``Integral`` with ``inf`` as an integration limit to evaluate the following
convergent improper integrals and verify each against its exact closed-form value:


.. math::

   I_1 = \int_{0}^{\infty} \frac{1}{1 + x^4}\,dx = \frac{\pi}{2\sqrt{2}}, \qquad
   I_2 = \int_{0}^{\infty} x^2 e^{-x^2}\,dx = \frac{\sqrt{\pi}}{4}


Exercise 5: Double Integral over a Rectangular Domain via Integral2 (Guided)
----------------------------------------------------------------------------

Compute the total mass :math:`M` and center of mass :math:`(\bar{x}, \bar{y})`
of a flat rectangular plate :math:`[0, 2] \times [0, 3]` with spatially varying
surface density :math:`\rho(x, y) = 1 + x^2 + 2xy`:


.. math::

   M = \int_{0}^{2} \int_{0}^{3} \rho(x, y)\,dy\,dx, \qquad
   \bar{x} = \frac{1}{M}\int_{0}^{2}\int_{0}^{3} x\,\rho(x, y)\,dy\,dx



.. code-block:: csharp

   // Step 1: Define Func<double, double, double> rho = (x, y) => 1.0 + x * x + 2.0 * x * y.

   // Step 2: Compute total mass M = Integral2(rho, 0.0, 2.0, 0.0, 3.0) and first moment
   //         Mx = Integral2((x, y) => x * rho(x, y), 0.0, 2.0, 0.0, 3.0).

   // Step 3: Compute x_bar = Mx / M and verify against the exact values M = 32.0
   //         and x_bar = 1.25.


Exercise 6: Double Integral with Functional Boundaries via Integral2
--------------------------------------------------------------------

Evaluate the iterated integral over a triangular domain bounded by
:math:`0 \le x \le 1` and :math:`0 \le y \le 1 - x`:


.. math::

   I = \int_{0}^{1} \int_{0}^{1 - x} e^{x + y}\,dy\,dx


Pass the upper limit of :math:`y` as a lambda function ``x => 1.0 - x`` into
``Integral2``, and verify that the computed integral matches the exact
analytical value :math:`1.0` to within :math:`10^{-12}`.

Exercise 7: Gauss-Laguerre Quadrature and Degree Exactness (Guided)
-------------------------------------------------------------------

An :math:`n`-point Gauss-Laguerre rule integrates :math:`\int_{0}^{\infty} e^{-x} P(x)\,dx`
exactly whenever :math:`P(x)` is a polynomial of degree at most :math:`2n - 1`.
Verify this exactness bound using ``GaussLag``.


.. math::

   I = \int_{0}^{\infty} e^{-x} \left(x^5 - 4x^3 + 2x + 1\right) dx = 5! - 4(3!) + 2(1!) + 1 = 99



.. code-block:: csharp

   // Step 1: Define the polynomial integrand Func<double, double> f = x => Pow(x, 5) - 4 * Pow(x, 3) + 2 * x + 1.

   // Step 2: Evaluate GaussLag(f, 2) (exact up to degree 3) and GaussLag(f, 3)
   //         (exact up to degree 5).

   // Step 3: Compare both results against the exact value 99.0 and confirm that
   //         n = 3 achieves machine precision (< 1e-13).


Exercise 8: General Exponential Scaling and Planck Radiation Integral
---------------------------------------------------------------------

When a semi-infinite integral carries a general decay rate :math:`e^{-\alpha x}`
(:math:`\alpha > 0`), substituting :math:`u = \alpha x` yields
:math:`\int_{0}^{\infty} e^{-\alpha x} g(x)\,dx = \frac{1}{\alpha}\int_{0}^{\infty} e^{-u} g(u/\alpha)\,du`.

1. Evaluate :math:`\int_{0}^{\infty} x^2 e^{-3x}\,dx` using ``GaussLag`` and verify
that it equals :math:`\frac{2!}{3^3} = \frac{2}{27}`.
2. Evaluate the dimensionless blackbody radiation integral
:math:`J = \int_{0}^{\infty} \frac{x^3}{e^x - 1}\,dx = \frac{\pi^4}{15}` by rewriting
the integrand as :math:`e^{-x} \left(\frac{x^3}{1 - e^{-x}}\right)` (guarding
against division by zero near :math:`x = 0`) and calling ``GaussLag`` with
:math:`n = 16` and :math:`n = 32` points.

Exercise 9: Gauss-Hermite Quadrature for Gaussian Expectations (Guided)
-----------------------------------------------------------------------

Gauss-Hermite quadrature evaluates expectations under Gaussian weight
:math:`e^{-x^2}` over the entire real line :math:`(-\infty, \infty)` using
``GaussHer``:


.. math::

   \int_{-\infty}^{\infty} e^{-x^2} f(x)\,dx \approx \sum_{i=1}^{n} w_i f(x_i)



.. code-block:: csharp

   // Step 1: Compute the fourth raw moment of a standard normal variable Z ~ N(0, 1):
   //         E[Z^4] = (1 / sqrt(2*pi)) * int_{-inf}^{inf} exp(-z^2 / 2) * z^4 dz.

   // Step 2: Apply the change of variables z = sqrt(2) * x so the integral matches
   //         the canonical Gauss-Hermite weight exp(-x^2):
   //         E[Z^4] = (1 / sqrt(pi)) * int_{-inf}^{inf} exp(-x^2) * (sqrt(2) * x)^4 dx.

   // Step 3: Evaluate using GaussHer(x => 4.0 * Pow(x, 4), 3) / Sqrt(pi) and verify
   //         that the result equals the exact kurtosis value 3.0 to machine precision.


Exercise 10: Option Pricing Expectation via GaussHer
----------------------------------------------------

Under the Black-Scholes log-normal asset model, the terminal stock price at
maturity :math:`T` is :math:`S_T = S_0 \exp\left((r - \frac{1}{2}\sigma^2)T + \sigma\sqrt{T}\,Z\right)`
where :math:`Z \sim \mathcal{N}(0, 1)`. For :math:`S_0 = 100`, strike :math:`K = 105`,
risk-free rate :math:`r = 0.05`, volatility :math:`\sigma = 0.25`, and
:math:`T = 1.0\text{ yr}`, compute the European call price
:math:`C = e^{-rT}\,\mathbb{E}[\max(S_T - K, 0)]` using ``GaussHer`` with
:math:`n = 32` points and compare against the closed-form Black-Scholes formula.

Exercise 11: First- and Second-Kind Gauss-Chebyshev Quadrature (Guided)
-----------------------------------------------------------------------

Compare ``GaussChebf`` (weight :math:`(1 - x^2)^{-1/2}`) and ``GaussChebg``
(weight :math:`\sqrt{1 - x^2}`) on :math:`[-1, 1]` against exact analytical
Bessel and trigonometric identities:


.. math::

   I_1 = \int_{-1}^{1} \frac{\cos(x)}{\sqrt{1 - x^2}}\,dx = \pi J_0(1), \qquad
   I_2 = \int_{-1}^{1} \sqrt{1 - x^2}\, x^4\,dx = \frac{\pi}{16}



.. code-block:: csharp

   // Step 1: Evaluate I_1 using GaussChebf(x => Cos(x), n) for n = 4, 8, 12 and
   //         compare against pi * BesselJ(0, 1.0).

   // Step 2: Evaluate I_2 using GaussChebg(x => Pow(x, 4), 3) (exact up to degree 5)
   //         and verify agreement with pi / 16.0 to machine precision (< 1e-14).


Exercise 12: Thin Airfoil Circulation and Semicircular Moments via Gauss-Chebyshev
----------------------------------------------------------------------------------

In classical thin-airfoil aerodynamics, section lift and zero-lift angle of
attack involve Chebyshev-weighted integrals on :math:`[-1, 1]`:
1. Given a parabolic camber line :math:`z_c(x) = 4 m x(1 - x)` with maximum
camber :math:`m = 0.04` mapped to :math:`t \in [-1, 1]` via
:math:`x = \frac{1}{2}(1 - t)`, compute the zero-lift angle of attack
using ``GaussChebf`` and verify that it equals :math:`-2m` radians.
2. Compute the semicircular moment integral
:math:`\int_{-1}^{1} \sqrt{1 - x^2}\,(3x^2 + 2x + 1)\,dx` using ``GaussChebg``
and verify against its exact analytical value :math:`\frac{7\pi}{8}`.

Exercise 13: Exact Polynomial Integration vs. Integral (Guided)
---------------------------------------------------------------

Compare SepalSolver's exact coefficient-based polynomial integration
(``Polyint`` + ``Polyval``) against numerical quadrature (``Integral``) on
high-degree polynomials.


.. code-block:: csharp

   // Step 1: Define a degree-9 polynomial P(x) with descending coefficients
   //         double[] p = [1, -2, 3, -4, 5, -6, 7, -8, 9, -10].

   // Step 2: Compute the exact definite integral on [-1, 2] using Polyint and Polyval.

   // Step 3: Compute the same integral using Integral(x => Polyval(p, x), -1, 2)
   //         and confirm agreement to machine precision (< 1e-13).


Exercise 14: Moment of Inertia of a Polynomial Beam Cross-Section
-----------------------------------------------------------------

A structural beam cross-section has width profile :math:`b(y) = 0.12 - 0.8 y^2 + 4.0 y^4\text{ m}`
for :math:`y \in [-0.25, 0.25]\text{ m}`. Using polynomial multiplication
(``Conv``) and polynomial integration (``Polyint``), compute the cross-sectional
area :math:`A = \int_{-0.25}^{0.25} b(y)\,dy` and the area moment of inertia
:math:`I_x = \int_{-0.25}^{0.25} y^2 b(y)\,dy` exactly, and cross-check with ``Integral``.

Exercise 15: Integrable Endpoint Singularity Removal (Guided)
-------------------------------------------------------------

Consider the improper integral :math:`I = \int_{0}^{1} \frac{\cos(x)}{\sqrt{x}}\,dx`,
whose integrand blows up at :math:`x = 0`. Apply the change of variable
:math:`x = u^2` (:math:`dx = 2u\,du`) to remove the singularity analytically.


.. math::

   I = \int_{0}^{1} \frac{\cos(x)}{\sqrt{x}}\,dx = 2 \int_{0}^{1} \cos(u^2)\,du



.. code-block:: csharp

   // Step 1: Evaluate the transformed smooth integral 2.0 * Integral(u => Cos(u * u), 0, 1).

   // Step 2: Compare against calling Integral(x => Cos(x) / Sqrt(x), 0, 1) directly
   //         and compare accuracy and evaluation efficiency.


Exercise 16: Arc Length of an Elliptical Orbit
----------------------------------------------

Compute the perimeter :math:`L` of an ellipse with semi-major axis :math:`a = 5.0`
and semi-minor axis :math:`b = 3.0` (eccentricity :math:`e = \sqrt{1 - b^2/a^2} = 0.8`)
using ``Integral`` on the complete elliptic integral of the second kind:


.. math::

   L = 4a \int_{0}^{\pi / 2} \sqrt{1 - e^2 \sin^2\theta}\,d\theta


Compare your result against Ramanujan's analytical perimeter approximation and
plot perimeter :math:`L` versus eccentricity :math:`e \in [0.0, 0.99]`.

Exercise 17: Triple Integral for Volume and Mass of a Sphere Octant (Guided)
----------------------------------------------------------------------------

Use ``Integral3`` with functional boundaries to compute the total mass of the
positive octant (:math:`x, y, z \ge 0`) of a unit sphere :math:`x^2 + y^2 + z^2 \le 1`
with density :math:`\rho(x, y, z) = x + y + z + 1`:


.. math::

   M = \int_{0}^{1} \int_{0}^{\sqrt{1 - x^2}} \int_{0}^{\sqrt{1 - x^2 - y^2}} (x + y + z + 1)\,dz\,dy\,dx



.. code-block:: csharp

   // Step 1: Define Func<double, double, double, double> rho = (x, y, z) => x + y + z + 1.0.

   // Step 2: Define functional upper bounds Func<double, double> y2 = x => Sqrt(Max(0.0, 1.0 - x * x))
   //         and Func<double, double, double> z2 = (x, y) => Sqrt(Max(0.0, 1.0 - x * x - y * y)).

   // Step 3: Call Integral3(rho, 0.0, 1.0, 0.0, y2, 0.0, z2) and verify agreement with
   //         the exact analytical value pi / 6.0 + 3.0 * pi / 16.0.


Exercise 18: Volume of a Torus via Disk/Washer Integration
----------------------------------------------------------

A torus with major radius :math:`R = 5.0` and minor radius :math:`r = 2.0` is
formed by revolving the circle :math:`(x - R)^2 + y^2 = r^2` around the
:math:`y`-axis. Using the washer method
:math:`V = \pi \int_{-r}^{r} \left[\left(R + \sqrt{r^2 - y^2}\right)^2 - \left(R - \sqrt{r^2 - y^2}\right)^2\right] dy`,
compute the volume with ``Integral`` (and cross-check using ``GaussChebg``) to
verify Pappus's centroid theorem :math:`V = 2\pi^2 R r^2`.

Exercise 19: Surface Area of a Paraboloid of Revolution (Guided)
----------------------------------------------------------------

When a smooth curve :math:`y = f(x) \ge 0` on :math:`[a, b]` is revolved around
the :math:`x`-axis, the surface area of the resulting solid of revolution is:


.. math::

   S = 2\pi \int_{a}^{b} f(x) \sqrt{1 + \left[f'(x)\right]^2}\,dx


Compute the lateral surface area of a parabolic reflector generated by revolving
:math:`y = \sqrt{4px}` (with focal parameter :math:`p = 0.5`) over
:math:`x \in [0, 2]` around the :math:`x`-axis, and verify against the exact
analytical formula :math:`S = \frac{8\pi\sqrt{p}}{3}\left[(2 + p)^{3/2} - p^{3/2}\right]`.


.. code-block:: csharp

   // Step 1: Set p = 0.5 and note that for f(x) = Sqrt(4.0 * p * x), the product
   //         f(x) * Sqrt(1 + df(x)^2) simplifies cleanly to 2.0 * Sqrt(p * (x + p)).

   // Step 2: Evaluate S = 2.0 * pi * Integral(x => 2.0 * Sqrt(p * (x + p)), 0.0, 2.0).

   // Step 3: Compare your numerical surface area against the exact analytical value
   //         and verify that the absolute error is below 1e-13.


Exercise 20: Numerical Proof — Volume of a Cylinder vs. Inscribed Cone
----------------------------------------------------------------------

Use disk integration of solids of revolution to demonstrate numerically that
the volume of a right circular cylinder of radius :math:`R = 2.5\text{ m}` and
height :math:`H = 6.0\text{ m}` is typically three times the volume of a right
circular cone sharing the same base diameter and height:


.. math::

   V = \pi \int_{0}^{H} [r(x)]^2\,dx


where :math:`r_{\text{cyl}}(x) = R` for the cylinder and
:math:`r_{\text{cone}}(x) = \frac{R}{H} x` for the cone on :math:`x \in [0, H]`.

Your workflow must:
1. Evaluate both :math:`V_{\text{cyl}}` and :math:`V_{\text{cone}}` numerically
using ``Integral`` as well as ``Trapz`` on a uniform grid with :math:`N = 100`
subintervals.
2. Compute the ratio :math:`V_{\text{cyl}} / V_{\text{cone}}` and verify that
it equals :math:`3.0` to machine precision under ``Integral``, while
measuring the small discretization residual remaining in ``Trapz``.
3. Sweep across five pairs of :math:`(R, H)` values and print a verification table
confirming that :math:`V_{\text{cyl}} = 3 V_{\text{cone}}` holds across all dimensions.

Exercise 21: Surface Area of a Sphere and Ellipsoid Zone
--------------------------------------------------------

Revolve the upper semicircle :math:`y = \sqrt{R^2 - x^2}` (:math:`R = 3.0`)
around the :math:`x`-axis over a spherical zone :math:`x \in [-1.5, 2.0]` and
compute its lateral surface area using ``Integral`` and the surface of
revolution formula :math:`S = 2\pi \int_{a}^{b} y\sqrt{1 + (y')^2}\,dx`.
Verify that the area depends solely on the zone height :math:`h = b - a`
(:math:`S = 2\pi R h`), and confirm the full sphere area :math:`4\pi R^2`
when integrating over :math:`[-R, R]`.

Exercise 22: Quadrature Selection Diagnostic Suite
--------------------------------------------------

Write a benchmark comparison evaluating five distinct integrals using the
specialized SepalSolver routines (``Integral``, ``GaussLag``, ``GaussHer``,
``GaussChebf``, and ``GaussChebg``):
1. :math:`\int_{-1}^{1} \frac{1}{1 + x^2}\,dx = \frac{\pi}{2}` (``Integral``)
2. :math:`\int_{0}^{\infty} x^2 e^{-x} \cos(x)\,dx = -\frac{1}{2}` (``GaussLag``)
3. :math:`\int_{-\infty}^{\infty} e^{-x^2} \cos(2x)\,dx = \frac{\sqrt{\pi}}{e}` (``GaussHer``)
4. :math:`\int_{-1}^{1} \frac{x^4}{\sqrt{1 - x^2}}\,dx = \frac{3\pi}{8}` (``GaussChebf``)
5. :math:`\int_{-1}^{1} \sqrt{1 - x^2}\, x^2\,dx = \frac{\pi}{8}` (``GaussChebg``)

Print a summary table comparing computed values against exact analytical results
and explain why matching the quadrature weight function to the integrand's
domain and singularity structure yields rapid convergence.


Exercise
========


Exercises: Special Functions
============================

These exercises test your mastery of orthogonal polynomials (Legendre,
Chebyshev, Laguerre, Hermite), Bessel functions and their engineering
applications, error and Gamma-family functions, generalized hypergeometric
functions, and Mittag-Leffler functions covered in Chapter 5.

Exercise 1: Legendre Polynomial Orthogonality and Normalization (Guided)
------------------------------------------------------------------------

Legendre polynomials :math:`P_n(x)` are orthogonal on :math:`[-1, 1]` with
unit weight :math:`w(x) = 1`:


.. math::

   \int_{-1}^{1} P_m(x) P_n(x)\,dx = \frac{2}{2n + 1} \delta_{mn}



.. code-block:: csharp

   // Step 1: Build a fine quadrature or Simpson grid 'x' on [-1, 1] with 2001 points.

   // Step 2: Evaluate Legendre polynomials P_3(x) and P_4(x) using SepalSolver's
   //         Legendre function.

   // Step 3: Numerically integrate P_3(x) * P_4(x) over [-1, 1] and confirm that
   //         the inner product is below 1e-13.

   // Step 4: Numerically integrate P_4(x)^2 over [-1, 1] and verify agreement with
   //         the exact analytical norm 2.0 / 9.0.


Exercise 2: Bonnet's Three-Term Recurrence for Legendre Polynomials
-------------------------------------------------------------------

Verify Bonnet's recurrence relation :math:`(n + 1)P_{n+1}(x) = (2n + 1)x P_n(x) - n P_{n-1}(x)`
for :math:`n = 1, \dots, 6` at :math:`x = 0.65` by comparing recursive values
against SepalSolver's built-in Legendre evaluator, and plot :math:`P_0(x)`
through :math:`P_5(x)` on :math:`[-1, 1]`.

Exercise 3: Chebyshev Minimax Equioscillation Property (Guided)
---------------------------------------------------------------

Chebyshev polynomials of the first kind :math:`T_n(x) = \cos(n \arccos x)`
minimize the maximum norm on :math:`[-1, 1]` among all monic polynomials of
degree :math:`n` when scaled by :math:`2^{1-n}`.


.. code-block:: csharp

   // Step 1: Create a 500-point grid 'x' on [-1, 1] and evaluate T_5(x) using
   //         SepalSolver's Chebyshev function.

   // Step 2: Construct the monic Chebyshev polynomial M_5(x) = T_5(x) / 16.0
   //         and compare its max norm on [-1, 1] against x^5.

   // Step 3: Plot T_1(x), T_2(x), T_3(x), and T_4(x) on [-1, 1] and verify that
   //         all extrema attain +/- 1.


Exercise 4: Chebyshev Orthogonality with Singular Weight
--------------------------------------------------------

Verify the weighted orthogonality of Chebyshev polynomials of the first kind:


.. math::

   \int_{-1}^{1} \frac{T_m(x) T_n(x)}{\sqrt{1 - x^2}}\,dx = \begin{cases}
   0, & m \ne n \\
   \pi / 2, & m = n > 0
   \end{cases}


Use the trigonometric substitution :math:`x = \cos\theta` to avoid endpoint
singularities at :math:`x = \pm 1`, and verify both :math:`(m, n) = (2, 5)`
and :math:`(m, n) = (4, 4)`.

Exercise 5: Laguerre and Hermite Polynomials in Physics (Guided)
----------------------------------------------------------------

Laguerre polynomials :math:`L_n(x)` govern radial wavefunctions of the
hydrogen atom, while physicists' Hermite polynomials :math:`H_n(x)` define
quantum harmonic oscillator eigenstates.


.. code-block:: csharp

   // Step 1: Evaluate Laguerre polynomials L_0(x) through L_4(x) on x in [0, 8]
   //         and verify their weighted orthogonality with weight exp(-x) on [0, 40].

   // Step 2: Evaluate Hermite polynomials H_0(x) through H_4(x) on x in [-3, 3]
   //         and verify that H_n(-x) = (-1)^n H_n(x) (parity symmetry).

   // Step 3: Plot the first four harmonic oscillator eigenfunctions
   //         psi_n(x) = exp(-x^2 / 2) * H_n(x) / sqrt(2^n * n! * sqrt(pi)).


Exercise 6: Bessel's Differential Equation Residual Check
---------------------------------------------------------

Verify numerically that the Bessel functions of the first and second kind,
:math:`J_\nu(x)` and :math:`Y_\nu(x)`, satisfy Bessel's differential equation
for order :math:`\nu = 2` at :math:`x = 3.5`:


.. math::

   x^2 y'' + x y' + (x^2 - \nu^2) y = 0


Approximate :math:`y'` and :math:`y''` using fourth-order central finite
differences with step :math:`h = 10^{-4}` and confirm that the residual is
below :math:`10^{-10}`.

Exercise 7: Zeros of Bessel Functions and Drumhead Vibration Modes (Guided)
---------------------------------------------------------------------------

The axisymmetric vibration frequencies of a circular membrane of radius :math:`R`
are proportional to the positive zeros :math:`\alpha_{0,k}` of :math:`J_0(x)`.


.. code-block:: csharp

   // Step 1: Evaluate J_0(x) on [0, 15] with 1000 points and plot the curve to
   //         locate the first four sign changes visually.

   // Step 2: Use SepalSolver's scalar root finder (Fzero) bracketed around each
   //         sign change to compute the first four zeros alpha_{0,1} ... alpha_{0,4}
   //         to 1e-12 accuracy.

   // Step 3: Compute the frequency ratios alpha_{0,k} / alpha_{0,1} and compare
   //         them against integer harmonics (1, 2, 3, 4).


Exercise 8: Modified Bessel Functions and Cylindrical Fin Heat Transfer
-----------------------------------------------------------------------

The temperature excess profile along an infinitely long cylindrical pin fin
involves modified Bessel functions :math:`I_0(x)` and :math:`K_0(x)`. Plot
:math:`I_0(x)`, :math:`I_1(x)`, :math:`K_0(x)`, and :math:`K_1(x)` over
:math:`x \in [0.2, 4.0]`, verify the Wronskian identity
:math:`I_\nu(x) K_{\nu+1}(x) + I_{\nu+1}(x) K_\nu(x) = \frac{1}{x}` for
:math:`\nu = 0`, and check exponential growth versus decay at large :math:`x`.

Exercise 9: Reservoir Water Influx Estimation via Bessel Functions (Guided)
---------------------------------------------------------------------------

In radial unsteady-state reservoir engineering (van Everdingen-Hurst model),
cumulative dimensionless water influx :math:`W_{eD}(t_D)` into an oil reservoir
from a surrounding infinite aquifer is computed via Laplace-domain or
Bessel-series solutions involving :math:`J_0, J_1, Y_0, Y_1`.


.. math::

   W_{eD}(t_D) = \frac{4}{\pi^2} \int_0^\infty \frac{1 - e^{-u^2 t_D}}{u^3 \left[J_1^2(u) + Y_1^2(u)\right]}\,du



.. code-block:: csharp

   // Step 1: Define the integrand f(u, tD) using SepalSolver's BesselJ(1, u) and
   //         BesselY(1, u) functions, safeguarding u near 0 with a small lower cutoff
   //         such as uMin = 1e-6.

   // Step 2: Numerically integrate over u in [1e-6, 50] for dimensionless times
   //         tD in { 0.1, 1.0, 5.0, 10.0, 50.0, 100.0 }.

   // Step 3: Print a table of (tD, W_eD) values and plot W_eD vs. tD on a log-log
   //         scale using PlotLib.


Exercise 10: Transient Cooling of a Cylindrical Nuclear Fuel Rod
----------------------------------------------------------------

A long cylindrical fuel rod of radius :math:`R = 0.015\text{ m}` and thermal
diffusivity :math:`\alpha = 1.2 \times 10^{-5}\text{ m}^2/\text{s}`, initially
at uniform temperature :math:`T_i = 600^\circ\text{C}`, is suddenly quenched
in coolant at :math:`T_\infty = 100^\circ\text{C}` with Biot number
:math:`Bi = hR/k = 2.5`. The transient temperature distribution is given by:


.. math::

   \frac{T(r, t) - T_\infty}{T_i - T_\infty} = \sum_{n=1}^{\infty} \frac{2 Bi}{\left(\lambda_n^2 + Bi^2\right) J_0(\lambda_n)} J_0\left(\lambda_n \frac{r}{R}\right) e^{-\lambda_n^2 \alpha t / R^2}


where :math:`\lambda_n` satisfies :math:`\lambda_n J_1(\lambda_n) - Bi\, J_0(\lambda_n) = 0`.
Compute the first six eigenvalues :math:`\lambda_1, \dots, \lambda_6` and plot
the radial temperature profiles :math:`T(r, t)` at :math:`t = 1, 5, 15, 30\text{ s}`.

Exercise 11: Error Function Identities and Gaussian Tail Probabilities (Guided)
-------------------------------------------------------------------------------

Explore the error function :math:`\text{erf}(x)` and complementary error
function :math:`\text{erfc}(x) = 1 - \text{erf}(x)` for diffusion transport
and standard normal tail probabilities.


.. math::

   \Phi(z) = \frac{1}{2}\left[1 + \text{erf}\left(\frac{z}{\sqrt{2}}\right)\right]



.. code-block:: csharp

   // Step 1: Evaluate Erf(x) and Erfc(x) across x in { 0.0, 0.5, 1.0, 2.0, 5.0, 8.0 }.

   // Step 2: Demonstrate catastrophic cancellation when computing 1.0 - Erf(6.5)
   //         directly versus calling Erfc(6.5).

   // Step 3: Compute the standard normal probability P(|Z| <= k) = Erf(k / sqrt(2))
   //         for k = 1, 2, 3, 4, 5, 6 (the empirical 1-sigma through 6-sigma rules).


Exercise 12: 1D Semi-Infinite Heat Conduction with Surface Step Change
----------------------------------------------------------------------

A thick concrete wall initially at :math:`T_0 = 20^\circ\text{C}` has its
surface suddenly raised to :math:`T_s = 150^\circ\text{C}`. The temperature
profile at depth :math:`x` and time :math:`t` follows
:math:`T(x, t) = T_s + (T_0 - T_s)\,\text{erf}\left(\frac{x}{2\sqrt{\alpha t}}\right)`
with :math:`\alpha = 7.5 \times 10^{-7}\text{ m}^2/\text{s}`. Find the depth
at which the temperature reaches :math:`60^\circ\text{C}` after :math:`t = 4\text{ hours}`
using ``Fzero`` and plot :math:`T(x, t)` for :math:`t = 1, 4, 12, 24\text{ hours}`.

Exercise 13: Gamma Function, Reflection Formula, and Overflow Avoidance (Guided)
--------------------------------------------------------------------------------

Use :math:`\Gamma(z)` and :math:`\ln\Gamma(z)` (``LnGamma``) to evaluate
factorials, verify Euler's reflection formula, and compute large combinatorial
coefficients without floating-point overflow.


.. math::

   \Gamma(z)\Gamma(1 - z) = \frac{\pi}{\sin(\pi z)}, \qquad \ln\binom{n}{k} = \ln\Gamma(n+1) - \ln\Gamma(k+1) - \ln\Gamma(n-k+1)



.. code-block:: csharp

   // Step 1: Verify Gamma(0.5) = sqrt(pi) and check Euler's reflection formula at
   //         z = 0.25 and z = 1.0 / 3.0.

   // Step 2: Attempt to compute Gamma(175) directly and observe double overflow (+Infinity).

   // Step 3: Use LnGamma to compute the exact value of log10(binomial(1000, 500))
   //         and binomial(500, 250) safely without overflow.


Exercise 14: Regularized Incomplete Gamma Functions and Chi-Square CDF
----------------------------------------------------------------------

The cumulative distribution function (CDF) of a chi-square random variable
with :math:`k` degrees of freedom is given by the lower regularized incomplete
gamma function :math:`P(k/2, x/2)`. Using SepalSolver's regularized incomplete
gamma functions :math:`P(a, x)` and :math:`Q(a, x)`, verify that
:math:`P(a, x) + Q(a, x) = 1` for :math:`a = 4.5, x = 6.2`, and compute the
p-value :math:`Q(k/2, \chi^2/2)` for a goodness-of-fit statistic
:math:`\chi^2 = 18.5` with :math:`k = 10` degrees of freedom.

Exercise 15: Bayesian Beta-Binomial Updating via Beta and LnGamma (Guided)
--------------------------------------------------------------------------

Model the posterior probability distribution of a manufacturing defect rate
:math:`p` given a prior :math:`\text{Beta}(\alpha_0, \beta_0)` and observed
data (:math:`k` defects in :math:`n` trials) using the Beta function
:math:`B(\alpha, \beta) = \frac{\Gamma(\alpha)\Gamma(\beta)}{\Gamma(\alpha + \beta)}`.


.. code-block:: csharp

   // Step 1: Set prior parameters alpha0 = 2.0, beta0 = 18.0 and observed trial
   //         outcomes k = 7 defects out of n = 50 inspected units.

   // Step 2: Compute posterior parameters alpha = alpha0 + k and beta = beta0 + (n - k).

   // Step 3: Evaluate the normalized posterior Beta PDF f(p) = p^(alpha-1)*(1-p)^(beta-1) / Beta(alpha, beta)
   //         across p in [0, 1] and verify numerically that its integral equals 1.0.

   // Step 4: Plot the prior and posterior Beta densities on the same figure.


Exercise 16: Generalized Hypergeometric Function Special Cases
--------------------------------------------------------------

The generalized hypergeometric function :math:`{}_pF_q(a_1,\dots,a_p;\, b_1,\dots,b_q;\, z)`
unifies many elementary and special functions. Verify numerically at
:math:`z = 0.35` that:
1. :math:`{}_0F_0(;; z) = e^z`
2. :math:`{}_1F_0(a;; z) = (1 - z)^{-a}` for :math:`a = 2.5`
3. :math:`{}_2F_1\left(\frac{1}{2}, \frac{1}{2}; \frac{3}{2}; z^2\right) = \frac{\arcsin(z)}{z}`
4. :math:`{}_1F_1(a; a; z) = e^z` for :math:`a = 3.2`

Exercise 17: Mittag-Leffler Function Reduction to Classical Functions (Guided)
------------------------------------------------------------------------------

The two-parameter Mittag-Leffler function :math:`E_{\alpha,\beta}(z)`
generalizes the exponential function to fractional-order calculus:


.. math::

   E_{\alpha,\beta}(z) = \sum_{k=0}^{\infty} \frac{z^k}{\Gamma(\alpha k + \beta)}



.. code-block:: csharp

   // Step 1: Evaluate SepalSolver's Mittag-Leffler function E_{1,1}(z) at z = -1.5
   //         and z = 2.0, verifying exact agreement with exp(z).

   // Step 2: Verify that E_{2,1}(-x^2) equals cos(x) and x * E_{2,2}(-x^2) equals
   //         sin(x) at x = 1.2.

   // Step 3: Check E_{0.5, 1}(-x) against exp(x^2) * Erfc(x) at x = 0.8.


Exercise 18: Fractional Relaxation Dynamics vs. Classical Exponential Decay
---------------------------------------------------------------------------

A viscoelastic polymer obeys the fractional Caputo relaxation equation
:math:`{}^C D_t^\alpha \sigma(t) = -\tau^{-\alpha}\sigma(t)` with initial
stress :math:`\sigma(0) = \sigma_0 = 10\text{ MPa}` and :math:`\tau = 1\text{ s}`,
whose exact analytical solution is :math:`\sigma(t) = \sigma_0 E_\alpha(-(t/\tau)^\alpha)`.
Plot :math:`\sigma(t)` over :math:`t \in [0, 10]\text{ s}` for
:math:`\alpha \in \{0.3, 0.5, 0.75, 1.0\}` and highlight the heavy-tailed
algebraic decay at late times compared to standard exponential decay.

Exercise 19: Computing the Complete Elliptic Integral via :math:`{}_2F_1` (Guided)
----------------------------------------------------------------------------------

The exact period :math:`T` of a simple pendulum released from a large initial
angle :math:`\theta_0` (beyond the small-angle approximation) depends on the
complete elliptic integral of the first kind :math:`K(k)`:


.. math::

   T = 4\sqrt{\frac{L}{g}} K\left(\sin\frac{\theta_0}{2}\right), \qquad K(k) = \frac{\pi}{2}\,{}_2F_1\left(\frac{1}{2}, \frac{1}{2}; 1; k^2\right)



.. code-block:: csharp

   // Step 1: Set pendulum length L = 1.0 m and g = 9.81 m/s^2, and compute the
   //         small-angle period T0 = 2 * pi * sqrt(L / g).

   // Step 2: Evaluate K(k) using SepalSolver's generalized hypergeometric function
   //         Hypergeom([0.5, 0.5], [1.0], k^2) for launch angles theta0 from 5 deg
   //         to 165 deg.

   // Step 3: Plot the normalized period ratio T(theta0) / T0 versus theta0 in degrees
   //         and report the percentage error of the small-angle formula at 90 degrees.


Exercise 20: Fractional Anomalous Diffusion Front Comparison
------------------------------------------------------------

In porous media with sub-diffusive trapping, concentration profiles depart
from classical Gaussian error-function behavior. Compare the classical
diffusion solution :math:`C_{\text{classic}}(x, t) = \text{erfc}\left(\frac{x}{2\sqrt{Dt}}\right)`
against a Mittag-Leffler time-fractional attenuation
:math:`C_{\text{frac}}(x, t) = E_\alpha\left(-\frac{x}{\sqrt{D t^\alpha}}\right)`
for :math:`\alpha = 0.65`, :math:`D = 1.0`, at :math:`t = 1.0` and :math:`t = 5.0`
over :math:`x \in [0, 6]`. Plot both families of profiles and discuss the
sharper cusp near :math:`x = 0` and heavier tail at large :math:`x`.


Exercises: Special Functions
============================

These exercises test your mastery of orthogonal polynomials (Legendre,
Chebyshev, Laguerre, Hermite), Bessel functions and their engineering
applications, error and Gamma-family functions, generalized hypergeometric
functions, and Mittag-Leffler functions covered in Chapter 5.

Exercise 1: Legendre Polynomial Orthogonality and Normalization (Guided)
------------------------------------------------------------------------

Legendre polynomials :math:`P_n(x)` are orthogonal on :math:`[-1, 1]` with
unit weight :math:`w(x) = 1`:


.. math::

   \int_{-1}^{1} P_m(x) P_n(x)\,dx = \frac{2}{2n + 1} \delta_{mn}



.. code-block:: csharp

   // Step 1: Build a fine quadrature or Simpson grid 'x' on [-1, 1] with 2001 points.

   // Step 2: Evaluate Legendre polynomials P_3(x) and P_4(x) using SepalSolver's
   //         Legendre function.

   // Step 3: Numerically integrate P_3(x) * P_4(x) over [-1, 1] and confirm that
   //         the inner product is below 1e-13.

   // Step 4: Numerically integrate P_4(x)^2 over [-1, 1] and verify agreement with
   //         the exact analytical norm 2.0 / 9.0.


Exercise 2: Bonnet's Three-Term Recurrence for Legendre Polynomials
-------------------------------------------------------------------

Verify Bonnet's recurrence relation :math:`(n + 1)P_{n+1}(x) = (2n + 1)x P_n(x) - n P_{n-1}(x)`
for :math:`n = 1, \dots, 6` at :math:`x = 0.65` by comparing recursive values
against SepalSolver's built-in Legendre evaluator, and plot :math:`P_0(x)`
through :math:`P_5(x)` on :math:`[-1, 1]`.

Exercise 3: Chebyshev Minimax Equioscillation Property (Guided)
---------------------------------------------------------------

Chebyshev polynomials of the first kind :math:`T_n(x) = \cos(n \arccos x)`
minimize the maximum norm on :math:`[-1, 1]` among all monic polynomials of
degree :math:`n` when scaled by :math:`2^{1-n}`.


.. code-block:: csharp

   // Step 1: Create a 500-point grid 'x' on [-1, 1] and evaluate T_5(x) using
   //         SepalSolver's Chebyshev function.

   // Step 2: Construct the monic Chebyshev polynomial M_5(x) = T_5(x) / 16.0
   //         and compare its max norm on [-1, 1] against x^5.

   // Step 3: Plot T_1(x), T_2(x), T_3(x), and T_4(x) on [-1, 1] and verify that
   //         all extrema attain +/- 1.


Exercise 4: Chebyshev Orthogonality with Singular Weight
--------------------------------------------------------

Verify the weighted orthogonality of Chebyshev polynomials of the first kind:


.. math::

   \int_{-1}^{1} \frac{T_m(x) T_n(x)}{\sqrt{1 - x^2}}\,dx = \begin{cases}
   0, & m \ne n \\
   \pi / 2, & m = n > 0
   \end{cases}


Use the trigonometric substitution :math:`x = \cos\theta` to avoid endpoint
singularities at :math:`x = \pm 1`, and verify both :math:`(m, n) = (2, 5)`
and :math:`(m, n) = (4, 4)`.

Exercise 5: Laguerre and Hermite Polynomials in Physics (Guided)
----------------------------------------------------------------

Laguerre polynomials :math:`L_n(x)` govern radial wavefunctions of the
hydrogen atom, while physicists' Hermite polynomials :math:`H_n(x)` define
quantum harmonic oscillator eigenstates.


.. code-block:: csharp

   // Step 1: Evaluate Laguerre polynomials L_0(x) through L_4(x) on x in [0, 8]
   //         and verify their weighted orthogonality with weight exp(-x) on [0, 40].

   // Step 2: Evaluate Hermite polynomials H_0(x) through H_4(x) on x in [-3, 3]
   //         and verify that H_n(-x) = (-1)^n H_n(x) (parity symmetry).

   // Step 3: Plot the first four harmonic oscillator eigenfunctions
   //         psi_n(x) = exp(-x^2 / 2) * H_n(x) / sqrt(2^n * n! * sqrt(pi)).


Exercise 6: Bessel's Differential Equation Residual Check
---------------------------------------------------------

Verify numerically that the Bessel functions of the first and second kind,
:math:`J_\nu(x)` and :math:`Y_\nu(x)`, satisfy Bessel's differential equation
for order :math:`\nu = 2` at :math:`x = 3.5`:


.. math::

   x^2 y'' + x y' + (x^2 - \nu^2) y = 0


Approximate :math:`y'` and :math:`y''` using fourth-order central finite
differences with step :math:`h = 10^{-4}` and confirm that the residual is
below :math:`10^{-10}`.

Exercise 7: Zeros of Bessel Functions and Drumhead Vibration Modes (Guided)
---------------------------------------------------------------------------

The axisymmetric vibration frequencies of a circular membrane of radius :math:`R`
are proportional to the positive zeros :math:`\alpha_{0,k}` of :math:`J_0(x)`.


.. code-block:: csharp

   // Step 1: Evaluate J_0(x) on [0, 15] with 1000 points and plot the curve to
   //         locate the first four sign changes visually.

   // Step 2: Use SepalSolver's scalar root finder (Fzero) bracketed around each
   //         sign change to compute the first four zeros alpha_{0,1} ... alpha_{0,4}
   //         to 1e-12 accuracy.

   // Step 3: Compute the frequency ratios alpha_{0,k} / alpha_{0,1} and compare
   //         them against integer harmonics (1, 2, 3, 4).


Exercise 8: Modified Bessel Functions and Cylindrical Fin Heat Transfer
-----------------------------------------------------------------------

The temperature excess profile along an infinitely long cylindrical pin fin
involves modified Bessel functions :math:`I_0(x)` and :math:`K_0(x)`. Plot
:math:`I_0(x)`, :math:`I_1(x)`, :math:`K_0(x)`, and :math:`K_1(x)` over
:math:`x \in [0.2, 4.0]`, verify the Wronskian identity
:math:`I_\nu(x) K_{\nu+1}(x) + I_{\nu+1}(x) K_\nu(x) = \frac{1}{x}` for
:math:`\nu = 0`, and check exponential growth versus decay at large :math:`x`.

Exercise 9: Reservoir Water Influx Estimation via Bessel Functions (Guided)
---------------------------------------------------------------------------

In radial unsteady-state reservoir engineering (van Everdingen-Hurst model),
cumulative dimensionless water influx :math:`W_{eD}(t_D)` into an oil reservoir
from a surrounding infinite aquifer is computed via Laplace-domain or
Bessel-series solutions involving :math:`J_0, J_1, Y_0, Y_1`.


.. math::

   W_{eD}(t_D) = \frac{4}{\pi^2} \int_0^\infty \frac{1 - e^{-u^2 t_D}}{u^3 \left[J_1^2(u) + Y_1^2(u)\right]}\,du



.. code-block:: csharp

   // Step 1: Define the integrand f(u, tD) using SepalSolver's BesselJ(1, u) and
   //         BesselY(1, u) functions, safeguarding u near 0 with a small lower cutoff
   //         such as uMin = 1e-6.

   // Step 2: Numerically integrate over u in [1e-6, 50] for dimensionless times
   //         tD in { 0.1, 1.0, 5.0, 10.0, 50.0, 100.0 }.

   // Step 3: Print a table of (tD, W_eD) values and plot W_eD vs. tD on a log-log
   //         scale using PlotLib.


Exercise 10: Transient Cooling of a Cylindrical Nuclear Fuel Rod
----------------------------------------------------------------

A long cylindrical fuel rod of radius :math:`R = 0.015\text{ m}` and thermal
diffusivity :math:`\alpha = 1.2 \times 10^{-5}\text{ m}^2/\text{s}`, initially
at uniform temperature :math:`T_i = 600^\circ\text{C}`, is suddenly quenched
in coolant at :math:`T_\infty = 100^\circ\text{C}` with Biot number
:math:`Bi = hR/k = 2.5`. The transient temperature distribution is given by:


.. math::

   \frac{T(r, t) - T_\infty}{T_i - T_\infty} = \sum_{n=1}^{\infty} \frac{2 Bi}{\left(\lambda_n^2 + Bi^2\right) J_0(\lambda_n)} J_0\left(\lambda_n \frac{r}{R}\right) e^{-\lambda_n^2 \alpha t / R^2}


where :math:`\lambda_n` satisfies :math:`\lambda_n J_1(\lambda_n) - Bi\, J_0(\lambda_n) = 0`.
Compute the first six eigenvalues :math:`\lambda_1, \dots, \lambda_6` and plot
the radial temperature profiles :math:`T(r, t)` at :math:`t = 1, 5, 15, 30\text{ s}`.

Exercise 11: Error Function Identities and Gaussian Tail Probabilities (Guided)
-------------------------------------------------------------------------------

Explore the error function :math:`\text{erf}(x)` and complementary error
function :math:`\text{erfc}(x) = 1 - \text{erf}(x)` for diffusion transport
and standard normal tail probabilities.


.. math::

   \Phi(z) = \frac{1}{2}\left[1 + \text{erf}\left(\frac{z}{\sqrt{2}}\right)\right]



.. code-block:: csharp

   // Step 1: Evaluate Erf(x) and Erfc(x) across x in { 0.0, 0.5, 1.0, 2.0, 5.0, 8.0 }.

   // Step 2: Demonstrate catastrophic cancellation when computing 1.0 - Erf(6.5)
   //         directly versus calling Erfc(6.5).

   // Step 3: Compute the standard normal probability P(|Z| <= k) = Erf(k / sqrt(2))
   //         for k = 1, 2, 3, 4, 5, 6 (the empirical 1-sigma through 6-sigma rules).


Exercise 12: 1D Semi-Infinite Heat Conduction with Surface Step Change
----------------------------------------------------------------------

A thick concrete wall initially at :math:`T_0 = 20^\circ\text{C}` has its
surface suddenly raised to :math:`T_s = 150^\circ\text{C}`. The temperature
profile at depth :math:`x` and time :math:`t` follows
:math:`T(x, t) = T_s + (T_0 - T_s)\,\text{erf}\left(\frac{x}{2\sqrt{\alpha t}}\right)`
with :math:`\alpha = 7.5 \times 10^{-7}\text{ m}^2/\text{s}`. Find the depth
at which the temperature reaches :math:`60^\circ\text{C}` after :math:`t = 4\text{ hours}`
using ``Fzero`` and plot :math:`T(x, t)` for :math:`t = 1, 4, 12, 24\text{ hours}`.

Exercise 13: Gamma Function, Reflection Formula, and Overflow Avoidance (Guided)
--------------------------------------------------------------------------------

Use :math:`\Gamma(z)` and :math:`\ln\Gamma(z)` (``LnGamma``) to evaluate
factorials, verify Euler's reflection formula, and compute large combinatorial
coefficients without floating-point overflow.


.. math::

   \Gamma(z)\Gamma(1 - z) = \frac{\pi}{\sin(\pi z)}, \qquad \ln\binom{n}{k} = \ln\Gamma(n+1) - \ln\Gamma(k+1) - \ln\Gamma(n-k+1)



.. code-block:: csharp

   // Step 1: Verify Gamma(0.5) = sqrt(pi) and check Euler's reflection formula at
   //         z = 0.25 and z = 1.0 / 3.0.

   // Step 2: Attempt to compute Gamma(175) directly and observe double overflow (+Infinity).

   // Step 3: Use LnGamma to compute the exact value of log10(binomial(1000, 500))
   //         and binomial(500, 250) safely without overflow.


Exercise 14: Regularized Incomplete Gamma Functions and Chi-Square CDF
----------------------------------------------------------------------

The cumulative distribution function (CDF) of a chi-square random variable
with :math:`k` degrees of freedom is given by the lower regularized incomplete
gamma function :math:`P(k/2, x/2)`. Using SepalSolver's regularized incomplete
gamma functions :math:`P(a, x)` and :math:`Q(a, x)`, verify that
:math:`P(a, x) + Q(a, x) = 1` for :math:`a = 4.5, x = 6.2`, and compute the
p-value :math:`Q(k/2, \chi^2/2)` for a goodness-of-fit statistic
:math:`\chi^2 = 18.5` with :math:`k = 10` degrees of freedom.

Exercise 15: Bayesian Beta-Binomial Updating via Beta and LnGamma (Guided)
--------------------------------------------------------------------------

Model the posterior probability distribution of a manufacturing defect rate
:math:`p` given a prior :math:`\text{Beta}(\alpha_0, \beta_0)` and observed
data (:math:`k` defects in :math:`n` trials) using the Beta function
:math:`B(\alpha, \beta) = \frac{\Gamma(\alpha)\Gamma(\beta)}{\Gamma(\alpha + \beta)}`.


.. code-block:: csharp

   // Step 1: Set prior parameters alpha0 = 2.0, beta0 = 18.0 and observed trial
   //         outcomes k = 7 defects out of n = 50 inspected units.

   // Step 2: Compute posterior parameters alpha = alpha0 + k and beta = beta0 + (n - k).

   // Step 3: Evaluate the normalized posterior Beta PDF f(p) = p^(alpha-1)*(1-p)^(beta-1) / Beta(alpha, beta)
   //         across p in [0, 1] and verify numerically that its integral equals 1.0.

   // Step 4: Plot the prior and posterior Beta densities on the same figure.


Exercise 16: Generalized Hypergeometric Function Special Cases
--------------------------------------------------------------

The generalized hypergeometric function :math:`{}_pF_q(a_1,\dots,a_p;\, b_1,\dots,b_q;\, z)`
unifies many elementary and special functions. Verify numerically at
:math:`z = 0.35` that:
1. :math:`{}_0F_0(;; z) = e^z`
2. :math:`{}_1F_0(a;; z) = (1 - z)^{-a}` for :math:`a = 2.5`
3. :math:`{}_2F_1\left(\frac{1}{2}, \frac{1}{2}; \frac{3}{2}; z^2\right) = \frac{\arcsin(z)}{z}`
4. :math:`{}_1F_1(a; a; z) = e^z` for :math:`a = 3.2`

Exercise 17: Mittag-Leffler Function Reduction to Classical Functions (Guided)
------------------------------------------------------------------------------

The two-parameter Mittag-Leffler function :math:`E_{\alpha,\beta}(z)`
generalizes the exponential function to fractional-order calculus:


.. math::

   E_{\alpha,\beta}(z) = \sum_{k=0}^{\infty} \frac{z^k}{\Gamma(\alpha k + \beta)}



.. code-block:: csharp

   // Step 1: Evaluate SepalSolver's Mittag-Leffler function E_{1,1}(z) at z = -1.5
   //         and z = 2.0, verifying exact agreement with exp(z).

   // Step 2: Verify that E_{2,1}(-x^2) equals cos(x) and x * E_{2,2}(-x^2) equals
   //         sin(x) at x = 1.2.

   // Step 3: Check E_{0.5, 1}(-x) against exp(x^2) * Erfc(x) at x = 0.8.


Exercise 18: Fractional Relaxation Dynamics vs. Classical Exponential Decay
---------------------------------------------------------------------------

A viscoelastic polymer obeys the fractional Caputo relaxation equation
:math:`{}^C D_t^\alpha \sigma(t) = -\tau^{-\alpha}\sigma(t)` with initial
stress :math:`\sigma(0) = \sigma_0 = 10\text{ MPa}` and :math:`\tau = 1\text{ s}`,
whose exact analytical solution is :math:`\sigma(t) = \sigma_0 E_\alpha(-(t/\tau)^\alpha)`.
Plot :math:`\sigma(t)` over :math:`t \in [0, 10]\text{ s}` for
:math:`\alpha \in \{0.3, 0.5, 0.75, 1.0\}` and highlight the heavy-tailed
algebraic decay at late times compared to standard exponential decay.

Exercise 19: Computing the Complete Elliptic Integral via :math:`{}_2F_1` (Guided)
----------------------------------------------------------------------------------

The exact period :math:`T` of a simple pendulum released from a large initial
angle :math:`\theta_0` (beyond the small-angle approximation) depends on the
complete elliptic integral of the first kind :math:`K(k)`:


.. math::

   T = 4\sqrt{\frac{L}{g}} K\left(\sin\frac{\theta_0}{2}\right), \qquad K(k) = \frac{\pi}{2}\,{}_2F_1\left(\frac{1}{2}, \frac{1}{2}; 1; k^2\right)



.. code-block:: csharp

   // Step 1: Set pendulum length L = 1.0 m and g = 9.81 m/s^2, and compute the
   //         small-angle period T0 = 2 * pi * sqrt(L / g).

   // Step 2: Evaluate K(k) using SepalSolver's generalized hypergeometric function
   //         Hypergeom([0.5, 0.5], [1.0], k^2) for launch angles theta0 from 5 deg
   //         to 165 deg.

   // Step 3: Plot the normalized period ratio T(theta0) / T0 versus theta0 in degrees
   //         and report the percentage error of the small-angle formula at 90 degrees.


Exercise 20: Fractional Anomalous Diffusion Front Comparison
------------------------------------------------------------

In porous media with sub-diffusive trapping, concentration profiles depart
from classical Gaussian error-function behavior. Compare the classical
diffusion solution :math:`C_{\text{classic}}(x, t) = \text{erfc}\left(\frac{x}{2\sqrt{Dt}}\right)`
against a Mittag-Leffler time-fractional attenuation
:math:`C_{\text{frac}}(x, t) = E_\alpha\left(-\frac{x}{\sqrt{D t^\alpha}}\right)`
for :math:`\alpha = 0.65`, :math:`D = 1.0`, at :math:`t = 1.0` and :math:`t = 5.0`
over :math:`x \in [0, 6]`. Plot both families of profiles and discuss the
sharper cusp near :math:`x = 0` and heavier tail at large :math:`x`.


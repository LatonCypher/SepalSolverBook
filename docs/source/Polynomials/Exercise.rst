Exercise
========


Exercises: Polynomials
======================

These exercises test your mastery of SepalSolver's polynomial representation,
Horner evaluation, univariate and multivariate polynomial fitting, polynomial
calculus, polynomial arithmetic, and root finding covered in Chapter 3.

Exercise 1: Descending-Order Convention and Polyval (Guided)
------------------------------------------------------------

SepalSolver stores polynomial coefficients in descending powers of :math:`x`,
from :math:`a_n x^n` down to the constant term :math:`a_0`. Evaluate the
fourth-degree polynomial below at a scalar point and across a vector of
query points.


.. math::

   P(x) = 3x^4 - 5x^3 + 0x^2 + 7x - 11



.. code-block:: csharp

   // Step 1: Define the coefficient array 'p' in descending order of powers,
   //         making sure to include the explicit 0.0 coefficient for x^2.

   // Step 2: Evaluate P(2.5) using SepalSolver's polynomial evaluation method
   //         and verify the result by hand (3*(39.0625) - 5*(15.625) + 17.5 - 11).

   // Step 3: Create a vector 'xGrid' of 100 points on [-2, 3], evaluate P(xGrid),
   //         and plot the resulting curve using PlotLib.


Exercise 2: Manual Horner's Scheme vs. Built-In Evaluation
----------------------------------------------------------

Implement Horner's nested evaluation loop for a descending coefficient array
:math:`[a_n, a_{n-1}, \dots, a_0]`:


.. math::

   P(x) = (\dots((a_n x + a_{n-1})x + a_{n-2})x + \dots + a_1)x + a_0


Evaluate :math:`P(x) = 2x^6 - 4x^5 + 3x^4 - x^3 + 8x^2 - 6x + 5` at
:math:`x = -1.35` using both your manual loop and SepalSolver's built-in
evaluator, and verify that their absolute difference is less than :math:`10^{-14}`.

Exercise 3: Leading Zeros and Degree Normalization
--------------------------------------------------

Construct a coefficient vector ``p = { 0.0, 0.0, 4.0, -2.0, 1.0 }`` representing
:math:`4x^2 - 2x + 1` padded with leading zeros. Test how SepalSolver's
evaluation, differentiation, and root-finding routines handle leading zero
coefficients, and write a short helper routine to strip leading zeros cleanly.

Exercise 4: Univariate Polynomial Fitting with Polyfit (Guided)
---------------------------------------------------------------

Fit a cubic polynomial to noisy sensor measurements of a nonlinear calibration
curve using SepalSolver's least-squares ``Polyfit`` routine.


.. math::

   y(x) = 0.5x^3 - 2.0x^2 + 1.5x + 4.0 + \varepsilon



.. code-block:: csharp

   // Step 1: Generate 25 equally spaced x-values on [-2, 4] and compute y using
   //         the exact cubic formula plus small deterministic or seeded noise.

   // Step 2: Call Polyfit(x, y, 3) to recover the descending coefficient vector.

   // Step 3: Print the fitted coefficients alongside the true coefficients
   //         [0.5, -2.0, 1.5, 4.0].

   // Step 4: Evaluate the fitted polynomial on a fine 200-point grid and plot
   //         both the noisy scatter data and the smooth fitted curve.


Exercise 5: Overfitting and Vandermonde Ill-Conditioning
--------------------------------------------------------

Sample 12 data points from :math:`f(x) = \cos(2x)` on :math:`[0, \pi]`. Fit
polynomials of degree :math:`d = 2, 4, 8, 11` using ``Polyfit``. Compute the
root-mean-square error (RMSE) on the training nodes versus 100 independent test
nodes, and observe how high-degree polynomial fits oscillate wildly between
sample points.

Exercise 6: Multivariate Polynomial Fitting (Guided)
----------------------------------------------------

Model a two-variable response surface :math:`z(x, y)` from scattered experimental
data using SepalSolver's multivariate polynomial fitting capability.


.. math::

   z(x, y) = 2.0 + 1.5x - 0.8y + 0.4x^2 - 1.2xy + 0.9y^2



.. code-block:: csharp

   // Step 1: Create a grid or scattered set of 36 (x, y) coordinate pairs over
   //         [-2, 2] x [-2, 2] and evaluate the exact quadratic surface z(x, y).

   // Step 2: Fit a 2D polynomial of total degree 2 to the (x, y, z) dataset using
   //         SepalSolver's multivariate polynomial fitter.

   // Step 3: Evaluate the fitted surface at test point (x = 1.25, y = -0.75) and
   //         verify that the prediction error is below 1e-12.


Exercise 7: Polynomial Differentiation (Polyder) and Critical Points
--------------------------------------------------------------------

Given :math:`P(x) = x^4 - 6x^3 + 5x^2 + 12x - 4`, compute its first derivative
:math:`P'(x)` and second derivative :math:`P''(x)` using SepalSolver's
polynomial differentiation routine. Find the roots of :math:`P'(x) = 0` and
use the sign of :math:`P''(x)` at each stationary point to classify local
minima and maxima.

Exercise 8: Definite Integration via Polyint (Guided)
-----------------------------------------------------

Compute the exact definite integral of a polynomial analytically using
SepalSolver's polynomial integration routine and verify the Fundamental
Theorem of Calculus.


.. math::

   I = \int_{-1}^{3} \left(5x^4 - 3x^2 + 6x - 2\right) dx



.. code-block:: csharp

   // Step 1: Define the descending coefficient array p = { 5, 0, -3, 6, -2 }.

   // Step 2: Call SepalSolver's polynomial integration function with integration
   //         constant C = 0 to obtain the antiderivative polynomial P_int.

   // Step 3: Evaluate P_int at the upper limit (3.0) and lower limit (-1.0) using
   //         Polyval and subtract P_int(3.0) - P_int(-1.0).

   // Step 4: Verify that your result equals the exact analytical value 232.0.


Exercise 9: Differentiating After Integrating (Round-Trip Identity)
-------------------------------------------------------------------

Generate a random degree-7 polynomial :math:`P(x)`. Integrate it with an
arbitrary constant :math:`C = 42.0`, then differentiate the resulting
antiderivative. Verify that the recovered coefficients match :math:`P(x)`
to machine precision (:math:`< 10^{-14}`), demonstrating why the constant
of integration vanishes under differentiation.

Exercise 10: Polynomial Addition and Subtraction Array Alignment (Guided)
-------------------------------------------------------------------------

Add and subtract two polynomials of unequal degrees, verifying how descending
coefficient arrays must be right-aligned (padded with leading zeros) before
element-wise combination.


.. math::

   A(x) = 4x^5 - 2x^3 + x - 8, \qquad B(x) = 7x^2 - 5x + 3



.. code-block:: csharp

   // Step 1: Define descending coefficient arrays for A(x) (length 6) and B(x) (length 3).

   // Step 2: Compute S(x) = A(x) + B(x) and D(x) = A(x) - B(x) using SepalSolver's
   //         PolyAdd and PolySub routines.

   // Step 3: Verify that evaluating S(2.0) equals Polyval(A, 2.0) + Polyval(B, 2.0),
   //         and check the array length of both outputs.


Exercise 11: Polynomial Multiplication as Discrete Convolution (Conv)
---------------------------------------------------------------------

Multiply :math:`P_1(x) = 2x^3 - 3x + 4` and :math:`P_2(x) = x^2 + 5x - 2`
using SepalSolver's polynomial multiplication (``Conv``). Confirm that the
resulting coefficient array has length :math:`\deg(P_1) + \deg(P_2) + 1 = 6`
and verify the identity :math:`P_1(x)P_2(x)` at five distinct test points.

Exercise 12: Polynomial Long Division and Remainder Theorem (Guided)
--------------------------------------------------------------------

Perform polynomial division :math:`N(x) = Q(x)D(x) + R(x)` using ``Deconv``
and verify the Polynomial Remainder Theorem (:math:`R(c) = N(c)` when dividing
by a linear factor :math:`x - c`).


.. math::

   N(x) = 3x^4 - 4x^3 + 2x^2 - 7x + 9, \qquad D(x) = x - 2



.. code-block:: csharp

   // Step 1: Define numerator coefficients N = { 3, -4, 2, -7, 9 } and linear
   //         divisor D = { 1, -2 }.

   // Step 2: Call Deconv(N, D) to obtain the quotient Q and remainder R.

   // Step 3: Reconstruct N_rec = PolyAdd(Conv(Q, D), R) and verify that N_rec
   //         matches N identically.

   // Step 4: Compare the scalar remainder R[0] against Polyval(N, 2.0) to confirm
   //         the Polynomial Remainder Theorem.


Exercise 13: Expanding Factored Polynomials via Repeated Convolution
--------------------------------------------------------------------

Given a list of five real roots :math:`r = \{-3, -1, 0, 2, 4\}`, construct
the monic polynomial :math:`P(x) = \prod_{k=1}^{5}(x - r_k)` iteratively
using ``Conv``. Print the expanded coefficients, evaluate :math:`P(r_k)` at
every root to confirm exact zeros, and compute :math:`P'(2)` to verify that
all roots are simple.

Exercise 14: Companion Matrix Eigenvalues and Roots (Guided)
------------------------------------------------------------

Compute all real and complex roots of a polynomial using SepalSolver's
root-finding routine and verify that the roots match the eigenvalues of the
polynomial's companion matrix.


.. math::

   P(x) = x^4 - 2x^3 + 3x^2 - 2x + 2



.. code-block:: csharp

   // Step 1: Define descending coefficients p = { 1, -2, 3, -2, 2 }.

   // Step 2: Call SepalSolver's polynomial root finder to extract all four complex roots.

   // Step 3: Verify that the complex roots occur in conjugate pairs (a + bi, a - bi).

   // Step 4: Substitute each complex root back into P(z) and verify that |P(z)| < 1e-13.


Exercise 15: Multiplicity and Ill-Conditioning of Repeated Roots
----------------------------------------------------------------

Expand :math:`P(x) = (x - 1)^6` using ``Conv``, then pass the expanded
coefficients into SepalSolver's root finder. Observe how small floating-point
perturbations split a root of multiplicity 6 into a small circle of complex
roots of radius :math:`\mathcal{O}(\epsilon_{\text{mach}}^{1/6}) \approx 10^{-2.5}`
around :math:`z = 1`.

Exercise 16: Wilkinson's Polynomial Perturbation Sensitivity (Guided)
---------------------------------------------------------------------

Explore numerical ill-conditioning in polynomial root finding by constructing
a degree-12 Wilkinson polynomial and perturbing a single coefficient.


.. math::

   W_{12}(x) = \prod_{k=1}^{12} (x - k)



.. code-block:: csharp

   // Step 1: Construct the exact descending coefficients of W_12(x) by multiplying
   //         linear factors (x - 1), (x - 2), ..., (x - 12) via Conv.

   // Step 2: Compute the roots of the unperturbed polynomial and record their maximum
   //         deviation from the integers 1, 2, ..., 12.

   // Step 3: Perturb the coefficient of x^11 (index 1) by adding 1e-7, recompute
   //         the roots, and print which roots become complex conjugate pairs.


Exercise 17: Cubic Equation of State (van der Waals) Molar Volume
-----------------------------------------------------------------

The van der Waals equation of state for a real gas at pressure :math:`P` and
temperature :math:`T` can be written in polynomial form in terms of molar
volume :math:`V`:


.. math::

   P V^3 - (P b + R T) V^2 + a V - a b = 0


For carbon dioxide (:math:`a = 3.592\text{ L}^2\cdot\text{atm/mol}^2`,
:math:`b = 0.04267\text{ L/mol}`, :math:`R = 0.08206\text{ L}\cdot\text{atm/(mol}\cdot\text{K)}`)
at :math:`T = 300\text{ K}` and :math:`P = 50\text{ atm}`, assemble the cubic
polynomial, compute its roots, and identify the physically valid liquid and
vapor molar volumes.

Exercise 18: Beam Deflection Profile via Polynomial Integration
---------------------------------------------------------------

A simply supported beam of length :math:`L = 4\text{ m}` carries a linearly
varying distributed load :math:`w(x) = w_0 \frac{x}{L}` with :math:`w_0 = 6000\text{ N/m}`
and flexural rigidity :math:`EI = 2.5 \times 10^6\text{ N}\cdot\text{m}^2`.
Using ``Polyint`` repeatedly from the load relation :math:`EI y^{(4)}(x) = -w(x)`
and enforcing boundary conditions :math:`y(0) = y(L) = 0` and
:math:`y''(0) = y''(L) = 0`, construct the exact degree-5 deflection polynomial
:math:`y(x)` and find the location and magnitude of maximum deflection via ``Polyder``
and root finding.

Exercise 19: Discrete Orthogonal Projection vs. Monomial Polyfit (Guided)
-------------------------------------------------------------------------

Compare monomial polynomial fitting against shifted coordinates
:math:`\hat{x} = \frac{x - \mu}{\sigma}` when fitting a degree-6 polynomial
to data sampled on a narrow interval far from the origin, :math:`x \in [1000, 1002]`.


.. code-block:: csharp

   // Step 1: Generate 30 points x on [1000.0, 1002.0] and evaluate a smooth target
   //         function y = sin(3.0 * (x - 1000.0)).

   // Step 2: Fit a degree-6 polynomial directly on raw x using Polyfit and measure
   //         the maximum residual error across the interval.

   // Step 3: Normalize x_hat = (x - mean(x)) / std(x), fit a degree-6 polynomial
   //         on x_hat, and compare the residual error against the uncentered fit.


Exercise 20: Rational Function Partial Fraction & Pole Analysis
---------------------------------------------------------------

Consider a control system transfer function given as a ratio of two polynomials:


.. math::

   H(s) = \frac{N(s)}{D(s)} = \frac{s^3 + 4s^2 + 5s + 2}{s^4 + 7s^3 + 17s^2 + 17s + 6}


Using SepalSolver's polynomial root finder and ``Deconv``, find all system zeros
(roots of :math:`N(s)`) and poles (roots of :math:`D(s)`), verify whether any
pole-zero cancellation occurs, and confirm system stability by checking that
every pole lies strictly in the open left-half complex plane (:math:`\text{Re}(s) < 0`).

Exercise 21: Fitting a Full Quadratic Surface (Guided)
------------------------------------------------------

To fit a full quadratic surface :math:`z = a + bx + cy + dxy + ex^2 + fy^2`
to scattered 2D data, your design matrix :math:`A` requires six basis columns:
:math:`[1,\; x,\; y,\; xy,\; x^2,\; y^2]`. Complete the feature vectors,
assemble :math:`A`, and solve for the six coefficients using least squares.


.. code-block:: csharp

   // Data points
   ColVec x = [0, 1, 2, 0, 1, 2], y = [0, 0, 0, 1, 1, 1], z = [1.1, 2.0, 3.9, 2.2, 3.1, 5.1];

   // Step 1: Compute the cross term (xy) and quadratic terms (x^2, y^2) element-wise using .Times(...)

   // Step 2: Assemble the 6-column design matrix A = Hcat(...) with columns [1, x, y, xy, x^2, y^2]

   // Step 3: Solve the linear least-squares system A * c = z for the coefficient vector c = [a, b, c, d, e, f]
   //         and print the fitted surface parameters.



Exercises: Polynomials
======================

These exercises test your mastery of SepalSolver's polynomial representation,
Horner evaluation, univariate and multivariate polynomial fitting, polynomial
calculus, polynomial arithmetic, and root finding covered in Chapter 3.

Exercise 1: Descending-Order Convention and Polyval (Guided)
------------------------------------------------------------

SepalSolver stores polynomial coefficients in descending powers of :math:`x`,
from :math:`a_n x^n` down to the constant term :math:`a_0`. Evaluate the
fourth-degree polynomial below at a scalar point and across a vector of
query points.


.. math::

   P(x) = 3x^4 - 5x^3 + 0x^2 + 7x - 11



.. code-block:: csharp

   // Step 1: Define the coefficient array 'p' in descending order of powers,
   //         making sure to include the explicit 0.0 coefficient for x^2.

   // Step 2: Evaluate P(2.5) using SepalSolver's polynomial evaluation method
   //         and verify the result by hand (3*(39.0625) - 5*(15.625) + 17.5 - 11).

   // Step 3: Create a vector 'xGrid' of 100 points on [-2, 3], evaluate P(xGrid),
   //         and plot the resulting curve using PlotLib.


Exercise 2: Manual Horner's Scheme vs. Built-In Evaluation
----------------------------------------------------------

Implement Horner's nested evaluation loop for a descending coefficient array
:math:`[a_n, a_{n-1}, \dots, a_0]`:


.. math::

   P(x) = (\dots((a_n x + a_{n-1})x + a_{n-2})x + \dots + a_1)x + a_0


Evaluate :math:`P(x) = 2x^6 - 4x^5 + 3x^4 - x^3 + 8x^2 - 6x + 5` at
:math:`x = -1.35` using both your manual loop and SepalSolver's built-in
evaluator, and verify that their absolute difference is less than :math:`10^{-14}`.

Exercise 3: Leading Zeros and Degree Normalization
--------------------------------------------------

Construct a coefficient vector ``p = { 0.0, 0.0, 4.0, -2.0, 1.0 }`` representing
:math:`4x^2 - 2x + 1` padded with leading zeros. Test how SepalSolver's
evaluation, differentiation, and root-finding routines handle leading zero
coefficients, and write a short helper routine to strip leading zeros cleanly.

Exercise 4: Univariate Polynomial Fitting with Polyfit (Guided)
---------------------------------------------------------------

Fit a cubic polynomial to noisy sensor measurements of a nonlinear calibration
curve using SepalSolver's least-squares ``Polyfit`` routine.


.. math::

   y(x) = 0.5x^3 - 2.0x^2 + 1.5x + 4.0 + \varepsilon



.. code-block:: csharp

   // Step 1: Generate 25 equally spaced x-values on [-2, 4] and compute y using
   //         the exact cubic formula plus small deterministic or seeded noise.

   // Step 2: Call Polyfit(x, y, 3) to recover the descending coefficient vector.

   // Step 3: Print the fitted coefficients alongside the true coefficients
   //         [0.5, -2.0, 1.5, 4.0].

   // Step 4: Evaluate the fitted polynomial on a fine 200-point grid and plot
   //         both the noisy scatter data and the smooth fitted curve.


Exercise 5: Overfitting and Vandermonde Ill-Conditioning
--------------------------------------------------------

Sample 12 data points from :math:`f(x) = \cos(2x)` on :math:`[0, \pi]`. Fit
polynomials of degree :math:`d = 2, 4, 8, 11` using ``Polyfit``. Compute the
root-mean-square error (RMSE) on the training nodes versus 100 independent test
nodes, and observe how high-degree polynomial fits oscillate wildly between
sample points.

Exercise 6: Multivariate Polynomial Fitting (Guided)
----------------------------------------------------

Model a two-variable response surface :math:`z(x, y)` from scattered experimental
data using SepalSolver's multivariate polynomial fitting capability.


.. math::

   z(x, y) = 2.0 + 1.5x - 0.8y + 0.4x^2 - 1.2xy + 0.9y^2



.. code-block:: csharp

   // Step 1: Create a grid or scattered set of 36 (x, y) coordinate pairs over
   //         [-2, 2] x [-2, 2] and evaluate the exact quadratic surface z(x, y).

   // Step 2: Fit a 2D polynomial of total degree 2 to the (x, y, z) dataset using
   //         SepalSolver's multivariate polynomial fitter.

   // Step 3: Evaluate the fitted surface at test point (x = 1.25, y = -0.75) and
   //         verify that the prediction error is below 1e-12.


Exercise 7: Polynomial Differentiation (Polyder) and Critical Points
--------------------------------------------------------------------

Given :math:`P(x) = x^4 - 6x^3 + 5x^2 + 12x - 4`, compute its first derivative
:math:`P'(x)` and second derivative :math:`P''(x)` using SepalSolver's
polynomial differentiation routine. Find the roots of :math:`P'(x) = 0` and
use the sign of :math:`P''(x)` at each stationary point to classify local
minima and maxima.

Exercise 8: Definite Integration via Polyint (Guided)
-----------------------------------------------------

Compute the exact definite integral of a polynomial analytically using
SepalSolver's polynomial integration routine and verify the Fundamental
Theorem of Calculus.


.. math::

   I = \int_{-1}^{3} \left(5x^4 - 3x^2 + 6x - 2\right) dx



.. code-block:: csharp

   // Step 1: Define the descending coefficient array p = { 5, 0, -3, 6, -2 }.

   // Step 2: Call SepalSolver's polynomial integration function with integration
   //         constant C = 0 to obtain the antiderivative polynomial P_int.

   // Step 3: Evaluate P_int at the upper limit (3.0) and lower limit (-1.0) using
   //         Polyval and subtract P_int(3.0) - P_int(-1.0).

   // Step 4: Verify that your result equals the exact analytical value 232.0.


Exercise 9: Differentiating After Integrating (Round-Trip Identity)
-------------------------------------------------------------------

Generate a random degree-7 polynomial :math:`P(x)`. Integrate it with an
arbitrary constant :math:`C = 42.0`, then differentiate the resulting
antiderivative. Verify that the recovered coefficients match :math:`P(x)`
to machine precision (:math:`< 10^{-14}`), demonstrating why the constant
of integration vanishes under differentiation.

Exercise 10: Polynomial Addition and Subtraction Array Alignment (Guided)
-------------------------------------------------------------------------

Add and subtract two polynomials of unequal degrees, verifying how descending
coefficient arrays must be right-aligned (padded with leading zeros) before
element-wise combination.


.. math::

   A(x) = 4x^5 - 2x^3 + x - 8, \qquad B(x) = 7x^2 - 5x + 3



.. code-block:: csharp

   // Step 1: Define descending coefficient arrays for A(x) (length 6) and B(x) (length 3).

   // Step 2: Compute S(x) = A(x) + B(x) and D(x) = A(x) - B(x) using SepalSolver's
   //         PolyAdd and PolySub routines.

   // Step 3: Verify that evaluating S(2.0) equals Polyval(A, 2.0) + Polyval(B, 2.0),
   //         and check the array length of both outputs.


Exercise 11: Polynomial Multiplication as Discrete Convolution (Conv)
---------------------------------------------------------------------

Multiply :math:`P_1(x) = 2x^3 - 3x + 4` and :math:`P_2(x) = x^2 + 5x - 2`
using SepalSolver's polynomial multiplication (``Conv``). Confirm that the
resulting coefficient array has length :math:`\deg(P_1) + \deg(P_2) + 1 = 6`
and verify the identity :math:`P_1(x)P_2(x)` at five distinct test points.

Exercise 12: Polynomial Long Division and Remainder Theorem (Guided)
--------------------------------------------------------------------

Perform polynomial division :math:`N(x) = Q(x)D(x) + R(x)` using ``Deconv``
and verify the Polynomial Remainder Theorem (:math:`R(c) = N(c)` when dividing
by a linear factor :math:`x - c`).


.. math::

   N(x) = 3x^4 - 4x^3 + 2x^2 - 7x + 9, \qquad D(x) = x - 2



.. code-block:: csharp

   // Step 1: Define numerator coefficients N = { 3, -4, 2, -7, 9 } and linear
   //         divisor D = { 1, -2 }.

   // Step 2: Call Deconv(N, D) to obtain the quotient Q and remainder R.

   // Step 3: Reconstruct N_rec = PolyAdd(Conv(Q, D), R) and verify that N_rec
   //         matches N identically.

   // Step 4: Compare the scalar remainder R[0] against Polyval(N, 2.0) to confirm
   //         the Polynomial Remainder Theorem.


Exercise 13: Expanding Factored Polynomials via Repeated Convolution
--------------------------------------------------------------------

Given a list of five real roots :math:`r = \{-3, -1, 0, 2, 4\}`, construct
the monic polynomial :math:`P(x) = \prod_{k=1}^{5}(x - r_k)` iteratively
using ``Conv``. Print the expanded coefficients, evaluate :math:`P(r_k)` at
every root to confirm exact zeros, and compute :math:`P'(2)` to verify that
all roots are simple.

Exercise 14: Companion Matrix Eigenvalues and Roots (Guided)
------------------------------------------------------------

Compute all real and complex roots of a polynomial using SepalSolver's
root-finding routine and verify that the roots match the eigenvalues of the
polynomial's companion matrix.


.. math::

   P(x) = x^4 - 2x^3 + 3x^2 - 2x + 2



.. code-block:: csharp

   // Step 1: Define descending coefficients p = { 1, -2, 3, -2, 2 }.

   // Step 2: Call SepalSolver's polynomial root finder to extract all four complex roots.

   // Step 3: Verify that the complex roots occur in conjugate pairs (a + bi, a - bi).

   // Step 4: Substitute each complex root back into P(z) and verify that |P(z)| < 1e-13.


Exercise 15: Multiplicity and Ill-Conditioning of Repeated Roots
----------------------------------------------------------------

Expand :math:`P(x) = (x - 1)^6` using ``Conv``, then pass the expanded
coefficients into SepalSolver's root finder. Observe how small floating-point
perturbations split a root of multiplicity 6 into a small circle of complex
roots of radius :math:`\mathcal{O}(\epsilon_{\text{mach}}^{1/6}) \approx 10^{-2.5}`
around :math:`z = 1`.

Exercise 16: Wilkinson's Polynomial Perturbation Sensitivity (Guided)
---------------------------------------------------------------------

Explore numerical ill-conditioning in polynomial root finding by constructing
a degree-12 Wilkinson polynomial and perturbing a single coefficient.


.. math::

   W_{12}(x) = \prod_{k=1}^{12} (x - k)



.. code-block:: csharp

   // Step 1: Construct the exact descending coefficients of W_12(x) by multiplying
   //         linear factors (x - 1), (x - 2), ..., (x - 12) via Conv.

   // Step 2: Compute the roots of the unperturbed polynomial and record their maximum
   //         deviation from the integers 1, 2, ..., 12.

   // Step 3: Perturb the coefficient of x^11 (index 1) by adding 1e-7, recompute
   //         the roots, and print which roots become complex conjugate pairs.


Exercise 17: Cubic Equation of State (van der Waals) Molar Volume
-----------------------------------------------------------------

The van der Waals equation of state for a real gas at pressure :math:`P` and
temperature :math:`T` can be written in polynomial form in terms of molar
volume :math:`V`:


.. math::

   P V^3 - (P b + R T) V^2 + a V - a b = 0


For carbon dioxide (:math:`a = 3.592\text{ L}^2\cdot\text{atm/mol}^2`,
:math:`b = 0.04267\text{ L/mol}`, :math:`R = 0.08206\text{ L}\cdot\text{atm/(mol}\cdot\text{K)}`)
at :math:`T = 300\text{ K}` and :math:`P = 50\text{ atm}`, assemble the cubic
polynomial, compute its roots, and identify the physically valid liquid and
vapor molar volumes.

Exercise 18: Beam Deflection Profile via Polynomial Integration
---------------------------------------------------------------

A simply supported beam of length :math:`L = 4\text{ m}` carries a linearly
varying distributed load :math:`w(x) = w_0 \frac{x}{L}` with :math:`w_0 = 6000\text{ N/m}`
and flexural rigidity :math:`EI = 2.5 \times 10^6\text{ N}\cdot\text{m}^2`.
Using ``Polyint`` repeatedly from the load relation :math:`EI y^{(4)}(x) = -w(x)`
and enforcing boundary conditions :math:`y(0) = y(L) = 0` and
:math:`y''(0) = y''(L) = 0`, construct the exact degree-5 deflection polynomial
:math:`y(x)` and find the location and magnitude of maximum deflection via ``Polyder``
and root finding.

Exercise 19: Discrete Orthogonal Projection vs. Monomial Polyfit (Guided)
-------------------------------------------------------------------------

Compare monomial polynomial fitting against shifted coordinates
:math:`\hat{x} = \frac{x - \mu}{\sigma}` when fitting a degree-6 polynomial
to data sampled on a narrow interval far from the origin, :math:`x \in [1000, 1002]`.


.. code-block:: csharp

   // Step 1: Generate 30 points x on [1000.0, 1002.0] and evaluate a smooth target
   //         function y = sin(3.0 * (x - 1000.0)).

   // Step 2: Fit a degree-6 polynomial directly on raw x using Polyfit and measure
   //         the maximum residual error across the interval.

   // Step 3: Normalize x_hat = (x - mean(x)) / std(x), fit a degree-6 polynomial
   //         on x_hat, and compare the residual error against the uncentered fit.


Exercise 20: Rational Function Partial Fraction & Pole Analysis
---------------------------------------------------------------

Consider a control system transfer function given as a ratio of two polynomials:


.. math::

   H(s) = \frac{N(s)}{D(s)} = \frac{s^3 + 4s^2 + 5s + 2}{s^4 + 7s^3 + 17s^2 + 17s + 6}


Using SepalSolver's polynomial root finder and ``Deconv``, find all system zeros
(roots of :math:`N(s)`) and poles (roots of :math:`D(s)`), verify whether any
pole-zero cancellation occurs, and confirm system stability by checking that
every pole lies strictly in the open left-half complex plane (:math:`\text{Re}(s) < 0`).

Exercise 21: Fitting a Full Quadratic Surface (Guided)
------------------------------------------------------

To fit a full quadratic surface :math:`z = a + bx + cy + dxy + ex^2 + fy^2`
to scattered 2D data, your design matrix :math:`A` requires six basis columns:
:math:`[1,\; x,\; y,\; xy,\; x^2,\; y^2]`. Complete the feature vectors,
assemble :math:`A`, and solve for the six coefficients using least squares.


.. code-block:: csharp

   // Data points
   ColVec x = [0, 1, 2, 0, 1, 2], y = [0, 0, 0, 1, 1, 1], z = [1.1, 2.0, 3.9, 2.2, 3.1, 5.1];

   // Step 1: Compute the cross term (xy) and quadratic terms (x^2, y^2) element-wise using .Times(...)

   // Step 2: Assemble the 6-column design matrix A = Hcat(...) with columns [1, x, y, xy, x^2, y^2]

   // Step 3: Solve the linear least-squares system A * c = z for the coefficient vector c = [a, b, c, d, e, f]
   //         and print the fitted surface parameters.



Exercises: Polynomials
======================

These exercises test your mastery of SepalSolver's polynomial representation,
Horner evaluation, univariate and multivariate polynomial fitting, polynomial
calculus, polynomial arithmetic, and root finding covered in Chapter 3.

Exercise 1: Descending-Order Convention and Polyval (Guided)
------------------------------------------------------------

SepalSolver stores polynomial coefficients in descending powers of :math:`x`,
from :math:`a_n x^n` down to the constant term :math:`a_0`. Evaluate the
fourth-degree polynomial below at a scalar point and across a vector of
query points.


.. math::

   P(x) = 3x^4 - 5x^3 + 0x^2 + 7x - 11



.. code-block:: csharp

   // Step 1: Define the coefficient array 'p' in descending order of powers,
   //         making sure to include the explicit 0.0 coefficient for x^2.

   // Step 2: Evaluate P(2.5) using SepalSolver's polynomial evaluation method
   //         and verify the result by hand (3*(39.0625) - 5*(15.625) + 17.5 - 11).

   // Step 3: Create a vector 'xGrid' of 100 points on [-2, 3], evaluate P(xGrid),
   //         and plot the resulting curve using PlotLib.


Exercise 2: Manual Horner's Scheme vs. Built-In Evaluation
----------------------------------------------------------

Implement Horner's nested evaluation loop for a descending coefficient array
:math:`[a_n, a_{n-1}, \dots, a_0]`:


.. math::

   P(x) = (\dots((a_n x + a_{n-1})x + a_{n-2})x + \dots + a_1)x + a_0


Evaluate :math:`P(x) = 2x^6 - 4x^5 + 3x^4 - x^3 + 8x^2 - 6x + 5` at
:math:`x = -1.35` using both your manual loop and SepalSolver's built-in
evaluator, and verify that their absolute difference is less than :math:`10^{-14}`.

Exercise 3: Leading Zeros and Degree Normalization
--------------------------------------------------

Construct a coefficient vector ``p = { 0.0, 0.0, 4.0, -2.0, 1.0 }`` representing
:math:`4x^2 - 2x + 1` padded with leading zeros. Test how SepalSolver's
evaluation, differentiation, and root-finding routines handle leading zero
coefficients, and write a short helper routine to strip leading zeros cleanly.

Exercise 4: Univariate Polynomial Fitting with Polyfit (Guided)
---------------------------------------------------------------

Fit a cubic polynomial to noisy sensor measurements of a nonlinear calibration
curve using SepalSolver's least-squares ``Polyfit`` routine.


.. math::

   y(x) = 0.5x^3 - 2.0x^2 + 1.5x + 4.0 + \varepsilon



.. code-block:: csharp

   // Step 1: Generate 25 equally spaced x-values on [-2, 4] and compute y using
   //         the exact cubic formula plus small deterministic or seeded noise.

   // Step 2: Call Polyfit(x, y, 3) to recover the descending coefficient vector.

   // Step 3: Print the fitted coefficients alongside the true coefficients
   //         [0.5, -2.0, 1.5, 4.0].

   // Step 4: Evaluate the fitted polynomial on a fine 200-point grid and plot
   //         both the noisy scatter data and the smooth fitted curve.


Exercise 5: Overfitting and Vandermonde Ill-Conditioning
--------------------------------------------------------

Sample 12 data points from :math:`f(x) = \cos(2x)` on :math:`[0, \pi]`. Fit
polynomials of degree :math:`d = 2, 4, 8, 11` using ``Polyfit``. Compute the
root-mean-square error (RMSE) on the training nodes versus 100 independent test
nodes, and observe how high-degree polynomial fits oscillate wildly between
sample points.

Exercise 6: Multivariate Polynomial Fitting (Guided)
----------------------------------------------------

Model a two-variable response surface :math:`z(x, y)` from scattered experimental
data using SepalSolver's multivariate polynomial fitting capability.


.. math::

   z(x, y) = 2.0 + 1.5x - 0.8y + 0.4x^2 - 1.2xy + 0.9y^2



.. code-block:: csharp

   // Step 1: Create a grid or scattered set of 36 (x, y) coordinate pairs over
   //         [-2, 2] x [-2, 2] and evaluate the exact quadratic surface z(x, y).

   // Step 2: Fit a 2D polynomial of total degree 2 to the (x, y, z) dataset using
   //         SepalSolver's multivariate polynomial fitter.

   // Step 3: Evaluate the fitted surface at test point (x = 1.25, y = -0.75) and
   //         verify that the prediction error is below 1e-12.


Exercise 7: Polynomial Differentiation (Polyder) and Critical Points
--------------------------------------------------------------------

Given :math:`P(x) = x^4 - 6x^3 + 5x^2 + 12x - 4`, compute its first derivative
:math:`P'(x)` and second derivative :math:`P''(x)` using SepalSolver's
polynomial differentiation routine. Find the roots of :math:`P'(x) = 0` and
use the sign of :math:`P''(x)` at each stationary point to classify local
minima and maxima.

Exercise 8: Definite Integration via Polyint (Guided)
-----------------------------------------------------

Compute the exact definite integral of a polynomial analytically using
SepalSolver's polynomial integration routine and verify the Fundamental
Theorem of Calculus.


.. math::

   I = \int_{-1}^{3} \left(5x^4 - 3x^2 + 6x - 2\right) dx



.. code-block:: csharp

   // Step 1: Define the descending coefficient array p = { 5, 0, -3, 6, -2 }.

   // Step 2: Call SepalSolver's polynomial integration function with integration
   //         constant C = 0 to obtain the antiderivative polynomial P_int.

   // Step 3: Evaluate P_int at the upper limit (3.0) and lower limit (-1.0) using
   //         Polyval and subtract P_int(3.0) - P_int(-1.0).

   // Step 4: Verify that your result equals the exact analytical value 232.0.


Exercise 9: Differentiating After Integrating (Round-Trip Identity)
-------------------------------------------------------------------

Generate a random degree-7 polynomial :math:`P(x)`. Integrate it with an
arbitrary constant :math:`C = 42.0`, then differentiate the resulting
antiderivative. Verify that the recovered coefficients match :math:`P(x)`
to machine precision (:math:`< 10^{-14}`), demonstrating why the constant
of integration vanishes under differentiation.

Exercise 10: Polynomial Addition and Subtraction Array Alignment (Guided)
-------------------------------------------------------------------------

Add and subtract two polynomials of unequal degrees, verifying how descending
coefficient arrays must be right-aligned (padded with leading zeros) before
element-wise combination.


.. math::

   A(x) = 4x^5 - 2x^3 + x - 8, \qquad B(x) = 7x^2 - 5x + 3



.. code-block:: csharp

   // Step 1: Define descending coefficient arrays for A(x) (length 6) and B(x) (length 3).

   // Step 2: Compute S(x) = A(x) + B(x) and D(x) = A(x) - B(x) using SepalSolver's
   //         PolyAdd and PolySub routines.

   // Step 3: Verify that evaluating S(2.0) equals Polyval(A, 2.0) + Polyval(B, 2.0),
   //         and check the array length of both outputs.


Exercise 11: Polynomial Multiplication as Discrete Convolution (Conv)
---------------------------------------------------------------------

Multiply :math:`P_1(x) = 2x^3 - 3x + 4` and :math:`P_2(x) = x^2 + 5x - 2`
using SepalSolver's polynomial multiplication (``Conv``). Confirm that the
resulting coefficient array has length :math:`\deg(P_1) + \deg(P_2) + 1 = 6`
and verify the identity :math:`P_1(x)P_2(x)` at five distinct test points.

Exercise 12: Polynomial Long Division and Remainder Theorem (Guided)
--------------------------------------------------------------------

Perform polynomial division :math:`N(x) = Q(x)D(x) + R(x)` using ``Deconv``
and verify the Polynomial Remainder Theorem (:math:`R(c) = N(c)` when dividing
by a linear factor :math:`x - c`).


.. math::

   N(x) = 3x^4 - 4x^3 + 2x^2 - 7x + 9, \qquad D(x) = x - 2



.. code-block:: csharp

   // Step 1: Define numerator coefficients N = { 3, -4, 2, -7, 9 } and linear
   //         divisor D = { 1, -2 }.

   // Step 2: Call Deconv(N, D) to obtain the quotient Q and remainder R.

   // Step 3: Reconstruct N_rec = PolyAdd(Conv(Q, D), R) and verify that N_rec
   //         matches N identically.

   // Step 4: Compare the scalar remainder R[0] against Polyval(N, 2.0) to confirm
   //         the Polynomial Remainder Theorem.


Exercise 13: Expanding Factored Polynomials via Repeated Convolution
--------------------------------------------------------------------

Given a list of five real roots :math:`r = \{-3, -1, 0, 2, 4\}`, construct
the monic polynomial :math:`P(x) = \prod_{k=1}^{5}(x - r_k)` iteratively
using ``Conv``. Print the expanded coefficients, evaluate :math:`P(r_k)` at
every root to confirm exact zeros, and compute :math:`P'(2)` to verify that
all roots are simple.

Exercise 14: Companion Matrix Eigenvalues and Roots (Guided)
------------------------------------------------------------

Compute all real and complex roots of a polynomial using SepalSolver's
root-finding routine and verify that the roots match the eigenvalues of the
polynomial's companion matrix.


.. math::

   P(x) = x^4 - 2x^3 + 3x^2 - 2x + 2



.. code-block:: csharp

   // Step 1: Define descending coefficients p = { 1, -2, 3, -2, 2 }.

   // Step 2: Call SepalSolver's polynomial root finder to extract all four complex roots.

   // Step 3: Verify that the complex roots occur in conjugate pairs (a + bi, a - bi).

   // Step 4: Substitute each complex root back into P(z) and verify that |P(z)| < 1e-13.


Exercise 15: Multiplicity and Ill-Conditioning of Repeated Roots
----------------------------------------------------------------

Expand :math:`P(x) = (x - 1)^6` using ``Conv``, then pass the expanded
coefficients into SepalSolver's root finder. Observe how small floating-point
perturbations split a root of multiplicity 6 into a small circle of complex
roots of radius :math:`\mathcal{O}(\epsilon_{\text{mach}}^{1/6}) \approx 10^{-2.5}`
around :math:`z = 1`.

Exercise 16: Wilkinson's Polynomial Perturbation Sensitivity (Guided)
---------------------------------------------------------------------

Explore numerical ill-conditioning in polynomial root finding by constructing
a degree-12 Wilkinson polynomial and perturbing a single coefficient.


.. math::

   W_{12}(x) = \prod_{k=1}^{12} (x - k)



.. code-block:: csharp

   // Step 1: Construct the exact descending coefficients of W_12(x) by multiplying
   //         linear factors (x - 1), (x - 2), ..., (x - 12) via Conv.

   // Step 2: Compute the roots of the unperturbed polynomial and record their maximum
   //         deviation from the integers 1, 2, ..., 12.

   // Step 3: Perturb the coefficient of x^11 (index 1) by adding 1e-7, recompute
   //         the roots, and print which roots become complex conjugate pairs.


Exercise 17: Cubic Equation of State (van der Waals) Molar Volume
-----------------------------------------------------------------

The van der Waals equation of state for a real gas at pressure :math:`P` and
temperature :math:`T` can be written in polynomial form in terms of molar
volume :math:`V`:


.. math::

   P V^3 - (P b + R T) V^2 + a V - a b = 0


For carbon dioxide (:math:`a = 3.592\text{ L}^2\cdot\text{atm/mol}^2`,
:math:`b = 0.04267\text{ L/mol}`, :math:`R = 0.08206\text{ L}\cdot\text{atm/(mol}\cdot\text{K)}`)
at :math:`T = 300\text{ K}` and :math:`P = 50\text{ atm}`, assemble the cubic
polynomial, compute its roots, and identify the physically valid liquid and
vapor molar volumes.

Exercise 18: Beam Deflection Profile via Polynomial Integration
---------------------------------------------------------------

A simply supported beam of length :math:`L = 4\text{ m}` carries a linearly
varying distributed load :math:`w(x) = w_0 \frac{x}{L}` with :math:`w_0 = 6000\text{ N/m}`
and flexural rigidity :math:`EI = 2.5 \times 10^6\text{ N}\cdot\text{m}^2`.
Using ``Polyint`` repeatedly from the load relation :math:`EI y^{(4)}(x) = -w(x)`
and enforcing boundary conditions :math:`y(0) = y(L) = 0` and
:math:`y''(0) = y''(L) = 0`, construct the exact degree-5 deflection polynomial
:math:`y(x)` and find the location and magnitude of maximum deflection via ``Polyder``
and root finding.

Exercise 19: Discrete Orthogonal Projection vs. Monomial Polyfit (Guided)
-------------------------------------------------------------------------

Compare monomial polynomial fitting against shifted coordinates
:math:`\hat{x} = \frac{x - \mu}{\sigma}` when fitting a degree-6 polynomial
to data sampled on a narrow interval far from the origin, :math:`x \in [1000, 1002]`.


.. code-block:: csharp

   // Step 1: Generate 30 points x on [1000.0, 1002.0] and evaluate a smooth target
   //         function y = sin(3.0 * (x - 1000.0)).

   // Step 2: Fit a degree-6 polynomial directly on raw x using Polyfit and measure
   //         the maximum residual error across the interval.

   // Step 3: Normalize x_hat = (x - mean(x)) / std(x), fit a degree-6 polynomial
   //         on x_hat, and compare the residual error against the uncentered fit.


Exercise 20: Rational Function Partial Fraction & Pole Analysis
---------------------------------------------------------------

Consider a control system transfer function given as a ratio of two polynomials:


.. math::

   H(s) = \frac{N(s)}{D(s)} = \frac{s^3 + 4s^2 + 5s + 2}{s^4 + 7s^3 + 17s^2 + 17s + 6}


Using SepalSolver's polynomial root finder and ``Deconv``, find all system zeros
(roots of :math:`N(s)`) and poles (roots of :math:`D(s)`), verify whether any
pole-zero cancellation occurs, and confirm system stability by checking that
every pole lies strictly in the open left-half complex plane (:math:`\text{Re}(s) < 0`).

Exercise 21: Fitting a Full Quadratic Surface (Guided)
------------------------------------------------------

To fit a full quadratic surface :math:`z = a + bx + cy + dxy + ex^2 + fy^2`
to scattered 2D data, your design matrix :math:`A` requires six basis columns:
:math:`[1,\; x,\; y,\; xy,\; x^2,\; y^2]`. Complete the feature vectors,
assemble :math:`A`, and solve for the six coefficients using least squares.


.. code-block:: csharp

   // Data points
   ColVec x = [0, 1, 2, 0, 1, 2], y = [0, 0, 0, 1, 1, 1], z = [1.1, 2.0, 3.9, 2.2, 3.1, 5.1];

   // Step 1: Compute the cross term (xy) and quadratic terms (x^2, y^2) element-wise using .Times(...)

   // Step 2: Assemble the 6-column design matrix A = Hcat(...) with columns [1, x, y, xy, x^2, y^2]

   // Step 3: Solve the linear least-squares system A * c = z for the coefficient vector c = [a, b, c, d, e, f]
   //         and print the fitted surface parameters.



Exercises: Polynomials
======================

These exercises test your mastery of SepalSolver's polynomial representation,
Horner evaluation, univariate and multivariate polynomial fitting, polynomial
calculus, polynomial arithmetic, and root finding covered in Chapter 3.

Exercise 1: Descending-Order Convention and Polyval (Guided)
------------------------------------------------------------

SepalSolver stores polynomial coefficients in descending powers of :math:`x`,
from :math:`a_n x^n` down to the constant term :math:`a_0`. Evaluate the
fourth-degree polynomial below at a scalar point and across a vector of
query points.


.. math::

   P(x) = 3x^4 - 5x^3 + 0x^2 + 7x - 11



.. code-block:: csharp

   // Step 1: Define the coefficient array 'p' in descending order of powers,
   //         making sure to include the explicit 0.0 coefficient for x^2.

   // Step 2: Evaluate P(2.5) using SepalSolver's polynomial evaluation method
   //         and verify the result by hand (3*(39.0625) - 5*(15.625) + 17.5 - 11).

   // Step 3: Create a vector 'xGrid' of 100 points on [-2, 3], evaluate P(xGrid),
   //         and plot the resulting curve using PlotLib.


Exercise 2: Manual Horner's Scheme vs. Built-In Evaluation
----------------------------------------------------------

Implement Horner's nested evaluation loop for a descending coefficient array
:math:`[a_n, a_{n-1}, \dots, a_0]`:


.. math::

   P(x) = (\dots((a_n x + a_{n-1})x + a_{n-2})x + \dots + a_1)x + a_0


Evaluate :math:`P(x) = 2x^6 - 4x^5 + 3x^4 - x^3 + 8x^2 - 6x + 5` at
:math:`x = -1.35` using both your manual loop and SepalSolver's built-in
evaluator, and verify that their absolute difference is less than :math:`10^{-14}`.

Exercise 3: Leading Zeros and Degree Normalization
--------------------------------------------------

Construct a coefficient vector ``p = { 0.0, 0.0, 4.0, -2.0, 1.0 }`` representing
:math:`4x^2 - 2x + 1` padded with leading zeros. Test how SepalSolver's
evaluation, differentiation, and root-finding routines handle leading zero
coefficients, and write a short helper routine to strip leading zeros cleanly.

Exercise 4: Univariate Polynomial Fitting with Polyfit (Guided)
---------------------------------------------------------------

Fit a cubic polynomial to noisy sensor measurements of a nonlinear calibration
curve using SepalSolver's least-squares ``Polyfit`` routine.


.. math::

   y(x) = 0.5x^3 - 2.0x^2 + 1.5x + 4.0 + \varepsilon



.. code-block:: csharp

   // Step 1: Generate 25 equally spaced x-values on [-2, 4] and compute y using
   //         the exact cubic formula plus small deterministic or seeded noise.

   // Step 2: Call Polyfit(x, y, 3) to recover the descending coefficient vector.

   // Step 3: Print the fitted coefficients alongside the true coefficients
   //         [0.5, -2.0, 1.5, 4.0].

   // Step 4: Evaluate the fitted polynomial on a fine 200-point grid and plot
   //         both the noisy scatter data and the smooth fitted curve.


Exercise 5: Overfitting and Vandermonde Ill-Conditioning
--------------------------------------------------------

Sample 12 data points from :math:`f(x) = \cos(2x)` on :math:`[0, \pi]`. Fit
polynomials of degree :math:`d = 2, 4, 8, 11` using ``Polyfit``. Compute the
root-mean-square error (RMSE) on the training nodes versus 100 independent test
nodes, and observe how high-degree polynomial fits oscillate wildly between
sample points.

Exercise 6: Multivariate Polynomial Fitting (Guided)
----------------------------------------------------

Model a two-variable response surface :math:`z(x, y)` from scattered experimental
data using SepalSolver's multivariate polynomial fitting capability.


.. math::

   z(x, y) = 2.0 + 1.5x - 0.8y + 0.4x^2 - 1.2xy + 0.9y^2



.. code-block:: csharp

   // Step 1: Create a grid or scattered set of 36 (x, y) coordinate pairs over
   //         [-2, 2] x [-2, 2] and evaluate the exact quadratic surface z(x, y).

   // Step 2: Fit a 2D polynomial of total degree 2 to the (x, y, z) dataset using
   //         SepalSolver's multivariate polynomial fitter.

   // Step 3: Evaluate the fitted surface at test point (x = 1.25, y = -0.75) and
   //         verify that the prediction error is below 1e-12.


Exercise 7: Polynomial Differentiation (Polyder) and Critical Points
--------------------------------------------------------------------

Given :math:`P(x) = x^4 - 6x^3 + 5x^2 + 12x - 4`, compute its first derivative
:math:`P'(x)` and second derivative :math:`P''(x)` using SepalSolver's
polynomial differentiation routine. Find the roots of :math:`P'(x) = 0` and
use the sign of :math:`P''(x)` at each stationary point to classify local
minima and maxima.

Exercise 8: Definite Integration via Polyint (Guided)
-----------------------------------------------------

Compute the exact definite integral of a polynomial analytically using
SepalSolver's polynomial integration routine and verify the Fundamental
Theorem of Calculus.


.. math::

   I = \int_{-1}^{3} \left(5x^4 - 3x^2 + 6x - 2\right) dx



.. code-block:: csharp

   // Step 1: Define the descending coefficient array p = { 5, 0, -3, 6, -2 }.

   // Step 2: Call SepalSolver's polynomial integration function with integration
   //         constant C = 0 to obtain the antiderivative polynomial P_int.

   // Step 3: Evaluate P_int at the upper limit (3.0) and lower limit (-1.0) using
   //         Polyval and subtract P_int(3.0) - P_int(-1.0).

   // Step 4: Verify that your result equals the exact analytical value 232.0.


Exercise 9: Differentiating After Integrating (Round-Trip Identity)
-------------------------------------------------------------------

Generate a random degree-7 polynomial :math:`P(x)`. Integrate it with an
arbitrary constant :math:`C = 42.0`, then differentiate the resulting
antiderivative. Verify that the recovered coefficients match :math:`P(x)`
to machine precision (:math:`< 10^{-14}`), demonstrating why the constant
of integration vanishes under differentiation.

Exercise 10: Polynomial Addition and Subtraction Array Alignment (Guided)
-------------------------------------------------------------------------

Add and subtract two polynomials of unequal degrees, verifying how descending
coefficient arrays must be right-aligned (padded with leading zeros) before
element-wise combination.


.. math::

   A(x) = 4x^5 - 2x^3 + x - 8, \qquad B(x) = 7x^2 - 5x + 3



.. code-block:: csharp

   // Step 1: Define descending coefficient arrays for A(x) (length 6) and B(x) (length 3).

   // Step 2: Compute S(x) = A(x) + B(x) and D(x) = A(x) - B(x) using SepalSolver's
   //         PolyAdd and PolySub routines.

   // Step 3: Verify that evaluating S(2.0) equals Polyval(A, 2.0) + Polyval(B, 2.0),
   //         and check the array length of both outputs.


Exercise 11: Polynomial Multiplication as Discrete Convolution (Conv)
---------------------------------------------------------------------

Multiply :math:`P_1(x) = 2x^3 - 3x + 4` and :math:`P_2(x) = x^2 + 5x - 2`
using SepalSolver's polynomial multiplication (``Conv``). Confirm that the
resulting coefficient array has length :math:`\deg(P_1) + \deg(P_2) + 1 = 6`
and verify the identity :math:`P_1(x)P_2(x)` at five distinct test points.

Exercise 12: Polynomial Long Division and Remainder Theorem (Guided)
--------------------------------------------------------------------

Perform polynomial division :math:`N(x) = Q(x)D(x) + R(x)` using ``Deconv``
and verify the Polynomial Remainder Theorem (:math:`R(c) = N(c)` when dividing
by a linear factor :math:`x - c`).


.. math::

   N(x) = 3x^4 - 4x^3 + 2x^2 - 7x + 9, \qquad D(x) = x - 2



.. code-block:: csharp

   // Step 1: Define numerator coefficients N = { 3, -4, 2, -7, 9 } and linear
   //         divisor D = { 1, -2 }.

   // Step 2: Call Deconv(N, D) to obtain the quotient Q and remainder R.

   // Step 3: Reconstruct N_rec = PolyAdd(Conv(Q, D), R) and verify that N_rec
   //         matches N identically.

   // Step 4: Compare the scalar remainder R[0] against Polyval(N, 2.0) to confirm
   //         the Polynomial Remainder Theorem.


Exercise 13: Expanding Factored Polynomials via Repeated Convolution
--------------------------------------------------------------------

Given a list of five real roots :math:`r = \{-3, -1, 0, 2, 4\}`, construct
the monic polynomial :math:`P(x) = \prod_{k=1}^{5}(x - r_k)` iteratively
using ``Conv``. Print the expanded coefficients, evaluate :math:`P(r_k)` at
every root to confirm exact zeros, and compute :math:`P'(2)` to verify that
all roots are simple.

Exercise 14: Companion Matrix Eigenvalues and Roots (Guided)
------------------------------------------------------------

Compute all real and complex roots of a polynomial using SepalSolver's
root-finding routine and verify that the roots match the eigenvalues of the
polynomial's companion matrix.


.. math::

   P(x) = x^4 - 2x^3 + 3x^2 - 2x + 2



.. code-block:: csharp

   // Step 1: Define descending coefficients p = { 1, -2, 3, -2, 2 }.

   // Step 2: Call SepalSolver's polynomial root finder to extract all four complex roots.

   // Step 3: Verify that the complex roots occur in conjugate pairs (a + bi, a - bi).

   // Step 4: Substitute each complex root back into P(z) and verify that |P(z)| < 1e-13.


Exercise 15: Multiplicity and Ill-Conditioning of Repeated Roots
----------------------------------------------------------------

Expand :math:`P(x) = (x - 1)^6` using ``Conv``, then pass the expanded
coefficients into SepalSolver's root finder. Observe how small floating-point
perturbations split a root of multiplicity 6 into a small circle of complex
roots of radius :math:`\mathcal{O}(\epsilon_{\text{mach}}^{1/6}) \approx 10^{-2.5}`
around :math:`z = 1`.

Exercise 16: Wilkinson's Polynomial Perturbation Sensitivity (Guided)
---------------------------------------------------------------------

Explore numerical ill-conditioning in polynomial root finding by constructing
a degree-12 Wilkinson polynomial and perturbing a single coefficient.


.. math::

   W_{12}(x) = \prod_{k=1}^{12} (x - k)



.. code-block:: csharp

   // Step 1: Construct the exact descending coefficients of W_12(x) by multiplying
   //         linear factors (x - 1), (x - 2), ..., (x - 12) via Conv.

   // Step 2: Compute the roots of the unperturbed polynomial and record their maximum
   //         deviation from the integers 1, 2, ..., 12.

   // Step 3: Perturb the coefficient of x^11 (index 1) by adding 1e-7, recompute
   //         the roots, and print which roots become complex conjugate pairs.


Exercise 17: Cubic Equation of State (van der Waals) Molar Volume
-----------------------------------------------------------------

The van der Waals equation of state for a real gas at pressure :math:`P` and
temperature :math:`T` can be written in polynomial form in terms of molar
volume :math:`V`:


.. math::

   P V^3 - (P b + R T) V^2 + a V - a b = 0


For carbon dioxide (:math:`a = 3.592\text{ L}^2\cdot\text{atm/mol}^2`,
:math:`b = 0.04267\text{ L/mol}`, :math:`R = 0.08206\text{ L}\cdot\text{atm/(mol}\cdot\text{K)}`)
at :math:`T = 300\text{ K}` and :math:`P = 50\text{ atm}`, assemble the cubic
polynomial, compute its roots, and identify the physically valid liquid and
vapor molar volumes.

Exercise 18: Beam Deflection Profile via Polynomial Integration
---------------------------------------------------------------

A simply supported beam of length :math:`L = 4\text{ m}` carries a linearly
varying distributed load :math:`w(x) = w_0 \frac{x}{L}` with :math:`w_0 = 6000\text{ N/m}`
and flexural rigidity :math:`EI = 2.5 \times 10^6\text{ N}\cdot\text{m}^2`.
Using ``Polyint`` repeatedly from the load relation :math:`EI y^{(4)}(x) = -w(x)`
and enforcing boundary conditions :math:`y(0) = y(L) = 0` and
:math:`y''(0) = y''(L) = 0`, construct the exact degree-5 deflection polynomial
:math:`y(x)` and find the location and magnitude of maximum deflection via ``Polyder``
and root finding.

Exercise 19: Discrete Orthogonal Projection vs. Monomial Polyfit (Guided)
-------------------------------------------------------------------------

Compare monomial polynomial fitting against shifted coordinates
:math:`\hat{x} = \frac{x - \mu}{\sigma}` when fitting a degree-6 polynomial
to data sampled on a narrow interval far from the origin, :math:`x \in [1000, 1002]`.


.. code-block:: csharp

   // Step 1: Generate 30 points x on [1000.0, 1002.0] and evaluate a smooth target
   //         function y = sin(3.0 * (x - 1000.0)).

   // Step 2: Fit a degree-6 polynomial directly on raw x using Polyfit and measure
   //         the maximum residual error across the interval.

   // Step 3: Normalize x_hat = (x - mean(x)) / std(x), fit a degree-6 polynomial
   //         on x_hat, and compare the residual error against the uncentered fit.


Exercise 20: Rational Function Partial Fraction & Pole Analysis
---------------------------------------------------------------

Consider a control system transfer function given as a ratio of two polynomials:


.. math::

   H(s) = \frac{N(s)}{D(s)} = \frac{s^3 + 4s^2 + 5s + 2}{s^4 + 7s^3 + 17s^2 + 17s + 6}


Using SepalSolver's polynomial root finder and ``Deconv``, find all system zeros
(roots of :math:`N(s)`) and poles (roots of :math:`D(s)`), verify whether any
pole-zero cancellation occurs, and confirm system stability by checking that
every pole lies strictly in the open left-half complex plane (:math:`\text{Re}(s) < 0`).

Exercise 21: Fitting a Full Quadratic Surface (Guided)
------------------------------------------------------

To fit a full quadratic surface :math:`z = a + bx + cy + dxy + ex^2 + fy^2`
to scattered 2D data, your design matrix :math:`A` requires six basis columns:
:math:`[1,\; x,\; y,\; xy,\; x^2,\; y^2]`. Complete the feature vectors,
assemble :math:`A`, and solve for the six coefficients using least squares.


.. code-block:: csharp

   // Data points
   ColVec x = [0, 1, 2, 0, 1, 2], y = [0, 0, 0, 1, 1, 1], z = [1.1, 2.0, 3.9, 2.2, 3.1, 5.1];

   // Step 1: Compute the cross term (xy) and quadratic terms (x^2, y^2) element-wise using .Times(...)

   // Step 2: Assemble the 6-column design matrix A = Hcat(...) with columns [1, x, y, xy, x^2, y^2]

   // Step 3: Solve the linear least-squares system A * c = z for the coefficient vector c = [a, b, c, d, e, f]
   //         and print the fitted surface parameters.



Exercises: Polynomials
======================

These exercises test your mastery of SepalSolver's polynomial representation,
Horner evaluation, univariate and multivariate polynomial fitting, polynomial
calculus, polynomial arithmetic, and root finding covered in Chapter 3.

Exercise 1: Descending-Order Convention and Polyval (Guided)
------------------------------------------------------------

SepalSolver stores polynomial coefficients in descending powers of :math:`x`,
from :math:`a_n x^n` down to the constant term :math:`a_0`. Evaluate the
fourth-degree polynomial below at a scalar point and across a vector of
query points.


.. math::

   P(x) = 3x^4 - 5x^3 + 0x^2 + 7x - 11



.. code-block:: csharp

   // Step 1: Define the coefficient array 'p' in descending order of powers,
   //         making sure to include the explicit 0.0 coefficient for x^2.

   // Step 2: Evaluate P(2.5) using SepalSolver's polynomial evaluation method
   //         and verify the result by hand (3*(39.0625) - 5*(15.625) + 17.5 - 11).

   // Step 3: Create a vector 'xGrid' of 100 points on [-2, 3], evaluate P(xGrid),
   //         and plot the resulting curve using PlotLib.


Exercise 2: Manual Horner's Scheme vs. Built-In Evaluation
----------------------------------------------------------

Implement Horner's nested evaluation loop for a descending coefficient array
:math:`[a_n, a_{n-1}, \dots, a_0]`:


.. math::

   P(x) = (\dots((a_n x + a_{n-1})x + a_{n-2})x + \dots + a_1)x + a_0


Evaluate :math:`P(x) = 2x^6 - 4x^5 + 3x^4 - x^3 + 8x^2 - 6x + 5` at
:math:`x = -1.35` using both your manual loop and SepalSolver's built-in
evaluator, and verify that their absolute difference is less than :math:`10^{-14}`.

Exercise 3: Leading Zeros and Degree Normalization
--------------------------------------------------

Construct a coefficient vector ``p = { 0.0, 0.0, 4.0, -2.0, 1.0 }`` representing
:math:`4x^2 - 2x + 1` padded with leading zeros. Test how SepalSolver's
evaluation, differentiation, and root-finding routines handle leading zero
coefficients, and write a short helper routine to strip leading zeros cleanly.

Exercise 4: Univariate Polynomial Fitting with Polyfit (Guided)
---------------------------------------------------------------

Fit a cubic polynomial to noisy sensor measurements of a nonlinear calibration
curve using SepalSolver's least-squares ``Polyfit`` routine.


.. math::

   y(x) = 0.5x^3 - 2.0x^2 + 1.5x + 4.0 + \varepsilon



.. code-block:: csharp

   // Step 1: Generate 25 equally spaced x-values on [-2, 4] and compute y using
   //         the exact cubic formula plus small deterministic or seeded noise.

   // Step 2: Call Polyfit(x, y, 3) to recover the descending coefficient vector.

   // Step 3: Print the fitted coefficients alongside the true coefficients
   //         [0.5, -2.0, 1.5, 4.0].

   // Step 4: Evaluate the fitted polynomial on a fine 200-point grid and plot
   //         both the noisy scatter data and the smooth fitted curve.


Exercise 5: Overfitting and Vandermonde Ill-Conditioning
--------------------------------------------------------

Sample 12 data points from :math:`f(x) = \cos(2x)` on :math:`[0, \pi]`. Fit
polynomials of degree :math:`d = 2, 4, 8, 11` using ``Polyfit``. Compute the
root-mean-square error (RMSE) on the training nodes versus 100 independent test
nodes, and observe how high-degree polynomial fits oscillate wildly between
sample points.

Exercise 6: Multivariate Polynomial Fitting (Guided)
----------------------------------------------------

Model a two-variable response surface :math:`z(x, y)` from scattered experimental
data using SepalSolver's multivariate polynomial fitting capability.


.. math::

   z(x, y) = 2.0 + 1.5x - 0.8y + 0.4x^2 - 1.2xy + 0.9y^2



.. code-block:: csharp

   // Step 1: Create a grid or scattered set of 36 (x, y) coordinate pairs over
   //         [-2, 2] x [-2, 2] and evaluate the exact quadratic surface z(x, y).

   // Step 2: Fit a 2D polynomial of total degree 2 to the (x, y, z) dataset using
   //         SepalSolver's multivariate polynomial fitter.

   // Step 3: Evaluate the fitted surface at test point (x = 1.25, y = -0.75) and
   //         verify that the prediction error is below 1e-12.


Exercise 7: Polynomial Differentiation (Polyder) and Critical Points
--------------------------------------------------------------------

Given :math:`P(x) = x^4 - 6x^3 + 5x^2 + 12x - 4`, compute its first derivative
:math:`P'(x)` and second derivative :math:`P''(x)` using SepalSolver's
polynomial differentiation routine. Find the roots of :math:`P'(x) = 0` and
use the sign of :math:`P''(x)` at each stationary point to classify local
minima and maxima.

Exercise 8: Definite Integration via Polyint (Guided)
-----------------------------------------------------

Compute the exact definite integral of a polynomial analytically using
SepalSolver's polynomial integration routine and verify the Fundamental
Theorem of Calculus.


.. math::

   I = \int_{-1}^{3} \left(5x^4 - 3x^2 + 6x - 2\right) dx



.. code-block:: csharp

   // Step 1: Define the descending coefficient array p = { 5, 0, -3, 6, -2 }.

   // Step 2: Call SepalSolver's polynomial integration function with integration
   //         constant C = 0 to obtain the antiderivative polynomial P_int.

   // Step 3: Evaluate P_int at the upper limit (3.0) and lower limit (-1.0) using
   //         Polyval and subtract P_int(3.0) - P_int(-1.0).

   // Step 4: Verify that your result equals the exact analytical value 232.0.


Exercise 9: Differentiating After Integrating (Round-Trip Identity)
-------------------------------------------------------------------

Generate a random degree-7 polynomial :math:`P(x)`. Integrate it with an
arbitrary constant :math:`C = 42.0`, then differentiate the resulting
antiderivative. Verify that the recovered coefficients match :math:`P(x)`
to machine precision (:math:`< 10^{-14}`), demonstrating why the constant
of integration vanishes under differentiation.

Exercise 10: Polynomial Addition and Subtraction Array Alignment (Guided)
-------------------------------------------------------------------------

Add and subtract two polynomials of unequal degrees, verifying how descending
coefficient arrays must be right-aligned (padded with leading zeros) before
element-wise combination.


.. math::

   A(x) = 4x^5 - 2x^3 + x - 8, \qquad B(x) = 7x^2 - 5x + 3



.. code-block:: csharp

   // Step 1: Define descending coefficient arrays for A(x) (length 6) and B(x) (length 3).

   // Step 2: Compute S(x) = A(x) + B(x) and D(x) = A(x) - B(x) using SepalSolver's
   //         PolyAdd and PolySub routines.

   // Step 3: Verify that evaluating S(2.0) equals Polyval(A, 2.0) + Polyval(B, 2.0),
   //         and check the array length of both outputs.


Exercise 11: Polynomial Multiplication as Discrete Convolution (Conv)
---------------------------------------------------------------------

Multiply :math:`P_1(x) = 2x^3 - 3x + 4` and :math:`P_2(x) = x^2 + 5x - 2`
using SepalSolver's polynomial multiplication (``Conv``). Confirm that the
resulting coefficient array has length :math:`\deg(P_1) + \deg(P_2) + 1 = 6`
and verify the identity :math:`P_1(x)P_2(x)` at five distinct test points.

Exercise 12: Polynomial Long Division and Remainder Theorem (Guided)
--------------------------------------------------------------------

Perform polynomial division :math:`N(x) = Q(x)D(x) + R(x)` using ``Deconv``
and verify the Polynomial Remainder Theorem (:math:`R(c) = N(c)` when dividing
by a linear factor :math:`x - c`).


.. math::

   N(x) = 3x^4 - 4x^3 + 2x^2 - 7x + 9, \qquad D(x) = x - 2



.. code-block:: csharp

   // Step 1: Define numerator coefficients N = { 3, -4, 2, -7, 9 } and linear
   //         divisor D = { 1, -2 }.

   // Step 2: Call Deconv(N, D) to obtain the quotient Q and remainder R.

   // Step 3: Reconstruct N_rec = PolyAdd(Conv(Q, D), R) and verify that N_rec
   //         matches N identically.

   // Step 4: Compare the scalar remainder R[0] against Polyval(N, 2.0) to confirm
   //         the Polynomial Remainder Theorem.


Exercise 13: Expanding Factored Polynomials via Repeated Convolution
--------------------------------------------------------------------

Given a list of five real roots :math:`r = \{-3, -1, 0, 2, 4\}`, construct
the monic polynomial :math:`P(x) = \prod_{k=1}^{5}(x - r_k)` iteratively
using ``Conv``. Print the expanded coefficients, evaluate :math:`P(r_k)` at
every root to confirm exact zeros, and compute :math:`P'(2)` to verify that
all roots are simple.

Exercise 14: Companion Matrix Eigenvalues and Roots (Guided)
------------------------------------------------------------

Compute all real and complex roots of a polynomial using SepalSolver's
root-finding routine and verify that the roots match the eigenvalues of the
polynomial's companion matrix.


.. math::

   P(x) = x^4 - 2x^3 + 3x^2 - 2x + 2



.. code-block:: csharp

   // Step 1: Define descending coefficients p = { 1, -2, 3, -2, 2 }.

   // Step 2: Call SepalSolver's polynomial root finder to extract all four complex roots.

   // Step 3: Verify that the complex roots occur in conjugate pairs (a + bi, a - bi).

   // Step 4: Substitute each complex root back into P(z) and verify that |P(z)| < 1e-13.


Exercise 15: Multiplicity and Ill-Conditioning of Repeated Roots
----------------------------------------------------------------

Expand :math:`P(x) = (x - 1)^6` using ``Conv``, then pass the expanded
coefficients into SepalSolver's root finder. Observe how small floating-point
perturbations split a root of multiplicity 6 into a small circle of complex
roots of radius :math:`\mathcal{O}(\epsilon_{\text{mach}}^{1/6}) \approx 10^{-2.5}`
around :math:`z = 1`.

Exercise 16: Wilkinson's Polynomial Perturbation Sensitivity (Guided)
---------------------------------------------------------------------

Explore numerical ill-conditioning in polynomial root finding by constructing
a degree-12 Wilkinson polynomial and perturbing a single coefficient.


.. math::

   W_{12}(x) = \prod_{k=1}^{12} (x - k)



.. code-block:: csharp

   // Step 1: Construct the exact descending coefficients of W_12(x) by multiplying
   //         linear factors (x - 1), (x - 2), ..., (x - 12) via Conv.

   // Step 2: Compute the roots of the unperturbed polynomial and record their maximum
   //         deviation from the integers 1, 2, ..., 12.

   // Step 3: Perturb the coefficient of x^11 (index 1) by adding 1e-7, recompute
   //         the roots, and print which roots become complex conjugate pairs.


Exercise 17: Cubic Equation of State (van der Waals) Molar Volume
-----------------------------------------------------------------

The van der Waals equation of state for a real gas at pressure :math:`P` and
temperature :math:`T` can be written in polynomial form in terms of molar
volume :math:`V`:


.. math::

   P V^3 - (P b + R T) V^2 + a V - a b = 0


For carbon dioxide (:math:`a = 3.592\text{ L}^2\cdot\text{atm/mol}^2`,
:math:`b = 0.04267\text{ L/mol}`, :math:`R = 0.08206\text{ L}\cdot\text{atm/(mol}\cdot\text{K)}`)
at :math:`T = 300\text{ K}` and :math:`P = 50\text{ atm}`, assemble the cubic
polynomial, compute its roots, and identify the physically valid liquid and
vapor molar volumes.

Exercise 18: Beam Deflection Profile via Polynomial Integration
---------------------------------------------------------------

A simply supported beam of length :math:`L = 4\text{ m}` carries a linearly
varying distributed load :math:`w(x) = w_0 \frac{x}{L}` with :math:`w_0 = 6000\text{ N/m}`
and flexural rigidity :math:`EI = 2.5 \times 10^6\text{ N}\cdot\text{m}^2`.
Using ``Polyint`` repeatedly from the load relation :math:`EI y^{(4)}(x) = -w(x)`
and enforcing boundary conditions :math:`y(0) = y(L) = 0` and
:math:`y''(0) = y''(L) = 0`, construct the exact degree-5 deflection polynomial
:math:`y(x)` and find the location and magnitude of maximum deflection via ``Polyder``
and root finding.

Exercise 19: Discrete Orthogonal Projection vs. Monomial Polyfit (Guided)
-------------------------------------------------------------------------

Compare monomial polynomial fitting against shifted coordinates
:math:`\hat{x} = \frac{x - \mu}{\sigma}` when fitting a degree-6 polynomial
to data sampled on a narrow interval far from the origin, :math:`x \in [1000, 1002]`.


.. code-block:: csharp

   // Step 1: Generate 30 points x on [1000.0, 1002.0] and evaluate a smooth target
   //         function y = sin(3.0 * (x - 1000.0)).

   // Step 2: Fit a degree-6 polynomial directly on raw x using Polyfit and measure
   //         the maximum residual error across the interval.

   // Step 3: Normalize x_hat = (x - mean(x)) / std(x), fit a degree-6 polynomial
   //         on x_hat, and compare the residual error against the uncentered fit.


Exercise 20: Rational Function Partial Fraction & Pole Analysis
---------------------------------------------------------------

Consider a control system transfer function given as a ratio of two polynomials:


.. math::

   H(s) = \frac{N(s)}{D(s)} = \frac{s^3 + 4s^2 + 5s + 2}{s^4 + 7s^3 + 17s^2 + 17s + 6}


Using SepalSolver's polynomial root finder and ``Deconv``, find all system zeros
(roots of :math:`N(s)`) and poles (roots of :math:`D(s)`), verify whether any
pole-zero cancellation occurs, and confirm system stability by checking that
every pole lies strictly in the open left-half complex plane (:math:`\text{Re}(s) < 0`).

Exercise 21: Fitting a Full Quadratic Surface (Guided)
------------------------------------------------------

To fit a full quadratic surface :math:`z = a + bx + cy + dxy + ex^2 + fy^2`
to scattered 2D data, your design matrix :math:`A` requires six basis columns:
:math:`[1,\; x,\; y,\; xy,\; x^2,\; y^2]`. Complete the feature vectors,
assemble :math:`A`, and solve for the six coefficients using least squares.


.. code-block:: csharp

   // Data points
   ColVec x = [0, 1, 2, 0, 1, 2], y = [0, 0, 0, 1, 1, 1], z = [1.1, 2.0, 3.9, 2.2, 3.1, 5.1];

   // Step 1: Compute the cross term (xy) and quadratic terms (x^2, y^2) element-wise using .Times(...)

   // Step 2: Assemble the 6-column design matrix A = Hcat(...) with columns [1, x, y, xy, x^2, y^2]

   // Step 3: Solve the linear least-squares system A * c = z for the coefficient vector c = [a, b, c, d, e, f]
   //         and print the fitted surface parameters.



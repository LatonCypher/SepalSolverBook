
Exercises: Inverse Problems
---------------------------

These 20 exercises test your mastery of diagnosing ill-posedness and the Discrete
Picard Condition via ``Svd`` and ``Cond``, stabilizing linear inverse problems
with Truncated SVD (TSVD), Tikhonov regularization (``L = I``, ``D1``, ``D2``),
L-curve and Morozov discrepancy parameter selection, edge-preserving Total
Variation (TV) and :math:`L_1` sparsity inversion, nonlinear parameter
estimation and differential-equation history matching via ``Lsqcurvefit``,
``Fmincon``, ``Ode45``, ``Ode43s``, and ``Pdepe``, and posterior uncertainty
and resolution matrix analysis covered in this chapter.

Exercise 1: Condition Number Explosion and Naive Inversion Failure (Guided)
---------------------------------------------------------------------------

Construct the square Hilbert matrix :math:`H_{ij} = \frac{1}{i + j + 1}` of
order :math:`n = 12` and observe how a tiny measurement perturbation destroys
a direct unregularized linear solve :math:`H x = b_{\text{obs}}`.


.. code-block:: csharp

   // Step 1: Assemble the 12 x 12 Hilbert matrix H and define true solution xTrue = Ones(12).

   // Step 2: Compute exact data bExact = H * xTrue, then add small Gaussian noise
   //         ColVec noise = Randn(12); ColVec bNoisy = bExact + 1e-6 * noise;

   // Step 3: Print Cond(H) and compare the relative error ||Mldivide(H, bNoisy) - xTrue|| / ||xTrue||
   //         against the relative error on noise-free data.


Exercise 2: Discrete Picard Condition and Noise Floor Identification
--------------------------------------------------------------------

Build a :math:`50 \times 50` discrete 1D backward heat-conduction operator
:math:`A_{ij} = \frac{1}{\sqrt{4\pi T}} \exp\left(-\frac{(x_i - x_j)^2}{4T}\right) \Delta x`
on :math:`x \in [0, 1]` at diffusion time :math:`T = 0.02`. Apply :math:`A` to a
smooth bimodal source :math:`x_{\text{true}}(x)` and add white noise of standard
deviation :math:`\sigma = 10^{-3}`. Compute ``var (U, S, V) = Svd(A)``, plot
:math:`\sigma_i`, :math:`|u_i^T b_{\text{obs}}|`, and :math:`|u_i^T b_{\text{obs}}|.Div(sigma)`
using ``SemiLogy`` and ``Legend([...])``, and identify the exact singular index
:math:`k^*` where noise begins to dominate.

Exercise 3: Truncated Singular Value Decomposition (TSVD) Sweep (Guided)
------------------------------------------------------------------------

Stabilize the noisy 1D Gaussian deconvolution problem by truncating the SVD
expansion at rank :math:`k \in \{1, 2, \dots, 30\}`:


.. math::

   x_k = \sum_{i=1}^{k} \frac{u_i^T b_{\text{obs}}}{\sigma_i} v_i



.. code-block:: csharp

   // Step 1: Construct a 40 x 40 Gaussian blur matrix A (width s = 0.07) on [0, 1],
   //         xTrue = Sin(pi * x) + 0.5 * Sin(2 * pi * x), and bNoisy = A * xTrue + 0.01 * Randn(40).

   // Step 2: Compute var (U, S, V) = Svd(A) and loop over truncation rank k = 1..30,
   //         recording the relative error ||x_k - xTrue||_2 / ||xTrue||_2 at each k.

   // Step 3: Plot relative error vs. k using SemiLogy, identify the optimal truncation
   //         rank k_opt, and plot x_{k_opt} against xTrue using Plot and Legend(["True", "TSVD"]).


Exercise 4: Comparing Zeroth-, First-, and Second-Order Tikhonov Operators
--------------------------------------------------------------------------

Solve the noisy Fredholm deconvolution problem from Exercise 3 using three
different Tikhonov penalty matrices :math:`L \in \{I, D_1, D_2\}` via stacked
linear least squares :math:`\begin{bmatrix} A \\ \lambda L \end{bmatrix} x \approx \begin{bmatrix} b_{\text{obs}} \\ 0 \end{bmatrix}`
with :math:`\lambda = 0.04` (assembled via ``Vcat`` and solved with ``Mldivide``).
Plot all three reconstructions alongside :math:`x_{\text{true}}` using ``Plot``
and ``Legend([...])``, and explain why :math:`L = I` introduces amplitude
shrinkage bias while :math:`L = D_2` preserves smooth peaks without boundary artifacts.

Exercise 5: Regularization Parameter Selection via Morozov's Discrepancy Principle (Guided)
-------------------------------------------------------------------------------------------

When the noise level :math:`\delta = \|\eta\|_2` is known (or estimated from
measurement replicates), Morozov's discrepancy principle selects :math:`\lambda > 0`
such that :math:`\phi(\lambda) = \|A x_\lambda - b_{\text{obs}}\|_2 - \tau \delta = 0`
with safety factor :math:`\tau = 1.05`.


.. code-block:: csharp

   // Step 1: Generate noisy data ColVec noise = Randn(50); ColVec bNoisy = A * xTrue + 0.02 * noise;
   //         where delta = (0.02 * noise).Norm() on a 50 x 50 1D blurring problem.

   // Step 2: Write a scalar residual function phi(logLam) that solves the stacked
   //         second-order Tikhonov system for lam = Exp(logLam) using Vcat and Mldivide,
   //         returning (A * xLam - bNoisy).Norm() - 1.05 * delta.

   // Step 3: Use Fzero to find the optimal regularization parameter lam* and compare
   //         the resulting reconstruction error against the L-curve corner estimate.


Exercise 6: L-Curve Corner Detection via Discrete Curvature
-----------------------------------------------------------

Evaluate :math:`\xi(\lambda) = \ln \|A x_\lambda - b_{\text{obs}}\|_2` and
:math:`\eta(\lambda) = \ln \|D_2 x_\lambda\|_2` across 40 logarithmically spaced
parameters :math:`\lambda \in [10^{-6}, 10^1]` generated via ``Logspace(-6, 1, 40)``.
Approximate the signed curvature :math:`\kappa(\lambda)` of the parametric L-curve
:math:`(\xi(\lambda), \eta(\lambda))` using finite differences, locate the
maximum curvature corner :math:`\lambda^*`, and highlight the corner point on a
``LogLog`` plot.

Exercise 7: Edge-Preserving Total Variation (TV) vs. Tikhonov on Step Profiles (Guided)
---------------------------------------------------------------------------------------

Compare quadratic smoothness regularization (:math:`\|D_1 x\|_2^2`) against
edge-preserving Total Variation regularization (:math:`\sum \sqrt{(D_1 x)_i^2 + \beta^2}`)
solved via Iteratively Reweighted Least Squares (IRLS) on a piecewise-constant
block profile.


.. code-block:: csharp

   // Step 1: Create an 80-point step-function signal xTrue with jumps at x = 0.25 and x = 0.65,
   //         blur it with a Gaussian kernel A, and add 1% Gaussian noise.

   // Step 2: Compute a standard first-order Tikhonov solution xL2 using Vcat and Mldivide.

   // Step 3: Run 20 iterations of IRLS with beta = 1e-5, updating weights via
   //         ColVec w = Ones(79).Div(Sqrt((D1 * xTV).Pow(2) + beta * beta)), to compute xTV.

   // Step 4: Plot xTrue, xL2, and xTV together using Plot and Legend(["True", "Tikhonov", "TV"]),
   //         demonstrating how xTV eliminates Gibbs ringing and edge smearing.


Exercise 8: Sparse Seismic Reflectivity Spike Deconvolution (L₁ / IRLS)
-----------------------------------------------------------------------

A synthetic seismic trace :math:`s(t) = (w * r)(t) + \eta(t)` is generated by
convolving a sparse reflectivity series :math:`r \in \mathbb{R}^{100}` (having
only 5 nonzero spike reflectors) with a Ricker wavelet convolution matrix :math:`W`.
Reconstruct the sparse reflectivity spikes using :math:`L_1` regularization
(:math:`\frac{1}{2}\|W r - s\|_2^2 + \lambda \|r\|_1`) via IRLS (with diagonal
weights ``Ones(100).Div(Sqrt(r.Pow(2) + beta * beta))``), and compare spike
localization against damped least squares (:math:`L_2`).

Exercise 9: Gravity Anomaly Inversion for Subsurface Density Contrast (Guided)
------------------------------------------------------------------------------

Surface gravimeters measure vertical gravitational acceleration :math:`g_z(x_i)`
along :math:`m = 30` surface stations above a buried horizontal prism layer
divided into :math:`n = 40` cells at depth :math:`z_0 = 15\text{ m}`:


.. math::

   g_z(x_i) = 2 G \Delta z \sum_{j=1}^{n} \frac{z_0}{(x_i - \xi_j)^2 + z_0^2} \rho_j



.. code-block:: csharp

   // Step 1: Assemble the 30 x 40 underdetermined gravity sensitivity matrix A (setting
   //         2 * G * dz = 1 in normalized units) over x in [-50, 50] m.

   // Step 2: Define a true density contrast anomaly rhoTrue with two localized ore bodies
   //         (0 <= rho_j <= 2.5 g/cm^3) and generate noisy gravity readings gObs.

   // Step 3: Solve the box-constrained, smoothness-regularized inverse problem
   //         min 0.5*||A*rho - gObs||^2 + 0.5*lam^2*||D1*rho||^2 subject to 0 <= rho <= 2.5
   //         using Fmincon(..., lb: Zeros(40), ub: Repmat(2.5, 40)), and plot Output.x.


Exercise 10: Cross-Well Acoustic Tomography with Smoothness Penalty
-------------------------------------------------------------------

A :math:`5 \times 5` subsurface grid (25 slowness cells :math:`s_j = 1 / v_j`)
is illuminated by 45 straight seismic rays connecting borehole transmitters and
receivers, yielding travel times :math:`t = L s + \eta`. Assemble a 2D discrete
gradient operator :math:`D_{\text{2D}}` penalizing horizontal and vertical
differences between adjacent grid cells, invert for slowness :math:`s` subject
to ``lb: Repmat(2.0e-4, 25)`` and ``ub: Repmat(1.0e-3, 25)`` via ``Fmincon``,
and plot the reconstructed :math:`5 \times 5` velocity map.

Exercise 11: Nonlinear Exponential Mixture Inversion with Prior Regularization (Guided)
---------------------------------------------------------------------------------------

Recover the amplitudes and decay rates of a two-component relaxation signal
:math:`y(t) = A_1 e^{-\lambda_1 t} + A_2 e^{-\lambda_2 t}` from noisy data when
closely spaced decay rates cause severe ill-conditioning, stabilizing the fit
with a Gaussian prior penalty inside ``Lsqcurvefit``.


.. code-block:: csharp

   // Step 1: Generate 50 noisy observations on t in [0, 6] from true parameters
   //         mTrue = [3.0, 1.4, 2.0, 0.9] with ColVec noise = Randn(50); yObs = yExact + 0.05 * noise.

   // Step 2: Build an augmented model delegate returning Vcat(yPred, alpha * (m - mPrior))
   //         with prior mPrior = [2.5, 1.2, 2.5, 0.8] and weight alpha = 0.15.

   // Step 3: Call var Output = Lsqcurvefit(augModel, [2.0, 1.0, 2.0, 1.0], t, Vcat(yObs, Zeros(4)),
   //         lb: [0.0, 0.05, 0.0, 0.05], ub: [10.0, 5.0, 10.0, 5.0]), extract mEst = Output.x,
   //         and compare parameter stability with and without the prior penalty.


Exercise 12: Parameter Collinearity and Sensitivity Jacobian SVD
----------------------------------------------------------------

Consider the Arrhenius chemical rate law :math:`k(T) = A \exp\left(-\frac{E_a}{R T}\right)`
measured over a narrow temperature range :math:`T \in [300, 330]\text{ K}`.
Compute the :math:`m \times 2` Jacobian matrix :math:`J` of :math:`k(T)` with
respect to :math:`(A, E_a)`, evaluate ``Cond(J)``, and demonstrate how centering
temperature around the harmonic mean :math:`\frac{1}{T} - \frac{1}{T_{\text{ref}}}`
drastically reduces ``Cond(J)`` and accelerates ``Lsqcurvefit`` convergence.

Exercise 13: ODE Parameter Identification — SIR Epidemic Calibration (Guided)
-----------------------------------------------------------------------------

Infer the unknown transmission rate :math:`\beta` and recovery rate :math:`\gamma`
of an SIR epidemic model from noisy daily active-case counts :math:`I_{\text{obs}}(t_k)`
by embedding ``Ode45`` and ``Deval`` inside ``Lsqcurvefit``.


.. code-block:: csharp

   // Step 1: Define total population N = 5000 and initial state double[] y0 = [4980.0, 20.0, 0.0].

   // Step 2: Write a forward simulator delegate forwardI(theta, tDays) that integrates
   //         the SIR ODEs on [0.0, tDays.Max()] with Ode45 and uses Deval(sol, tDays)
   //         to extract active infections I(tDays).

   // Step 3: Generate synthetic noisy case counts at 15 measurement days using
   //         betaTrue = 0.42, gammaTrue = 0.14, recover [beta, gamma] via
   //         var Output = Lsqcurvefit(forwardI, [0.2, 0.2], tDays, iObs, lb: [0.01, 0.01], ub: [2.0, 2.0]),
   //         and plot the calibrated infection curve using Plot and Legend.


Exercise 14: Initial-State Reconstruction in a Chaotic Lorenz System
--------------------------------------------------------------------

Suppose a Lorenz system (:math:`\sigma = 10, \rho = 28, \beta = 8/3`) starts
from an unknown initial state :math:`\mathbf{u}_0 = [x_0, y_0, z_0]^T`, and
only the first coordinate :math:`x(t_k)` is recorded at 25 timestamps over a
short assimilation window :math:`t \in [0, 2.0]`. Couple ``Ode67`` and ``Deval``
with ``Lsqcurvefit`` to reconstruct the full 3D initial state :math:`\mathbf{u}_0`
from noisy observations of :math:`x(t)` alone.

Exercise 15: PDE Inverse Problem — Thermal Conductivity Identification via Pdepe (Guided)
-----------------------------------------------------------------------------------------

Recover an unknown uniform thermal diffusivity :math:`\alpha` and convective
heat-transfer coefficient :math:`h` in a 1D cooling rod (:math:`x \in [0, 1]`)
from transient interior temperature measurements recorded at :math:`x = 0.5`.


.. code-block:: csharp

   // Step 1: Set up a 31-node spatial mesh xMesh on [0, 1] and initial temperature
   //         u(x, 0) = 100.0, with insulated left boundary (x = 0) and convective
   //         right boundary -alpha * u_x(1, t) = h * (u(1, t) - 20.0).

   // Step 2: Wrap var (_, U) = Pdepe(...) inside a delegate forwardMidpoint(p, tSample)
   //         where p = [alpha, h], returning U[.., 15] (the midpoint node x = 0.5).

   // Step 3: Generate noisy sensor readings at 12 timestamps in [0.05, 1.5] using
   //         alphaTrue = 0.35, hTrue = 2.4, invert for [alpha, h] via Lsqcurvefit
   //         with lb: [0.01, 0.0], ub: [5.0, 20.0], and extract Output.x.


Exercise 16: Boundary Heat-Flux Reconstruction in 1D Heat Conduction
--------------------------------------------------------------------

A 1D slab (:math:`x \in [0, 1]`, :math:`\alpha = 0.1`) starts at :math:`u(x, 0) = 0`
with :math:`u(1, t) = 0`, while an unknown time-varying heat flux
:math:`q(t) = -k \frac{\partial u}{\partial x}(0, t)` is applied at :math:`x = 0`.
Parameterize :math:`q(t)` at 8 evenly spaced time knots over :math:`t \in [0, 2]`,
generate noisy interior temperature readings at :math:`x = 0.15`, and reconstruct
:math:`q(t)` using ``var (_, U) = Pdepe(...)`` coupled with Tikhonov-regularized
``Lsqcurvefit``.

Exercise 17: Posterior Covariance and 95% Confidence Intervals (Guided)
-----------------------------------------------------------------------

Compute the linearized posterior covariance matrix, marginal parameter standard
errors, and :math:`95\%` confidence intervals for a nonlinear regression estimate
:math:`\hat{\theta}`.


.. code-block:: csharp

   // Step 1: Fit a 3-parameter Hill curve y(x) = p0 * x.Pow(p2).Div(Pow(p1, p2) + x.Pow(p2))
   //         to 25 noisy measurements using Lsqcurvefit and extract thetaHat = Output.x.

   // Step 2: Approximate the sensitivity Jacobian J (25 x 3) at thetaHat via central
   //         finite differences and compute residual variance sigma2 = (rNorm * rNorm) / (25 - 3).

   // Step 3: Compute Cov = sigma2 * Inv(J.T * J), extract stdErr = Sqrt(Diag(Cov)),
   //         and print each parameter alongside its +/- 1.96 * stdErr 95% interval.


Exercise 18: Model Resolution Matrix and Spatial Smearing Analysis
------------------------------------------------------------------

For the :math:`50 \times 50` 1D Gaussian blurring matrix :math:`A` and second-order
Tikhonov operator :math:`D_2`, compute the model resolution matrix
:math:`R = \text{Mldivide}(A^T A + \lambda^2 D_2^T D_2, A^T A)` for three regularization
levels :math:`\lambda \in \{10^{-3}, 5 \times 10^{-2}, 5 \times 10^{-1}\}`.
Plot the diagonal entries ``Diag(R)`` and row 25 averaging kernels ``R[25, ..].T``
for all three :math:`\lambda` values using ``Plot`` and ``Legend([...])``, and
compute the effective degrees of freedom ``Trace(R)`` in each case.

Exercise 19: Transient Well-Test Rate Deconvolution via Total Variation IRLS (Guided)
-------------------------------------------------------------------------------------

Recover a piecewise-constant multi-rate production schedule :math:`q(t)` from
noisy downhole pressure drawdown measurements :math:`\Delta p(t)` governed by
Duhamel's convolution integral.


.. code-block:: csharp

   // Step 1: Build the 60 x 60 lower-triangular Toeplitz convolution matrix G from the
   //         radial unit-rate pressure response g(t) = 12.0 * Log(1.0 + 5.0 * t).

   // Step 2: Create a true 3-step rate schedule qTrue (150 -> 300 -> 50) and add
   //         Gaussian gauge noise: ColVec noise = Randn(60); ColVec dpObs = G * qTrue + 1.2 * noise;

   // Step 3: Initialize qEst = Repmat(150.0, 60) and compare second-order Tikhonov (D2)
   //         against Total Variation IRLS (D1 with Charbonnier smoothing beta = 1e-3),
   //         plotting qTrue, qTikhonov, and qTV together using Plot and Legend.


Exercise 20: End-to-End Reservoir Permeability History Matching
---------------------------------------------------------------

A 1D horizontal oil reservoir (:math:`x \in [0, 500]\text{ m}`) is divided into
4 geological zones with unknown permeabilities :math:`\mathbf{k} = [k_1, k_2, k_3, k_4]^T`
(in mD). Single-phase slightly compressible flow obeys the 1D diffusivity PDE
:math:`\phi \mu c_t \frac{\partial p}{\partial t} = \frac{\partial}{\partial x}\left(k(x) \frac{\partial p}{\partial x}\right)`
with initial pressure :math:`p(x, 0) = 300\text{ bar}`, constant bottomhole
pressure at :math:`x = 0`, and no-flow boundary at :math:`x = 500\text{ m}`.

Your workflow must:

1. Implement the forward simulator using ``var (_, U) = Pdepe(...)`` returning
concatenated transient pressures at two observation wells (:math:`x = 125\text{ m}`
and :math:`x = 375\text{ m}`) over 10 days via ``Vcat``.

2. Invert for the 4 zone permeabilities from noisy well-gauge data using
``Lsqcurvefit`` with ``lb: Repmat(5.0, 4)``, ``ub: Repmat(500.0, 4)``,
and an augmented prior penalty around ``Repmat(100.0, 4)``.

3. Compute the :math:`95\%` posterior confidence intervals for all four recovered
permeabilities and plot the matched pressure histories against field observations
using ``Plot`` and ``Legend([...])``.


Exercises: Inverse Problems
---------------------------

These 20 exercises test your mastery of diagnosing ill-posedness and the Discrete
Picard Condition via ``Svd`` and ``Cond``, stabilizing linear inverse problems
with Truncated SVD (TSVD), Tikhonov regularization (``L = I``, ``D1``, ``D2``),
L-curve and Morozov discrepancy parameter selection, edge-preserving Total
Variation (TV) and :math:`L_1` sparsity inversion, nonlinear parameter
estimation and differential-equation history matching via ``Lsqcurvefit``,
``Fmincon``, ``Ode45``, ``Ode43s``, and ``Pdepe``, and posterior uncertainty
and resolution matrix analysis covered in this chapter.

Exercise 1: Condition Number Explosion and Naive Inversion Failure (Guided)
---------------------------------------------------------------------------

Construct the square Hilbert matrix :math:`H_{ij} = \frac{1}{i + j + 1}` of
order :math:`n = 12` and observe how a tiny measurement perturbation destroys
a direct unregularized linear solve :math:`H x = b_{\text{obs}}`.


.. code-block:: csharp

   // Step 1: Assemble the 12 x 12 Hilbert matrix H and define true solution xTrue = Ones(12).

   // Step 2: Compute exact data bExact = H * xTrue, then add small Gaussian noise
   //         ColVec noise = Randn(12); ColVec bNoisy = bExact + 1e-6 * noise;

   // Step 3: Print Cond(H) and compare the relative error ||Mldivide(H, bNoisy) - xTrue|| / ||xTrue||
   //         against the relative error on noise-free data.


Exercise 2: Discrete Picard Condition and Noise Floor Identification
--------------------------------------------------------------------

Build a :math:`50 \times 50` discrete 1D backward heat-conduction operator
:math:`A_{ij} = \frac{1}{\sqrt{4\pi T}} \exp\left(-\frac{(x_i - x_j)^2}{4T}\right) \Delta x`
on :math:`x \in [0, 1]` at diffusion time :math:`T = 0.02`. Apply :math:`A` to a
smooth bimodal source :math:`x_{\text{true}}(x)` and add white noise of standard
deviation :math:`\sigma = 10^{-3}`. Compute ``var (U, S, V) = Svd(A)``, plot
:math:`\sigma_i`, :math:`|u_i^T b_{\text{obs}}|`, and :math:`|u_i^T b_{\text{obs}}|.Div(sigma)`
using ``SemiLogy`` and ``Legend([...])``, and identify the exact singular index
:math:`k^*` where noise begins to dominate.

Exercise 3: Truncated Singular Value Decomposition (TSVD) Sweep (Guided)
------------------------------------------------------------------------

Stabilize the noisy 1D Gaussian deconvolution problem by truncating the SVD
expansion at rank :math:`k \in \{1, 2, \dots, 30\}`:


.. math::

   x_k = \sum_{i=1}^{k} \frac{u_i^T b_{\text{obs}}}{\sigma_i} v_i



.. code-block:: csharp

   // Step 1: Construct a 40 x 40 Gaussian blur matrix A (width s = 0.07) on [0, 1],
   //         xTrue = Sin(pi * x) + 0.5 * Sin(2 * pi * x), and bNoisy = A * xTrue + 0.01 * Randn(40).

   // Step 2: Compute var (U, S, V) = Svd(A) and loop over truncation rank k = 1..30,
   //         recording the relative error ||x_k - xTrue||_2 / ||xTrue||_2 at each k.

   // Step 3: Plot relative error vs. k using SemiLogy, identify the optimal truncation
   //         rank k_opt, and plot x_{k_opt} against xTrue using Plot and Legend(["True", "TSVD"]).


Exercise 4: Comparing Zeroth-, First-, and Second-Order Tikhonov Operators
--------------------------------------------------------------------------

Solve the noisy Fredholm deconvolution problem from Exercise 3 using three
different Tikhonov penalty matrices :math:`L \in \{I, D_1, D_2\}` via stacked
linear least squares :math:`\begin{bmatrix} A \\ \lambda L \end{bmatrix} x \approx \begin{bmatrix} b_{\text{obs}} \\ 0 \end{bmatrix}`
with :math:`\lambda = 0.04` (assembled via ``Vcat`` and solved with ``Mldivide``).
Plot all three reconstructions alongside :math:`x_{\text{true}}` using ``Plot``
and ``Legend([...])``, and explain why :math:`L = I` introduces amplitude
shrinkage bias while :math:`L = D_2` preserves smooth peaks without boundary artifacts.

Exercise 5: Regularization Parameter Selection via Morozov's Discrepancy Principle (Guided)
-------------------------------------------------------------------------------------------

When the noise level :math:`\delta = \|\eta\|_2` is known (or estimated from
measurement replicates), Morozov's discrepancy principle selects :math:`\lambda > 0`
such that :math:`\phi(\lambda) = \|A x_\lambda - b_{\text{obs}}\|_2 - \tau \delta = 0`
with safety factor :math:`\tau = 1.05`.


.. code-block:: csharp

   // Step 1: Generate noisy data ColVec noise = Randn(50); ColVec bNoisy = A * xTrue + 0.02 * noise;
   //         where delta = (0.02 * noise).Norm() on a 50 x 50 1D blurring problem.

   // Step 2: Write a scalar residual function phi(logLam) that solves the stacked
   //         second-order Tikhonov system for lam = Exp(logLam) using Vcat and Mldivide,
   //         returning (A * xLam - bNoisy).Norm() - 1.05 * delta.

   // Step 3: Use Fzero to find the optimal regularization parameter lam* and compare
   //         the resulting reconstruction error against the L-curve corner estimate.


Exercise 6: L-Curve Corner Detection via Discrete Curvature
-----------------------------------------------------------

Evaluate :math:`\xi(\lambda) = \ln \|A x_\lambda - b_{\text{obs}}\|_2` and
:math:`\eta(\lambda) = \ln \|D_2 x_\lambda\|_2` across 40 logarithmically spaced
parameters :math:`\lambda \in [10^{-6}, 10^1]` generated via ``Logspace(-6, 1, 40)``.
Approximate the signed curvature :math:`\kappa(\lambda)` of the parametric L-curve
:math:`(\xi(\lambda), \eta(\lambda))` using finite differences, locate the
maximum curvature corner :math:`\lambda^*`, and highlight the corner point on a
``LogLog`` plot.

Exercise 7: Edge-Preserving Total Variation (TV) vs. Tikhonov on Step Profiles (Guided)
---------------------------------------------------------------------------------------

Compare quadratic smoothness regularization (:math:`\|D_1 x\|_2^2`) against
edge-preserving Total Variation regularization (:math:`\sum \sqrt{(D_1 x)_i^2 + \beta^2}`)
solved via Iteratively Reweighted Least Squares (IRLS) on a piecewise-constant
block profile.


.. code-block:: csharp

   // Step 1: Create an 80-point step-function signal xTrue with jumps at x = 0.25 and x = 0.65,
   //         blur it with a Gaussian kernel A, and add 1% Gaussian noise.

   // Step 2: Compute a standard first-order Tikhonov solution xL2 using Vcat and Mldivide.

   // Step 3: Run 20 iterations of IRLS with beta = 1e-5, updating weights via
   //         ColVec w = Ones(79).Div(Sqrt((D1 * xTV).Pow(2) + beta * beta)), to compute xTV.

   // Step 4: Plot xTrue, xL2, and xTV together using Plot and Legend(["True", "Tikhonov", "TV"]),
   //         demonstrating how xTV eliminates Gibbs ringing and edge smearing.


Exercise 8: Sparse Seismic Reflectivity Spike Deconvolution (L₁ / IRLS)
-----------------------------------------------------------------------

A synthetic seismic trace :math:`s(t) = (w * r)(t) + \eta(t)` is generated by
convolving a sparse reflectivity series :math:`r \in \mathbb{R}^{100}` (having
only 5 nonzero spike reflectors) with a Ricker wavelet convolution matrix :math:`W`.
Reconstruct the sparse reflectivity spikes using :math:`L_1` regularization
(:math:`\frac{1}{2}\|W r - s\|_2^2 + \lambda \|r\|_1`) via IRLS (with diagonal
weights ``Ones(100).Div(Sqrt(r.Pow(2) + beta * beta))``), and compare spike
localization against damped least squares (:math:`L_2`).

Exercise 9: Gravity Anomaly Inversion for Subsurface Density Contrast (Guided)
------------------------------------------------------------------------------

Surface gravimeters measure vertical gravitational acceleration :math:`g_z(x_i)`
along :math:`m = 30` surface stations above a buried horizontal prism layer
divided into :math:`n = 40` cells at depth :math:`z_0 = 15\text{ m}`:


.. math::

   g_z(x_i) = 2 G \Delta z \sum_{j=1}^{n} \frac{z_0}{(x_i - \xi_j)^2 + z_0^2} \rho_j



.. code-block:: csharp

   // Step 1: Assemble the 30 x 40 underdetermined gravity sensitivity matrix A (setting
   //         2 * G * dz = 1 in normalized units) over x in [-50, 50] m.

   // Step 2: Define a true density contrast anomaly rhoTrue with two localized ore bodies
   //         (0 <= rho_j <= 2.5 g/cm^3) and generate noisy gravity readings gObs.

   // Step 3: Solve the box-constrained, smoothness-regularized inverse problem
   //         min 0.5*||A*rho - gObs||^2 + 0.5*lam^2*||D1*rho||^2 subject to 0 <= rho <= 2.5
   //         using Fmincon(..., lb: Zeros(40), ub: Repmat(2.5, 40)), and plot Output.x.


Exercise 10: Cross-Well Acoustic Tomography with Smoothness Penalty
-------------------------------------------------------------------

A :math:`5 \times 5` subsurface grid (25 slowness cells :math:`s_j = 1 / v_j`)
is illuminated by 45 straight seismic rays connecting borehole transmitters and
receivers, yielding travel times :math:`t = L s + \eta`. Assemble a 2D discrete
gradient operator :math:`D_{\text{2D}}` penalizing horizontal and vertical
differences between adjacent grid cells, invert for slowness :math:`s` subject
to ``lb: Repmat(2.0e-4, 25)`` and ``ub: Repmat(1.0e-3, 25)`` via ``Fmincon``,
and plot the reconstructed :math:`5 \times 5` velocity map.

Exercise 11: Nonlinear Exponential Mixture Inversion with Prior Regularization (Guided)
---------------------------------------------------------------------------------------

Recover the amplitudes and decay rates of a two-component relaxation signal
:math:`y(t) = A_1 e^{-\lambda_1 t} + A_2 e^{-\lambda_2 t}` from noisy data when
closely spaced decay rates cause severe ill-conditioning, stabilizing the fit
with a Gaussian prior penalty inside ``Lsqcurvefit``.


.. code-block:: csharp

   // Step 1: Generate 50 noisy observations on t in [0, 6] from true parameters
   //         mTrue = [3.0, 1.4, 2.0, 0.9] with ColVec noise = Randn(50); yObs = yExact + 0.05 * noise.

   // Step 2: Build an augmented model delegate returning Vcat(yPred, alpha * (m - mPrior))
   //         with prior mPrior = [2.5, 1.2, 2.5, 0.8] and weight alpha = 0.15.

   // Step 3: Call var Output = Lsqcurvefit(augModel, [2.0, 1.0, 2.0, 1.0], t, Vcat(yObs, Zeros(4)),
   //         lb: [0.0, 0.05, 0.0, 0.05], ub: [10.0, 5.0, 10.0, 5.0]), extract mEst = Output.x,
   //         and compare parameter stability with and without the prior penalty.


Exercise 12: Parameter Collinearity and Sensitivity Jacobian SVD
----------------------------------------------------------------

Consider the Arrhenius chemical rate law :math:`k(T) = A \exp\left(-\frac{E_a}{R T}\right)`
measured over a narrow temperature range :math:`T \in [300, 330]\text{ K}`.
Compute the :math:`m \times 2` Jacobian matrix :math:`J` of :math:`k(T)` with
respect to :math:`(A, E_a)`, evaluate ``Cond(J)``, and demonstrate how centering
temperature around the harmonic mean :math:`\frac{1}{T} - \frac{1}{T_{\text{ref}}}`
drastically reduces ``Cond(J)`` and accelerates ``Lsqcurvefit`` convergence.

Exercise 13: ODE Parameter Identification — SIR Epidemic Calibration (Guided)
-----------------------------------------------------------------------------

Infer the unknown transmission rate :math:`\beta` and recovery rate :math:`\gamma`
of an SIR epidemic model from noisy daily active-case counts :math:`I_{\text{obs}}(t_k)`
by embedding ``Ode45`` and ``Deval`` inside ``Lsqcurvefit``.


.. code-block:: csharp

   // Step 1: Define total population N = 5000 and initial state double[] y0 = [4980.0, 20.0, 0.0].

   // Step 2: Write a forward simulator delegate forwardI(theta, tDays) that integrates
   //         the SIR ODEs on [0.0, tDays.Max()] with Ode45 and uses Deval(sol, tDays)
   //         to extract active infections I(tDays).

   // Step 3: Generate synthetic noisy case counts at 15 measurement days using
   //         betaTrue = 0.42, gammaTrue = 0.14, recover [beta, gamma] via
   //         var Output = Lsqcurvefit(forwardI, [0.2, 0.2], tDays, iObs, lb: [0.01, 0.01], ub: [2.0, 2.0]),
   //         and plot the calibrated infection curve using Plot and Legend.


Exercise 14: Initial-State Reconstruction in a Chaotic Lorenz System
--------------------------------------------------------------------

Suppose a Lorenz system (:math:`\sigma = 10, \rho = 28, \beta = 8/3`) starts
from an unknown initial state :math:`\mathbf{u}_0 = [x_0, y_0, z_0]^T`, and
only the first coordinate :math:`x(t_k)` is recorded at 25 timestamps over a
short assimilation window :math:`t \in [0, 2.0]`. Couple ``Ode67`` and ``Deval``
with ``Lsqcurvefit`` to reconstruct the full 3D initial state :math:`\mathbf{u}_0`
from noisy observations of :math:`x(t)` alone.

Exercise 15: PDE Inverse Problem — Thermal Conductivity Identification via Pdepe (Guided)
-----------------------------------------------------------------------------------------

Recover an unknown uniform thermal diffusivity :math:`\alpha` and convective
heat-transfer coefficient :math:`h` in a 1D cooling rod (:math:`x \in [0, 1]`)
from transient interior temperature measurements recorded at :math:`x = 0.5`.


.. code-block:: csharp

   // Step 1: Set up a 31-node spatial mesh xMesh on [0, 1] and initial temperature
   //         u(x, 0) = 100.0, with insulated left boundary (x = 0) and convective
   //         right boundary -alpha * u_x(1, t) = h * (u(1, t) - 20.0).

   // Step 2: Wrap var (_, U) = Pdepe(...) inside a delegate forwardMidpoint(p, tSample)
   //         where p = [alpha, h], returning U[.., 15] (the midpoint node x = 0.5).

   // Step 3: Generate noisy sensor readings at 12 timestamps in [0.05, 1.5] using
   //         alphaTrue = 0.35, hTrue = 2.4, invert for [alpha, h] via Lsqcurvefit
   //         with lb: [0.01, 0.0], ub: [5.0, 20.0], and extract Output.x.


Exercise 16: Boundary Heat-Flux Reconstruction in 1D Heat Conduction
--------------------------------------------------------------------

A 1D slab (:math:`x \in [0, 1]`, :math:`\alpha = 0.1`) starts at :math:`u(x, 0) = 0`
with :math:`u(1, t) = 0`, while an unknown time-varying heat flux
:math:`q(t) = -k \frac{\partial u}{\partial x}(0, t)` is applied at :math:`x = 0`.
Parameterize :math:`q(t)` at 8 evenly spaced time knots over :math:`t \in [0, 2]`,
generate noisy interior temperature readings at :math:`x = 0.15`, and reconstruct
:math:`q(t)` using ``var (_, U) = Pdepe(...)`` coupled with Tikhonov-regularized
``Lsqcurvefit``.

Exercise 17: Posterior Covariance and 95% Confidence Intervals (Guided)
-----------------------------------------------------------------------

Compute the linearized posterior covariance matrix, marginal parameter standard
errors, and :math:`95\%` confidence intervals for a nonlinear regression estimate
:math:`\hat{\theta}`.


.. code-block:: csharp

   // Step 1: Fit a 3-parameter Hill curve y(x) = p0 * x.Pow(p2).Div(Pow(p1, p2) + x.Pow(p2))
   //         to 25 noisy measurements using Lsqcurvefit and extract thetaHat = Output.x.

   // Step 2: Approximate the sensitivity Jacobian J (25 x 3) at thetaHat via central
   //         finite differences and compute residual variance sigma2 = (rNorm * rNorm) / (25 - 3).

   // Step 3: Compute Cov = sigma2 * Inv(J.T * J), extract stdErr = Sqrt(Diag(Cov)),
   //         and print each parameter alongside its +/- 1.96 * stdErr 95% interval.


Exercise 18: Model Resolution Matrix and Spatial Smearing Analysis
------------------------------------------------------------------

For the :math:`50 \times 50` 1D Gaussian blurring matrix :math:`A` and second-order
Tikhonov operator :math:`D_2`, compute the model resolution matrix
:math:`R = \text{Mldivide}(A^T A + \lambda^2 D_2^T D_2, A^T A)` for three regularization
levels :math:`\lambda \in \{10^{-3}, 5 \times 10^{-2}, 5 \times 10^{-1}\}`.
Plot the diagonal entries ``Diag(R)`` and row 25 averaging kernels ``R[25, ..].T``
for all three :math:`\lambda` values using ``Plot`` and ``Legend([...])``, and
compute the effective degrees of freedom ``Trace(R)`` in each case.

Exercise 19: Transient Well-Test Rate Deconvolution via Total Variation IRLS (Guided)
-------------------------------------------------------------------------------------

Recover a piecewise-constant multi-rate production schedule :math:`q(t)` from
noisy downhole pressure drawdown measurements :math:`\Delta p(t)` governed by
Duhamel's convolution integral.


.. code-block:: csharp

   // Step 1: Build the 60 x 60 lower-triangular Toeplitz convolution matrix G from the
   //         radial unit-rate pressure response g(t) = 12.0 * Log(1.0 + 5.0 * t).

   // Step 2: Create a true 3-step rate schedule qTrue (150 -> 300 -> 50) and add
   //         Gaussian gauge noise: ColVec noise = Randn(60); ColVec dpObs = G * qTrue + 1.2 * noise;

   // Step 3: Initialize qEst = Repmat(150.0, 60) and compare second-order Tikhonov (D2)
   //         against Total Variation IRLS (D1 with Charbonnier smoothing beta = 1e-3),
   //         plotting qTrue, qTikhonov, and qTV together using Plot and Legend.


Exercise 20: End-to-End Reservoir Permeability History Matching
---------------------------------------------------------------

A 1D horizontal oil reservoir (:math:`x \in [0, 500]\text{ m}`) is divided into
4 geological zones with unknown permeabilities :math:`\mathbf{k} = [k_1, k_2, k_3, k_4]^T`
(in mD). Single-phase slightly compressible flow obeys the 1D diffusivity PDE
:math:`\phi \mu c_t \frac{\partial p}{\partial t} = \frac{\partial}{\partial x}\left(k(x) \frac{\partial p}{\partial x}\right)`
with initial pressure :math:`p(x, 0) = 300\text{ bar}`, constant bottomhole
pressure at :math:`x = 0`, and no-flow boundary at :math:`x = 500\text{ m}`.

Your workflow must:

1. Implement the forward simulator using ``var (_, U) = Pdepe(...)`` returning
concatenated transient pressures at two observation wells (:math:`x = 125\text{ m}`
and :math:`x = 375\text{ m}`) over 10 days via ``Vcat``.

2. Invert for the 4 zone permeabilities from noisy well-gauge data using
``Lsqcurvefit`` with ``lb: Repmat(5.0, 4)``, ``ub: Repmat(500.0, 4)``,
and an augmented prior penalty around ``Repmat(100.0, 4)``.

3. Compute the :math:`95\%` posterior confidence intervals for all four recovered
permeabilities and plot the matched pressure histories against field observations
using ``Plot`` and ``Legend([...])``.


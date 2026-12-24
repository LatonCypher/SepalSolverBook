using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.TrainingFiles.Chapter_12_Neural_Networks
{
    internal class Section_20_Exercise
    {
        public static void Run()
        {
            /// <BookContent>
            ///
            /// <header 2> Exercises: Neural Networks and Physics-Informed Neural Networks </header>
            ///
            /// These 20 exercises build hands-on mastery of constructing, configuring, and training
            /// feedforward neural networks with ``NeuralNet``, ``ActivationType``, ``WeightInit``,
            /// and ``TrainSet``, designing custom differentiable loss functions, building multi-input
            /// engineering surrogates, and formulating Physics-Informed Neural Networks (PINNs)
            /// using ``NeuralNet.ComputeGrad``, ``FitPINN``, and ``FitPINN_LBFGS`` for ODEs, BVPs,
            /// time-dependent PDEs, and hybrid physics-data inverse discovery.
            ///
            /// <header 2> Exercise 1: Approximating a Non-Smooth Piecewise Function (Guided) </header>
            ///
            /// Train a ``NeuralNet`` to approximate the absolute-value ramp
            /// :math:`y(x) = |x - 0.3| + 0.5 \max(0, x - 0.7)` on :math:`x \in [0, 1]` and
            /// compare ``ActivationType.ReLU`` against ``ActivationType.Tanh`` near the sharp
            /// corners.
            ///
            /// <code>
            {
                // Step 1: Generate 100 evenly spaced points xGrid = Linspace(0.0, 1.0, 100) and evaluate
                //         yTrue = Abs(xGrid - 0.3) + 0.5 * Arrayfun(x => Max(0.0, x - 0.7), xGrid).

                // Step 2: Convert xGrid and yTrue to [100, 1] float tensors using torch.tensor(..., [100, 1]).

                // Step 3: Train two [1, 32, 32, 1] networks (one ReLU + KaimingNormal, one Tanh + XavierNormal)
                //         for 1000 epochs with LearningRate = 0.01, print both RMSE values, and plot with Legend.
            }
            /// </code>
            ///
            /// <header 2> Exercise 2: Network Depth vs. Width Trade-Off Study </header>
            ///
            /// Approximate the high-frequency chirp signal :math:`y(x) = \sin(10\pi x^2)` on
            /// :math:`x \in [0, 1]` using three ``Tanh`` networks with comparable parameter budgets:
            /// shallow-wide ``[1, 128, 1]``, medium ``[1, 32, 32, 1]``, and deeper ``[1, 20, 20, 20, 1]``.
            /// Train each for 1500 epochs with ``LearningRate = 0.008``, report validation RMSE on
            /// 300 test points, and compare training time using ``tic()`` and ``toc()``.
            ///
            /// <header 2> Exercise 3: Learning Rate Sensitivity and Convergence Diagnostics (Guided) </header>
            ///
            /// Investigate how the Adam learning rate affects training stability and final accuracy
            /// on :math:`y(x) = e^{-x}\cos(4\pi x)` over :math:`x \in [0, 1]`.
            ///
            /// <code>
            {
                // Step 1: Set up 80 training samples of y(x) = Exp(-x) * Cos(4 * pi * x) on [0, 1].

                // Step 2: Loop over double[] lrs = [1e-4, 1e-3, 1e-2, 1e-1]; re-seed torch.random.manual_seed(42)
                //         before creating each [1, 32, 32, 1] GELU network and training for 800 epochs.

                // Step 3: Print final validation RMSE for each learning rate and identify which rate
                //         under-converges, which converges fastest, and which oscillates.
            }
            /// </code>
            ///
            /// <header 2> Exercise 4: Weight Initialization Impact on Deep Networks </header>
            ///
            /// Construct a 5-hidden-layer network ``[1, 32, 32, 32, 32, 32, 1]`` with
            /// ``ActivationType.Tanh`` and train it on :math:`y(x) = \sin(3\pi x)` using all four
            /// ``WeightInit`` strategies (``Default``, ``XavierNormal``, ``XavierUniform``,
            /// ``KaimingNormal``). Compare convergence speed over 600 epochs and discuss why
            /// variance-preserving initialization prevents vanishing gradients in deeper stacks.
            ///
            /// <header 2> Exercise 5: Train/Validation Split and Overfitting Under Measurement Noise (Guided) </header>
            ///
            /// Observe the bias-variance trade-off when fitting a high-capacity neural network to
            /// sparse noisy observations of :math:`y(x) = \sin(\pi x)`.
            ///
            /// <code>
            {
                // Step 1: Generate 25 noisy training points on [0, 1] with sigma = 0.12 Gaussian noise
                //         and 200 noise-free validation points on [0, 1].

                // Step 2: Train a [1, 64, 64, 1] Tanh network for 200, 1000, and 4000 epochs (re-seeding
                //         each run) and record both training RMSE and validation RMSE.

                // Step 3: Plot all three curves against the clean truth and noisy data to illustrate
                //         underfitting, balanced generalization, and overfitting.
            }
            /// </code>
            ///
            /// <header 2> Exercise 6: Custom Weighted Loss for Critical Operating Regions </header>
            ///
            /// In engineering surrogate modeling, accuracy near a failure threshold is often more
            /// critical than global average error. Train a ``[1, 32, 32, 1]`` network on
            /// :math:`y(x) = \frac{1}{1 + 25 x^2}` (Runge's function on :math:`[-1, 1]`) using a
            /// ``customLoss`` delegate that applies a :math:`10\times` weight penalty to residuals
            /// where :math:`|y_{\text{target}}| > 0.5`. Compare peak-region error against uniform MSE.
            ///
            /// <header 2> Exercise 7: Multi-Output Neural Network for Vector-Valued Functions (Guided) </header>
            ///
            /// Train a single network with multiple output neurons to simultaneously predict two
            /// coupled physical quantities :math:`[y_1(x), y_2(x)] = [\sin(2\pi x), \cos(2\pi x)]`.
            ///
            /// <code>
            {
                // Step 1: Create 100 training inputs xTrain of shape [100, 1] on [0, 1] and packed
                //         target tensor yTrain of shape [100, 2] holding [sin(2*pi*x), cos(2*pi*x)].

                // Step 2: Instantiate new NeuralNet("CircleNet", [1, 32, 32, 2], ActivationType.Tanh)
                //         and train via net.Fit(xTrain, yTrain, options: new TrainSet { Epochs = 1000, LearningRate = 0.01 }).

                // Step 3: Evaluate net.Predict([x]) across [0, 1], verify y1^2 + y2^2 approx 1, and plot
                //         both outputs alongside their exact curves.
            }
            /// </code>
            ///
            /// <header 2> Exercise 8: 2D Surrogate for the Rosenbrock Function </header>
            ///
            /// Train a ``[2, 64, 64, 1]`` ``SiLU`` network on :math:`20 \times 20 = 400` samples of
            /// the scaled log-Rosenbrock surface :math:`z(x, y) = \log_{10}\!\left(1 + 100(y - x^2)^2 + (1 - x)^2\right)`
            /// on :math:`[-1.5, 1.5] \times [-0.5, 2.0]`. Evaluate RMSE on a :math:`50 \times 50`
            /// test mesh and compare exact vs. surrogate ``Contourf`` maps side by side.
            ///
            /// <header 2> Exercise 9: First-Order Nonlinear Logistic ODE PINN (Guided) </header>
            ///
            /// Solve the nonlinear logistic growth equation :math:`\frac{dy}{dt} = r\, y(1 - y)` on
            /// :math:`t \in [0, 6]` with :math:`r = 1.5` and :math:`y(0) = 0.1` using a PINN without
            /// any interior training labels.
            ///
            /// <code>
            {
                // Step 1: Create a [1, 24, 24, 1] Tanh NeuralNet and collocation tensor
                //         tRes = torch.linspace(0.0f, 6.0f, 80).unsqueeze(1).requires_grad_(true),
                //         tInit = torch.tensor(new float[] { 0.0f }, [1, 1]).

                // Step 2: Inside computeLoss(uRes, uInit, uBounds), compute dydt = NeuralNet.ComputeGrad(uRes, tRes)
                //         and return (dydt - 1.5f * uRes * (1.0f - uRes)).pow(2).mean() + 20.0f * (uInit - 0.1f).pow(2).mean().

                // Step 3: Train with FitPINN (800 epochs) followed by FitPINN_LBFGS (40 epochs), and compare
                //         against exact y(t) = 1 / (1 + 9 * Exp(-1.5 * t)).
            }
            /// </code>
            ///
            /// <header 2> Exercise 10: Comparing Adam Alone vs. Hybrid Adam + L-BFGS on a PINN </header>
            ///
            /// Re-run the 1D Poisson BVP (:math:`-u''(x) = \pi^2 \sin(\pi x)`, :math:`u(0) = u(1) = 0`)
            /// twice from identical initial weights: once using 1500 epochs of ``FitPINN`` (Adam) alone,
            /// and once using 800 epochs of ``FitPINN`` followed by 50 iterations of ``FitPINN_LBFGS``.
            /// Compare maximum absolute error and wall-clock time via ``tic()`` / ``toc()``, and plot
            /// both pointwise error curves on a ``SemiLogy`` chart.
            ///
            /// <header 2> Exercise 11: 1D Beam Deflection Fourth-Order BVP PINN (Guided) </header>
            ///
            /// Solve the Euler-Bernoulli simply supported beam equation
            /// :math:`\frac{d^4 w}{dx^4} = \pi^4 \sin(\pi x)` on :math:`x \in [0, 1]` with boundary
            /// conditions :math:`w(0) = w(1) = 0` and zero bending moment :math:`w''(0) = w''(1) = 0`
            /// (exact deflection :math:`w(x) = \sin(\pi x)`).
            ///
            /// <code>
            {
                // Step 1: Set up a [1, 32, 32, 1] Tanh PINN with requires_grad_(true) on BOTH xRes
                //         and the two boundary tensors xLeft = [0], xRight = [1] (needed for w'' at boundaries).

                // Step 2: Nest NeuralNet.ComputeGrad four times (wx, wxx, wxxx, wxxxx) to assemble the
                //         fourth-order PDE residual (wxxxx - pi^4 * sin(pi * xRes)).

                // Step 3: Penalize w and w'' at x = 0 and x = 1, train with FitPINN + FitPINN_LBFGS,
                //         and verify maximum deflection accuracy at x = 0.5.
            }
            /// </code>
            ///
            /// <header 2> Exercise 12: Steady 1D Convection-Diffusion Boundary Layer PINN </header>
            ///
            /// Solve the singularly perturbed boundary value problem
            /// :math:`-\varepsilon u''(x) + u'(x) = 0` on :math:`x \in [0, 1]` with :math:`u(0) = 0`,
            /// :math:`u(1) = 1`, and :math:`\varepsilon = 0.05` (exact solution
            /// :math:`u(x) = \frac{e^{x/\varepsilon} - 1}{e^{1/\varepsilon} - 1}`). Concentrate extra
            /// collocation points near the sharp boundary layer at :math:`x = 1`, train with
            /// ``FitPINN`` + ``FitPINN_LBFGS``, and compare uniform vs. boundary-clustered collocation.
            ///
            /// <header 2> Exercise 13: Robin (Convective) Boundary Condition in a 1D Steady Heat PINN (Guided) </header>
            ///
            /// Solve :math:`-k u''(x) = q_0` on :math:`x \in [0, 1]` (:math:`k = 1`, :math:`q_0 = 2`)
            /// with an insulated left face :math:`u'(0) = 0` and convective cooling on the right face
            /// :math:`-k u'(1) = h (u(1) - T_\infty)` (:math:`h = 2`, :math:`T_\infty = 0`).
            ///
            /// <code>
            {
                // Step 1: Enable requires_grad_(true) on xRes, xLeft = [0], and xRight = [1] so Neumann
                //         and Robin derivatives can be computed directly at both boundaries.

                // Step 2: Compute u_x at xLeft and xRight via NeuralNet.ComputeGrad(uBounds[0], xLeft)
                //         and NeuralNet.ComputeGrad(uBounds[1], xRight), penalizing u'(0) and k*u'(1) + h*u(1).

                // Step 3: Train via FitPINN + FitPINN_LBFGS and verify against exact u(x) = 2 - x^2.
            }
            /// </code>
            ///
            /// <header 2> Exercise 14: Coupled First-Order ODE System PINN (Predator-Prey Dynamics) </header>
            ///
            /// Use a two-output PINN ``[1, 32, 32, 32, 2]`` representing :math:`[x(t), y(t)]` to
            /// solve the Lotka-Volterra system :math:`x' = \alpha x - \beta x y`,
            /// :math:`y' = \delta x y - \gamma y` on :math:`t \in [0, 5]` with
            /// :math:`(\alpha, \beta, \delta, \gamma) = (1.1, 0.4, 0.1, 0.4)` and
            /// :math:`[x(0), y(0)] = [10, 5]` (normalize states by 10 for balanced training).
            /// Cross-check the trained PINN trajectory directly against ``Ode45``.
            ///
            /// <header 2> Exercise 15: 1D Advection Equation Transport PINN (Guided) </header>
            ///
            /// Solve the first-order hyperbolic transport PDE
            /// :math:`\frac{\partial u}{\partial t} + c \frac{\partial u}{\partial x} = 0`
            /// (:math:`c = 1`) on :math:`(x, t) \in [0, 1] \times [0, 0.5]` with Gaussian pulse
            /// :math:`u(x, 0) = \exp(-40(x - 0.25)^2)` and inflow condition :math:`u(0, t) = 0`.
            ///
            /// <code>
            {
                // Step 1: Construct a [2, 32, 32, 32, 1] Tanh PINN, interior space-time collocation grid
                //         xtRes ([N, 2], requires_grad = true), initial slice xtInit (t = 0), and inflow xtLeft (x = 0).

                // Step 2: Extract ux and ut from NeuralNet.ComputeGrad(uRes, xtRes) and enforce
                //         (ut + 1.0f * ux).pow(2).mean() + 20.0f * lossIc + 10.0f * lossInflow.

                // Step 3: Train with FitPINN + FitPINN_LBFGS and compare snapshots at t = 0, 0.25, 0.5
                //         against exact translated pulse Exp(-40 * (x - 0.25 - t)^2).
            }
            /// </code>
            ///
            /// <header 2> Exercise 16: Nonlinear 1D Viscous Burgers' Equation PINN </header>
            ///
            /// Train a ``[2, 40, 40, 40, 1]`` ``Tanh`` space-time PINN to solve the nonlinear viscous
            /// Burgers' equation :math:`u_t + u u_x = \nu u_{xx}` with :math:`\nu = 0.05 / \pi` on
            /// :math:`x \in [-1, 1]`, :math:`t \in [0, 0.6]`, :math:`u(x, 0) = -\sin(\pi x)`, and
            /// :math:`u(-1, t) = u(1, t) = 0`. Cross-validate the steepening shock profile against
            /// SepalSolver's ``Pdepe`` solver at :math:`t = 0.2, 0.4, 0.6`.
            ///
            /// <header 2> Exercise 17: 2D Steady Laplace Equation on the Unit Square (Guided) </header>
            ///
            /// Solve Laplace's equation :math:`\frac{\partial^2 u}{\partial x^2} + \frac{\partial^2 u}{\partial y^2} = 0`
            /// on :math:`[0, 1]^2` with :math:`u(x, 1) = \sin(\pi x)` on the top edge and
            /// :math:`u = 0` on the remaining three edges (exact solution
            /// :math:`u(x, y) = \frac{\sin(\pi x)\sinh(\pi y)}{\sinh(\pi)}`).
            ///
            /// <code>
            {
                // Step 1: Build interior collocation points xyRes ([625, 2], requires_grad = true) and
                //         four boundary edge tensors xBounds = [bottom, top, left, right].

                // Step 2: Compute gradU = NeuralNet.ComputeGrad(uRes, xyRes), then compute uxx from
                //         col 0 of gradU and uyy from col 1 of gradU, penalizing (uxx + uyy).pow(2).mean().

                // Step 3: Train via FitPINN + FitPINN_LBFGS, verify max error against the exact formula,
                //         and visualize the 2D harmonic potential using Contourf.
            }
            /// </code>
            ///
            /// <header 2> Exercise 18: 2D Helmholtz Wave Equation PINN </header>
            ///
            /// Solve the 2D Helmholtz PDE :math:`u_{xx} + u_{yy} + k^2 u = f(x, y)` on
            /// :math:`[-1, 1]^2` with :math:`k = 2` and manufactured exact solution
            /// :math:`u(x, y) = \sin(\pi x)\sin(2\pi y)` (deriving :math:`f(x, y) = (k^2 - 5\pi^2)\sin(\pi x)\sin(2\pi y)`
            /// and zero Dirichlet boundaries). Compare ``Tanh`` against ``SiLU`` activations using
            /// ``FitPINN`` + ``FitPINN_LBFGS``.
            ///
            /// <header 2> Exercise 19: Hard Enforcement of Boundary Conditions via Ansatz Construction (Guided) </header>
            ///
            /// Instead of softly penalizing boundary conditions in the loss function, enforce
            /// :math:`u(0) = u(1) = 0` **identically** by defining the trial solution
            /// :math:`\tilde{u}_\theta(x) = x(1 - x)\,\mathcal{N}_\theta(x)`.
            ///
            /// <code>
            {
                // Step 1: For the 1D Poisson BVP -u''(x) = pi^2 * sin(pi * x) on [0, 1], form
                //         uTrial = xRes * (1.0f - xRes) * uRes directly inside computeLoss.

                // Step 2: Differentiate uTrial twice via NeuralNet.ComputeGrad to minimize only the
                //         pure PDE residual (no boundary penalty weight tuning required).

                // Step 3: Compare convergence speed and final accuracy against the soft-penalty PINN
                //         from Section 2, Example 1.
            }
            /// </code>
            ///
            /// <header 2> Exercise 20: Hybrid Data + Physics PINN for Inverse Diffusivity Discovery </header>
            ///
            /// Suppose 30 noisy interior temperature measurements :math:`u_{\text{obs}}(x_i, t_i)` are
            /// recorded from a 1D heat-conduction experiment governed by :math:`u_t = \alpha u_{xx}`,
            /// where the thermal diffusivity :math:`\alpha` is **unknown** (true :math:`\alpha = 0.25`).
            ///
            /// Your workflow must:
            ///
            /// 1. Combine a ``[2, 32, 32, 1]`` ``Tanh`` space-time PINN with a trainable scalar
            ///    parameter (or outer ``Fminsearch`` / ``Lsqcurvefit`` wrapper around the PINN residual)
            ///    minimizing :math:`\mathcal{L}_{\text{data}} + w_{\text{PDE}}\mathcal{L}_{\text{PDE}}`.
            ///
            /// 2. Recover the unknown diffusivity :math:`\hat{\alpha}` from an initial guess
            ///    :math:`\alpha_0 = 0.10` and report the percentage recovery error.
            ///
            /// 3. Plot the reconstructed temperature field :math:`u_\theta(x, t)` alongside the
            ///    noisy sensor measurements and exact analytical solution at :math:`t = 0.25` and
            ///    :math:`t = 0.50`.
            ///
            /// </BookContent>
        }
    }
}

Physics Informed NeuralNetwork
******************************


2. Physics-Informed Neural Networks (PINNs)
-------------------------------------------

Classical data-driven neural networks require dense labeled observations and provide no guarantee that predictions respect physical conservation laws. **Physics-Informed Neural Networks (PINNs)** overcome both limitations by treating a neural network :math:`u_\theta(x, t)` as a continuous, differentiable trial solution of an ordinary or partial differential equation and minimizing the differential residual directly via automatic differentiation.

Mathematical Foundation

Consider a general initial-boundary value problem on spatial domain :math:`\Omega` and time interval :math:`[0, T]`:

.. math::

   \mathcal{N}[u](x, t) = 0 \;\; \text{in } \Omega \times (0, T], \qquad
   \mathcal{I}[u](x, 0) = u_0(x) \;\; \text{on } \Omega, \qquad
   \mathcal{B}[u](x, t) = g(x, t) \;\; \text{on } \partial\Omega \times [0, T]

where :math:`\mathcal{N}` is a linear or nonlinear differential operator. Approximating :math:`u(x, t) \approx u_\theta(x, t)` with a smooth ``NeuralNet``, exact partial derivatives (:math:`\partial_t u_\theta`, :math:`\partial_x u_\theta`, :math:`\partial_{xx} u_\theta`) are evaluated analytically at interior **collocation points** :math:`\{(x_i, t_i)\}_{i=1}^{N_r}` via ``NeuralNet.ComputeGrad``.
The network parameters :math:`\theta` are then trained to minimize a **composite physics loss**:

.. math::

   \mathcal{L}(\theta) = w_{\text{PDE}} \mathcal{L}_{\text{PDE}}(\theta)
   + w_{\text{IC}} \mathcal{L}_{\text{IC}}(\theta)
   + w_{\text{BC}} \mathcal{L}_{\text{BC}}(\theta)

where each term penalizes the mean-squared residual on the interior collocation set, initial slice, and boundary faces respectively.

**Two-Stage Hybrid Training (Adam + L-BFGS)**
PINN loss landscapes are notoriously ill-conditioned because differential operators couple multiple frequency scales. Best practice in SepalSolver is a **two-stage optimization strategy**:

1. **Stage 1 — Global Exploration (``FitPINN``):** Run the first-order Adam optimizer to move quickly from random weights into the basin of the physical solution.
2. **Stage 2 — High-Precision Refinement (``FitPINN_LBFGS``):** Switch to the quasi-Newton L-BFGS optimizer with Strong Wolfe line search to drive the composite residual down by several additional orders of magnitude.

SepalSolver PINN API
^^^^^^^^^^^^^^^^^^^^


.. code-block:: csharp

   // Sample collocation and constant boundary/initial tensors
   torch.Tensor xPts = SampleCollocationPoints(int count, float minVal = 0f, float maxVal = 1f);
   torch.Tensor t0   = SampleConstantPoints(int count, float constantValue);
  
   // Compute exact partial derivatives (scalar or full [N, D] gradient / partials array)
   torch.Tensor dydx       = NeuralNet.ComputeGrad(torch.Tensor y, torch.Tensor x);
   torch.Tensor gradU      = ComputeGradient(torch.Tensor u, torch.Tensor x, bool createGraph = true);
   torch.Tensor[] partials = ComputeAllPartials(torch.Tensor u, torch.Tensor x, bool createGraph = true);
  
   // Stage 1: Adam training; computeLoss receives pre-evaluated (uRes, uInit, uBounds)
   net.FitPINN(
       torch.Tensor xRes,
       torch.Tensor xInit,
       torch.Tensor[] xBounds,
       Func<torch.Tensor, torch.Tensor, torch.Tensor[], torch.Tensor> computeLoss,
       TrainSet? options = null);
  
   // Stage 2: Quasi-Newton L-BFGS fine-tuning with Strong Wolfe line search
   net.FitPINN_LBFGS(
       torch.Tensor xRes,
       torch.Tensor xInit,
       torch.Tensor[] xBounds,
       Func<torch.Tensor, torch.Tensor, torch.Tensor[], torch.Tensor> computeLoss,
       TrainSet? options = null);



.. note::

   **Two essential rules for PINNs in SepalSolver:**
   (1) Always use infinitely differentiable activations such as ``ActivationType.Tanh``, ``SiLU``, or ``GELU`` for second-order differential equations—piecewise-linear ``ReLU`` has identically zero second derivatives (:math:`\sigma'' \equiv 0`), causing ``u_xx`` to vanish.
   (2) Enable gradient tracking on collocation coordinates via ``.requires_grad_(true)`` before calling ``FitPINN``. Inside ``computeLoss(uRes, uInit, uBounds)``, SepalSolver has already evaluated ``uRes = net.forward(xRes)``, ``uInit = net.forward(xInit)``, and ``uBounds[k] = net.forward(xBounds[k])``, so differentiate ``uRes`` directly with respect to ``xRes``.


---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Solving a Second-Order Boundary Value Problem (1D Poisson Equation)

   Solve the 1D Poisson boundary value problem :math:`-u''(x) = \pi^2 \sin(\pi x)` on :math:`x \in [0, 1]` with homogeneous Dirichlet boundary conditions :math:`u(0) = u(1) = 0` (exact solution :math:`u(x) = \sin(\pi x)`), using nested ``NeuralNet.ComputeGrad`` calls and Adam + L-BFGS training:
   
   
   .. code-block:: csharp
   
      torch.random.manual_seed(42);
      var pinn = new NeuralNet("PoissonPINN", [1, 32, 32, 1], ActivationType.Tanh, WeightInit.XavierNormal);
   
      // Interior collocation points (with requires_grad = true) and boundary endpoints
      var xRes = torch.linspace(0.0f, 1.0f, 80).unsqueeze(1).requires_grad_(true);
      var xInit = torch.tensor(new float[] { 0.0f }, [1, 1]);
      torch.Tensor[] xBounds = [
          torch.tensor(new float[] { 0.0f }, [1, 1]),
          torch.tensor(new float[] { 1.0f }, [1, 1])
      ];
   
      float pi2 = (float)(pi * pi);
      Func<torch.Tensor, torch.Tensor, torch.Tensor[], torch.Tensor> poissonLoss = (uRes, uInit, uBounds) =>
      {
          var ux = NeuralNet.ComputeGrad(uRes, xRes);
          var uxx = NeuralNet.ComputeGrad(ux, xRes);
          var pdeRes = -uxx - pi2 * torch.sin((float)pi * xRes);
   
          var lossPde = pdeRes.pow(2).mean();
          var lossBc = uBounds[0].pow(2).mean() + uBounds[1].pow(2).mean();
          return lossPde + 20.0f * lossBc;
      };
   
      // Stage 1: Adam exploration, followed by Stage 2: L-BFGS refinement
      pinn.FitPINN(xRes, xInit, xBounds, poissonLoss,
          new TrainSet { Epochs = 1000, LearningRate = 0.01, Verbose = true, Printstride = 500 });
      pinn.FitPINN_LBFGS(xRes, xInit, xBounds, poissonLoss,
          new TrainSet { Epochs = 40, LearningRate = 1.0, Verbose = false });
   
      // Verify against exact analytical solution u(x) = sin(pi * x)
      ColVec xEval = Linspace(0.0, 1.0, 101);
      ColVec uExact = Sin(pi * xEval);
      ColVec uPinn = xEval.Select(x => (double)pinn.Predict([(float)x])[0]).ToArray();
      ColVec absErr = Abs(uPinn - uExact);
      Console.WriteLine($"Poisson PINN Max Absolute Error: {absErr.Max():E3}");
   
      Figure(1100, 460);
      Subplot(1, 2, 0);
      Plot(xEval, uExact, "k-", Linewidth: 2); HoldOn();
      Plot(xEval, uPinn, "r--", Linewidth: 2); GridOn(); HoldOff();
      Xlabel("x"); Ylabel("u(x)");
      Title("1D Poisson BVP: Exact vs. PINN");
      Legend(["Exact sin(pi*x)", "PINN (Adam + L-BFGS)"], LowerCenter);
   
      Subplot(1, 2, 1);
      SemiLogy(xEval, absErr + 1e-12, "b-", Linewidth: 2); GridOn();
      Xlabel("x"); Ylabel("|u_PINN - u_exact|");
      Title("Pointwise Absolute Error");
      SaveAs("PINN_1D_Poisson_BVP.png", 1100, 460);
      CloseFig();
   
   
   

Ouput

   
   .. terminal::
   
      Epoch    1/1000 | PINN Loss: 4.8043E+001
      Epoch  500/1000 | PINN Loss: 3.2648E-003
      Epoch 1000/1000 | PINN Loss: 1.5436E-003
      
      --- Starting L-BFGS Fine-Tuning (MaxIter: 40) ---
      [L-BFGS Iter    1/40] Composite Loss: 2.504433E-003
      [L-BFGS Iter    4/40] Composite Loss: 4.820737E-004
      [L-BFGS Iter    8/40] Composite Loss: 4.738327E-004
      [L-BFGS Iter   12/40] Composite Loss: 4.662537E-004
      [L-BFGS Iter   16/40] Composite Loss: 3.285459E-004
      [L-BFGS Iter   20/40] Composite Loss: 2.056128E-004
      [L-BFGS Iter   24/40] Composite Loss: 9.613267E-005
      [L-BFGS Iter   28/40] Composite Loss: 7.571247E-005
      [L-BFGS Iter   32/40] Composite Loss: 7.555642E-005
      [L-BFGS Iter   36/40] Composite Loss: 7.535079E-005
      [L-BFGS Iter   40/40] Composite Loss: 7.318261E-005
      --- L-BFGS Fine-Tuning Completed ---
      
      Poisson PINN Max Absolute Error: 4.387E-005
   
   .. figure:: images/PINN_1D_Poisson_BVP.png
      :align: center
      :alt: PINN_1D_Poisson_BVP.png
   


.. admonition:: Example 2 :  Solving a Damped Harmonic Oscillator Initial Value Problem

   Solve the second-order underdamped oscillator :math:`u''(t) + 2\zeta\omega_0 u'(t) + \omega_0^2 u(t) = 0` on :math:`t \in [0, 2]` with :math:`\omega_0 = 6`, :math:`\zeta = 0.15`, initial position :math:`u(0) = 1`, and initial velocity :math:`u'(0) = 0`. Both the ODE residual and the derivative initial condition :math:`u'(0) = 0` are enforced via ``NeuralNet.ComputeGrad`` and cross-checked against SepalSolver's ``Ode45`` solver:
   
   
   .. code-block:: csharp
   
      torch.random.manual_seed(42);
      double w0 = 6.0, zeta = 0.15;
      double wd = w0 * Sqrt(1.0 - zeta * zeta);
   
      var pinn = new NeuralNet("OscillatorPINN", [1, 32, 32, 32, 1], ActivationType.Tanh, WeightInit.XavierNormal);
      var tRes = torch.linspace(0.0f, 2.0f, 120).unsqueeze(1).requires_grad_(true);
      var tInit = torch.tensor(new float[] { 0.0f }, [1, 1]).requires_grad_(true);
      var tBounds = Array.Empty<torch.Tensor>();
   
      Func<torch.Tensor, torch.Tensor, torch.Tensor[], torch.Tensor> oscLoss = (uRes, uInit, uBounds) =>
      {
          var ut = NeuralNet.ComputeGrad(uRes, tRes);
          var utt = NeuralNet.ComputeGrad(ut, tRes);
          var odeRes = utt + (float)(2.0 * zeta * w0) * ut + (float)(w0 * w0) * uRes;
          var lossOde = odeRes.pow(2).mean();
   
          var ut0 = NeuralNet.ComputeGrad(uInit, tInit);
          var lossIc = (uInit - 1.0f).pow(2).mean() + ut0.pow(2).mean();
          return lossOde + 50.0f * lossIc;
      };
   
      pinn.FitPINN(tRes, tInit, tBounds, oscLoss,
          new TrainSet { Epochs = 2000, LearningRate = 0.005, Verbose = true, Printstride = 500 });
      pinn.FitPINN_LBFGS(tRes, tInit, tBounds, oscLoss,
          new TrainSet { Epochs = 100, LearningRate = 1.0, Verbose = false });
   
      // Compare PINN against exact analytical solution and classical Ode45
      double[] tOde = Linspace(0.0, 2.0, 201);
      ColVec tEval = tOde;
      ColVec uExact = Exp(-zeta * w0 * tEval).Times(Cos(wd * tEval) + (zeta * w0 / wd) * Sin(wd * tEval));
      ColVec uPinn = tEval.Select(t => (double)pinn.Predict([(float)t])[0]).ToArray();
      var (_, yOde) = Ode45((t, y) => [y[1], -2.0 * zeta * w0 * y[1] - w0 * w0 * y[0]], [1.0, 0.0], tOde);
   
      Console.WriteLine($"Oscillator PINN Max Error vs. Exact : {Abs(uPinn - uExact).Max():E3}");
      Console.WriteLine($"Oscillator PINN Max Error vs. Ode45 : {Abs(uPinn - yOde[.., 0]).Max():E3}");
   
      Plot(tEval, uExact, "k-", Linewidth: 2); HoldOn();
      Plot(tEval, yOde[.., 0], "b:", Linewidth: 2);
      Plot(tEval, uPinn, "r--", Linewidth: 2); GridOn(); HoldOff();
      Xlabel("Time t (s)"); Ylabel("Displacement u(t)");
      Title("Damped Harmonic Oscillator: Exact, Ode45, and PINN");
      Legend(["Exact Analytical", "Ode45", "PINN (Adam + L-BFGS)"], UpperRight);
      SaveAs("PINN_Damped_Oscillator.png");
      CloseFig();
   
   
   

Ouput

   
   .. terminal::
   
      Epoch    1/2000 | PINN Loss: 1.6951E+002
      Epoch  500/2000 | PINN Loss: 7.4492E+000
      Epoch 1000/2000 | PINN Loss: 5.8099E+000
      Epoch 1500/2000 | PINN Loss: 7.2802E-001
      Epoch 2000/2000 | PINN Loss: 3.9971E-001
      
      --- Starting L-BFGS Fine-Tuning (MaxIter: 100) ---
      [L-BFGS Iter    1/100] Composite Loss: 5.796362E-001
      [L-BFGS Iter   10/100] Composite Loss: 3.864410E-001
      [L-BFGS Iter   20/100] Composite Loss: 3.766835E-001
      [L-BFGS Iter   30/100] Composite Loss: 3.459588E-001
      [L-BFGS Iter   40/100] Composite Loss: 1.978370E-001
      [L-BFGS Iter   50/100] Composite Loss: 1.305583E-001
      [L-BFGS Iter   60/100] Composite Loss: 4.967820E-002
      [L-BFGS Iter   70/100] Composite Loss: 6.784623E-002
      [L-BFGS Iter   80/100] Composite Loss: 1.637342E-002
      [L-BFGS Iter   90/100] Composite Loss: 5.780588E-003
      [L-BFGS Iter  100/100] Composite Loss: 4.596178E-003
      --- L-BFGS Fine-Tuning Completed ---
      
      Oscillator PINN Max Error vs. Exact : 8.107E-004
      Oscillator PINN Max Error vs. Ode45 : 8.107E-004
   
   .. figure:: images/PINN_Damped_Oscillator.png
      :align: center
      :alt: PINN_Damped_Oscillator.png
   


.. admonition:: Example 3 :  Solving the 1D Transient Heat Equation (Space-Time PDE PINN)

   Train a two-input space-time PINN :math:`u_\theta(x, t)` (architecture ``[2, 32, 32, 32, 1]``) to solve the 1D heat equation :math:`\frac{\partial u}{\partial t} = \alpha \frac{\partial^2 u}{\partial x^2}` on :math:`(x, t) \in [0, 1] \times [0, 0.5]` with :math:`\alpha = 0.2`, initial profile :math:`u(x, 0) = \sin(\pi x)`, and boundary conditions :math:`u(0, t) = u(1, t) = 0` (exact solution :math:`u(x, t) = e^{-\alpha \pi^2 t}\sin(\pi x)`):
   
   
   .. code-block:: csharp
   
      torch.random.manual_seed(42);
      double alpha = 0.2;
      var pinn = new NeuralNet("HeatPINN", [2, 32, 32, 32, 1], ActivationType.Tanh, WeightInit.XavierNormal);
   
      // 1. Interior space-time collocation grid (25 x 25 = 625 points)
      int nx = 25, nt = 25;
      float[] xrArr = new float[nx * nt * 2];
      int k = 0;
      for (int i = 0; i < nx; i++)
      {
          for (int j = 0; j < nt; j++)
          {
              xrArr[2 * k] = (float)i / (nx - 1);
              xrArr[2 * k + 1] = 0.5f * (float)j / (nt - 1);
              k++;
          }
      }
      var xtRes = torch.tensor(xrArr, [nx * nt, 2]).requires_grad_(true);
   
      // 2. Initial condition points at t = 0: u(x, 0) = sin(pi * x)
      int nIc = 50;
      float[] icArr = new float[nIc * 2], icVal = new float[nIc];
      for (int i = 0; i < nIc; i++)
      {
          float x = (float)i / (nIc - 1);
          icArr[2 * i] = x;
          icArr[2 * i + 1] = 0.0f;
          icVal[i] = (float)Sin(pi * x);
      }
      var xtInit = torch.tensor(icArr, [nIc, 2]);
      var uInitTarget = torch.tensor(icVal, [nIc, 1]);
   
      // 3. Spatial boundary points at x = 0 and x = 1
      int nBc = 40;
      float[] bcL = new float[nBc * 2], bcR = new float[nBc * 2];
      for (int j = 0; j < nBc; j++)
      {
          float t = 0.5f * (float)j / (nBc - 1);
          bcL[2 * j] = 0.0f; bcL[2 * j + 1] = t;
          bcR[2 * j] = 1.0f; bcR[2 * j + 1] = t;
      }
      torch.Tensor[] xtBounds = [torch.tensor(bcL, [nBc, 2]), torch.tensor(bcR, [nBc, 2])];
   
      // 4. Composite PDE + IC + BC physics loss
      Func<torch.Tensor, torch.Tensor, torch.Tensor[], torch.Tensor> heatLoss = (uRes, uInit, uBounds) =>
      {
          var gradU = NeuralNet.ComputeGrad(uRes, xtRes);  // [N, 2]: col 0 = u_x, col 1 = u_t
          var ux = gradU.index(torch.TensorIndex.Colon, torch.TensorIndex.Single(0)).unsqueeze(1);
          var ut = gradU.index(torch.TensorIndex.Colon, torch.TensorIndex.Single(1)).unsqueeze(1);
          var gradUx = NeuralNet.ComputeGrad(ux, xtRes);
          var uxx = gradUx.index(torch.TensorIndex.Colon, torch.TensorIndex.Single(0)).unsqueeze(1);
   
          var lossPde = (ut - (float)alpha * uxx).pow(2).mean();
          var lossIc = (uInit - uInitTarget).pow(2).mean();
          var lossBc = uBounds[0].pow(2).mean() + uBounds[1].pow(2).mean();
          return lossPde + 10.0f * lossIc + 10.0f * lossBc;
      };
   
      // 5. Hybrid Adam + L-BFGS training
      pinn.FitPINN(xtRes, xtInit, xtBounds, heatLoss,
          new TrainSet { Epochs = 1200, LearningRate = 0.008, Verbose = true, Printstride = 400 });
      pinn.FitPINN_LBFGS(xtRes, xtInit, xtBounds, heatLoss,
          new TrainSet { Epochs = 60, LearningRate = 1.0, Verbose = false });
   
      // 6. Compare PINN profiles against exact analytical solution across time
      ColVec xEval = Linspace(0.0, 1.0, 51);
      double[] tSnaps = [0.0, 0.1, 0.25, 0.5];
      Matrix Uexact = Zeros(tSnaps.Length, xEval.Numel);
      Matrix Upinn = Zeros(tSnaps.Length, xEval.Numel);
      for (int s = 0; s < tSnaps.Length; s++)
      {
          double t = tSnaps[s];
          ColVec uEx = Exp(-alpha * pi * pi * t) * Sin(pi * xEval);
          ColVec uPn = xEval.Select(x => (double)pinn.Predict([(float)x, (float)t])[0]).ToArray();
          for (int j = 0; j < xEval.Numel; j++)
          {
              Uexact[s, j] = uEx[j];
              Upinn[s, j] = uPn[j];
          }
          Console.WriteLine($"t = {t:F2}: max |u_PINN - u_exact| = {Abs(uPn - uEx).Max():E3}");
      }
   
      Plot(xEval, Upinn, "-", Linewidth: 3); HoldOn();
      Plot(xEval, Uexact, "k--", Linewidth: 2); GridOn(); HoldOff();
      Xlabel("Position x"); Ylabel("Temperature u(x, t)");
      Title("1D Heat Equation: Space-Time PINN (solid) vs. Exact (dashed)");
      Legend(tSnaps.Select(t => $"t = {t:F2}"), UpperRight);
      SaveAs("PINN_1D_Heat_Equation.png");
      CloseFig();
   
   
   

Ouput

   
   .. terminal::
   
      Epoch    1/1200 | PINN Loss: 5.1542E+000
      Epoch  400/1200 | PINN Loss: 1.7395E-001
      Epoch  800/1200 | PINN Loss: 7.7110E-003
      Epoch 1200/1200 | PINN Loss: 1.4888E-003
      
      --- Starting L-BFGS Fine-Tuning (MaxIter: 60) ---
      [L-BFGS Iter    1/60] Composite Loss: 1.447387E-003
      [L-BFGS Iter    6/60] Composite Loss: 1.428462E-003
      [L-BFGS Iter   12/60] Composite Loss: 1.199485E-003
      [L-BFGS Iter   18/60] Composite Loss: 1.084221E-003
      [L-BFGS Iter   24/60] Composite Loss: 9.572815E-004
      [L-BFGS Iter   30/60] Composite Loss: 9.007041E-004
      [L-BFGS Iter   36/60] Composite Loss: 6.976288E-004
      [L-BFGS Iter   42/60] Composite Loss: 6.049441E-004
      [L-BFGS Iter   48/60] Composite Loss: 5.358325E-004
      [L-BFGS Iter   54/60] Composite Loss: 5.062318E-004
      [L-BFGS Iter   60/60] Composite Loss: 4.774184E-004
      --- L-BFGS Fine-Tuning Completed ---
      
      t = 0.00: max |u_PINN - u_exact| = 2.698E-003
      t = 0.10: max |u_PINN - u_exact| = 1.348E-003
      t = 0.25: max |u_PINN - u_exact| = 1.551E-003
      t = 0.50: max |u_PINN - u_exact| = 6.860E-004
   
   .. figure:: images/PINN_1D_Heat_Equation.png
      :align: center
      :alt: PINN_1D_Heat_Equation.png
   


.. admonition:: Example 4 :  1D Reservoir Pressure Diffusivity and Well Rate Decline (Petroleum Engineering PINN)

   Solve the dimensionless 1D transient reservoir diffusivity equation :math:`\frac{1}{t_{D,\max}}\frac{\partial \bar{p}}{\partial \bar{t}} = \frac{\partial^2 \bar{p}}{\partial \bar{x}^2}` on :math:`(\bar{x}, \bar{t}) \in [0, 1]^2` for a homogeneous reservoir (:math:`k = 120\text{ mD}`, :math:`\phi = 0.20`, :math:`\mu = 1.0\text{ cP}`, :math:`c_t = 10^{-5}\text{ psi}^{-1}`, :math:`x_e = 500\text{ m}`, :math:`p_0 = 25\text{ MPa}`, :math:`p_{wf} = 3\text{ MPa}`, :math:`t_{\max} = 30\text{ days}`) with initial condition :math:`\bar{p}(\bar{x}, 0) = 1`, constant bottom-hole wellbore pressure :math:`\bar{p}(0, \bar{t}) = 0`, and sealed outer no-flow boundary :math:`\frac{\partial \bar{p}}{\partial \bar{x}}(1, \bar{t}) = 0`. Using SepalSolver's built-in ``SampleCollocationPoints``, ``SampleConstantPoints``, ``ComputeGradient``, and ``ComputeAllPartials`` helpers, train a ``[2, 32, 32, 32, 1]`` PINN with Adam followed by conservative L-BFGS, recover the physical wellbore production rate :math:`q(t) = 0.001127\,\frac{k A}{\mu}\frac{\partial p}{\partial x}\big|_{x=0}` via automatic differentiation, and validate against the analytical Fourier series solution:
   
   
   .. code-block:: csharp
   
      static double ComputePressure(double xBar, double tD, int terms = 200)
      {
          if (xBar <= 0.0 && tD > 0.0) return 0.0;
          if (tD <= 0.0) return (xBar == 0.0) ? 0.0 : 1.0;
          double sum = 0.0;
          for (int n = 0; n < terms; n++)
          {
              double m = 2 * n + 1, lambda = m * pi / 2.0;
              sum += Sin(lambda * xBar) * Exp(-lambda * lambda * tD) / m;
          }
          return 4.0 * sum / pi;
      }
   
      static double ComputeWellGrad(double tD, int terms = 200)
      {
          double sum = 0.0;
          for (int n = 0; n < terms; n++)
          {
              double m = 2 * n + 1, lambda = m * pi / 2.0;
              sum += Exp(-lambda * lambda * tD);
          }
          return 2.0 * sum;
      }
   
      rgnseed = 42;
      torch.random.manual_seed(42);
   
      // 1. Reservoir and fluid parameters converted to oilfield units
      double k_d = 120.0, tMax_d = 30.0, phi_d = 0.20, mu_d = 1.0, ct_d = 1e-5;
      double xe_d = 500.0, p0_d = 25.0, pwf_d = 3.0, A_d = 1.0;
   
      float k = (float)k_d;
      float tMax_hr = (float)(tMax_d * 24.0);              // 720 hr
      float phi = (float)phi_d, mu = (float)mu_d, ct = (float)ct_d;
      float xe = (float)(xe_d * 3.280839895);              // ft
      float p0 = (float)(p0_d * 145.03773773);             // psia
      float pwf = (float)(pwf_d * 145.03773773);           // psia
      float A = (float)(A_d * 10.7639104167);              // ft^2
   
      const float C_FIELD = 0.0002637f;                    // Field diffusivity constant (t in hr)
      const float C_DARCY = 0.001127f;                     // Linear Darcy constant (STB/day, Bo = 1)
      float tDMax = (C_FIELD * k * tMax_hr) / (phi * mu * ct * (xe * xe));
      Console.WriteLine($"Computed dimensionless time tD_max: {tDMax:F4}");
   
      // 2. Collocation, initial, and boundary sampling (offset slightly from (0, 0) corner jump)
      int nRes = 2500, nInit = 500, nWell = 500, nOuter = 500;
      const float eps = 1e-3f;
      torch.Tensor xRes, xInit, xWell, xOuter;
      {
          using var x = SampleCollocationPoints(nRes, eps, 1.0f);
          using var t = SampleCollocationPoints(nRes, eps, 1.0f);
          xRes = torch.cat([x, t], dim: 1).requires_grad_(true);
      }
      {
          using var x = SampleCollocationPoints(nInit, eps, 1.0f);
          using var t = SampleConstantPoints(nInit, 0.0f);
          xInit = torch.cat([x, t], dim: 1);
      }
      {
          using var x = SampleConstantPoints(nWell, 0.0f);
          using var t = SampleCollocationPoints(nWell, eps, 1.0f);
          xWell = torch.cat([x, t], dim: 1);
      }
      {
          using var x = SampleConstantPoints(nOuter, 1.0f);
          using var t = SampleCollocationPoints(nOuter, 0.0f, 1.0f);
          xOuter = torch.cat([x, t], dim: 1).requires_grad_(true);
      }
      torch.Tensor[] xBounds = [xWell, xOuter];
   
      // 3. Leak-free composite physics loss (PDE + IC + Well Dirichlet + Outer Neumann)
      torch.Tensor pinnDiffusivityLoss(torch.Tensor pRes, torch.Tensor pInit, torch.Tensor[] pBounds)
      {
          using var scope = torch.NewDisposeScope();
          var pWell = pBounds[0];
          var pOuter = pBounds[1];
   
          var gradRes = ComputeGradient(pRes, xRes, createGraph: true);
          var dp_dx = gradRes.slice(1, 0, 1, 1);
          var dp_dt = gradRes.slice(1, 1, 2, 1);
   
          var gradRes2 = ComputeGradient(dp_dx, xRes, createGraph: true);
          var d2p_dx2 = gradRes2.slice(1, 0, 1, 1);
   
          var lossRes = ((dp_dt / tDMax) - d2p_dx2).pow(2).mean();
          var lossInit = (pInit - 1.0f).pow(2).mean();
          var lossWell = pWell.pow(2).mean();
   
          var gradOuter = ComputeGradient(pOuter, xOuter, createGraph: true);
          var lossOuter = gradOuter.slice(1, 0, 1, 1).pow(2).mean();
   
          var totalLoss = lossRes + 10.0f * lossInit + 10.0f * lossWell + lossOuter;
          return totalLoss.MoveToOuterDisposeScope();
      }
   
      // 4. Two-stage training: Adam exploration + conservative L-BFGS refinement
      var pinnNet = new NeuralNet("Diffusivity1D_PINN", [2, 32, 32, 32, 1], ActivationType.Tanh, WeightInit.XavierNormal);
      pinnNet.FitPINN(xRes, xInit, xBounds, pinnDiffusivityLoss,
          new TrainSet { Epochs = 2500, LearningRate = 0.003, Printstride = 500, Verbose = true });
      pinnNet.train();
      pinnNet.FitPINN_LBFGS(xRes, xInit, xBounds, pinnDiffusivityLoss,
          new TrainSet { Epochs = 80, LearningRate = 0.1, HistorySize = 50, Verbose = false });
   
      // 5. Verify pressure profiles and well rate decline against analytical Fourier solution
      pinnNet.eval();
      double[] testDays = Linspace(1.0, 30.0, 30);
      double[] snapDays = [1, 2, 5, 10, 20, 30];
      int nxPlot = 50;
      ColVec xBarGrid = Linspace(0.0, 1.0, nxPlot);
      ColVec position = xBarGrid * xe;
      double[] qPinnArr = new double[testDays.Length];
      double[] qExactArr = new double[testDays.Length];
   
      Figure(1100, 460);
      Subplot(1, 2, 0); HoldOn();
      for (int dIdx = 0; dIdx < testDays.Length; dIdx++)
      {
          double day = testDays[dIdx];
          float tBar = (float)(day / tMax_d);
          double tD = tBar * tDMax;
   
          using var scope = torch.NewDisposeScope();
          var ptWell = torch.tensor(new[] { 0.0f, tBar }, [1, 2], dtype: torch.ScalarType.Float32, requires_grad: true);
          var pWellPred = pinnNet.forward(ptWell);
          var grad = ComputeAllPartials(pWellPred, ptWell);
          float dp_dx_bar = grad[0][0].item<float>();
   
          qPinnArr[dIdx] = C_DARCY * (k * A / mu) * (dp_dx_bar * (p0 - pwf) / xe);
          qExactArr[dIdx] = C_DARCY * (k * A / mu) * (ComputeWellGrad(tD) * (p0 - pwf) / xe);
   
          if (snapDays.Contains(day))
          {
              float[] batchIn = new float[nxPlot * 2];
              for (int i = 0; i < nxPlot; i++)
              {
                  batchIn[2 * i] = (float)xBarGrid[i];
                  batchIn[2 * i + 1] = tBar;
              }
              double[] pPinnProf = new double[nxPlot], pExactProf = new double[nxPlot];
              using (torch.no_grad())
              {
                  var xBatch = torch.tensor(batchIn, [nxPlot, 2]);
                  float[] pBarPred = pinnNet.forward(xBatch).data<float>().ToArray();
                  for (int i = 0; i < nxPlot; i++)
                  {
                      pPinnProf[i] = pwf + pBarPred[i] * (p0 - pwf);
                      pExactProf[i] = pwf + ComputePressure(xBarGrid[i], tD) * (p0 - pwf);
                  }
              }
              Plot(position, pPinnProf, Linewidth: 2);
              Plot(position, pExactProf, "k--", Linewidth: 1);
              Console.WriteLine($"Day {day,2:F0}: q_PINN = {qPinnArr[dIdx],5:F3} vs. q_Exact = {qExactArr[dIdx],5:F3} STB/day");
          }
      }
      GridOn(); HoldOff();
      Xlabel("Distance x (ft)"); Ylabel("Pressure (psia)");
      Title("1D Reservoir Pressure: PINN (solid) vs. Exact (dashed)");
   
      Subplot(1, 2, 1);
      Plot(testDays, qExactArr, "k-", Linewidth: 2); HoldOn();
      Plot(testDays, qPinnArr, "r--", Linewidth: 2); GridOn(); HoldOff();
      Axis([0, 30, 0, 5]);
      Xlabel("Time (days)"); Ylabel("Well Flow Rate (STB/day)");
      Title("Well Production Rate Decline (Darcy Autograd)");
      Legend(["Exact Analytical", "PINN (Adam + L-BFGS)"], UpperRight);
      SaveAs("PINN_Reservoir_Diffusivity.png", 1100, 460);
      CloseFig();
   
      pinnNet.Dispose(); xRes.Dispose(); xInit.Dispose(); xWell.Dispose(); xOuter.Dispose();
   
   
   

Ouput

   
   .. terminal::
   
      Computed dimensionless time tD_max: 4.2333
      Epoch    1/2500 | PINN Loss: 1.1700E+001
      Epoch  500/2500 | PINN Loss: 1.2572E-001
      Epoch 1000/2500 | PINN Loss: 6.3841E-002
      Epoch 1500/2500 | PINN Loss: 3.2929E-002
      Epoch 2000/2500 | PINN Loss: 1.5494E-002
      Epoch 2500/2500 | PINN Loss: 8.4823E-003
      
      --- Starting L-BFGS Fine-Tuning (MaxIter: 80) ---
      [L-BFGS Iter    1/80] Composite Loss: 8.472102E-003
      [L-BFGS Iter    8/80] Composite Loss: 1.520873E-002
      [L-BFGS Iter   16/80] Composite Loss: 9.846298E-003
      [L-BFGS Iter   24/80] Composite Loss: 8.755689E-003
      [L-BFGS Iter   32/80] Composite Loss: 8.509247E-003
      [L-BFGS Iter   40/80] Composite Loss: 8.453902E-003
      [L-BFGS Iter   48/80] Composite Loss: 8.440415E-003
      [L-BFGS Iter   56/80] Composite Loss: 8.434713E-003
      [L-BFGS Iter   64/80] Composite Loss: 8.427639E-003
      [L-BFGS Iter   72/80] Composite Loss: 8.419084E-003
      [L-BFGS Iter   80/80] Composite Loss: 8.405933E-003
      --- L-BFGS Fine-Tuning Completed ---
      
      Day  1: q_PINN = 4.013 vs. q_Exact = 4.246 STB/day
      Day  2: q_PINN = 2.706 vs. q_Exact = 2.833 STB/day
      Day  5: q_PINN = 1.007 vs. q_Exact = 0.993 STB/day
      Day 10: q_PINN = 0.209 vs. q_Exact = 0.174 STB/day
      Day 20: q_PINN = 0.003 vs. q_Exact = 0.005 STB/day
      Day 30: q_PINN = -0.012 vs. q_Exact = 0.000 STB/day
   
   .. figure:: images/PINN_Reservoir_Diffusivity.png
      :align: center
      :alt: PINN_Reservoir_Diffusivity.png
   


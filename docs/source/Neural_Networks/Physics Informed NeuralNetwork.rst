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

   // Compute exact partial derivative dy/dx (nest calls for higher-order derivatives)
   torch.Tensor dydx = NeuralNet.ComputeGrad(torch.Tensor y, torch.Tensor x);
  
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
   


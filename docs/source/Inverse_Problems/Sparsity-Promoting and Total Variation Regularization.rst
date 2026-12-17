Sparsity-Promoting and Total Variation Regularization
=====================================================


3. Sparsity-Promoting and Total Variation Regularization
--------------------------------------------------------

Quadratic Tikhonov penalties (:math:`\|L x\|_2^2`) penalize large jumps heavily, which smears sharp discontinuities, edges, and localized spikes across neighboring grid cells.
When the true physical model is **sparse** (such as isolated point sources) or **piecewise constant** (such as geological strata or fault blocks), non-quadratic :math:`L_1` and Total Variation penalties preserve sharp interfaces cleanly.

Mathematical Foundation

**1. L₁ Sparsity Regularization (Basis Pursuit Denoising / Lasso)**
Replacing the squared :math:`L_2` norm with the :math:`L_1` norm :math:`\|x\|_1 = \sum_{i=1}^n |x_i|` promotes exact zeros in the recovered parameter vector:

.. math::

   x_{L_1} = \arg\min_{x} \left\{ \frac{1}{2}\|A x - b_{\text{obs}}\|_2^2 + \lambda \|x\|_1 \right\}


**2. Total Variation (TV) Regularization**
Applying the :math:`L_1` penalty to the discrete spatial gradient :math:`D_1 x` penalizes total jump oscillation without penalizing steepness at a single edge:

.. math::

   x_{\text{TV}} = \arg\min_{x} \left\{ \frac{1}{2}\|A x - b_{\text{obs}}\|_2^2 + \lambda \sum_{i=1}^{n-1} \sqrt{(x_{i+1} - x_i)^2 + \beta^2} \right\}

where :math:`\beta > 0` (e.g., :math:`\beta = 10^{-5}`) is a small Charbonnier smoothing parameter ensuring differentiability at zero jumps.

**3. Iteratively Reweighted Least Squares (IRLS)**
Both :math:`L_1` (:math:`L = I`) and smoothed TV (:math:`L = D_1`) problems can be solved by solving a sequence of weighted :math:`L_2` Tikhonov subproblems where the diagonal weight matrix :math:`W^{(k)}` updates at each iteration :math:`k`:

.. math::

   W_{ii}^{(k)} = \frac{1}{\sqrt{\left(L x^{(k)}\right)_i^2 + \beta^2}}, \qquad
   \left(A^T A + \lambda L^T W^{(k)} L\right) x^{(k+1)} = A^T b_{\text{obs}}


---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Blocky Layer Reconstruction via Total Variation IRLS

   Reconstruct a piecewise-constant layered profile containing sharp step discontinuities from blurred, noisy measurements:
   
   
   .. code-block:: csharp
   
      int n = 80;
      ColVec xGrid = Linspace(0, 1, n);
      double h = 1.0 / (n - 1);
   
      // Build Gaussian blurring operator A
      var (Xi, Xj) = Meshgrid(xGrid);
      Matrix A = h * Exp(-((Xi - Xj) / 0.05).Pow(2)) / (0.05 * Sqrt(pi));
   
      // Piecewise-constant blocky truth using logical indexing
      ColVec xTrue = Zeros(n);
      xTrue[(xGrid > 0.2) & (xGrid < 0.45)] = 2.0;
      xTrue[(xGrid >= 0.45) & (xGrid < 0.75)] = 0.8;
   
      ColVec RandomNoise = Randn(n);
      ColVec bNoisy = A * xTrue + 0.015 * RandomNoise;
   
      // First-difference operator D1 via Diff(Eye(n))
      Matrix D1 = Diff(Eye(n));
   
      // Solve TV regularization via 15 iterations of IRLS
      double lambda = 5e-4, beta = 1e-5;
      ColVec xTV = Zeros(n);
      Matrix AtA = A.T * A;
      ColVec Atb = A.T * bNoisy;
   
      for (int iter = 0; iter < 15; iter++)
      {
          ColVec dx = D1 * xTV;
          Matrix W = Diag(1.0 / Sqrt(dx.Pow(2) + beta * beta));
          xTV = Mldivide(AtA + lambda * (D1.T * W * D1), Atb);
      }
   
      Plot(xGrid, xTrue, "k--");
      HoldOn();
      Plot(xGrid, xTV, "r-");
      Legend(["True Blocky Profile", "Total Variation (IRLS)"]);
      Title("Edge-Preserving Total Variation Inversion");
      Xlabel("Spatial Position x");
      Ylabel("Property Value");
      HoldOff();
   


.. admonition:: Example 2 :  Sparse Impulse Deconvolution via Box-Constrained L₁ Optimization (Fmincon)

   Recover sparse non-negative arrival spikes using :math:`x \ge 0` inside ``Fmincon`` (for general signed signals, split :math:`x = x^+ - x^-` with :math:`x^+, x^- \ge 0` and :math:`\|x\|_1 = \sum (x_i^+ + x_i^-)`):
   
   
   .. code-block:: csharp
   
      int n = 50;
      ColVec xSparseTrue = Zeros(n);
      xSparseTrue[10] = 3.5;
      xSparseTrue[28] = 2.0;
      xSparseTrue[41] = 4.2;
   
      Matrix A = Randn(30, n); A /= Sqrt(30.0);
      ColVec RandomNoise = Randn(30);
      ColVec bObs = A * xSparseTrue + 0.05 * RandomNoise;
   
      double lam = 0.15;
      Func<ColVec, double> obj = x => 0.5 * Pow((A * x - bObs).Norm(), 2) + lam * Sum(x);
   
      // Non-negativity lower bound lb = 0 enforces |x_i| = x_i
      var Output = Bfgs(obj, Zeros(n), lb: Zeros(n));
      ColVec xEst = Output.x;
   
      Console.WriteLine($"Recovered spike at index 10: {xEst[10]:F3} (true: 3.500)");
      Console.WriteLine($"Recovered spike at index 28: {xEst[28]:F3} (true: 2.000)");
      Console.WriteLine($"Recovered spike at index 41: {xEst[41]:F3} (true: 4.200)");
   
   
   

Ouput

   
   .. terminal::
   
      ⚠️ Runtime Error: Illegal value at parameter 4


3. Sparsity-Promoting and Total Variation Regularization
--------------------------------------------------------

Quadratic Tikhonov penalties (:math:`\|L x\|_2^2`) penalize large jumps heavily, which smears sharp discontinuities, edges, and localized spikes across neighboring grid cells.
When the true physical model is **sparse** (such as isolated point sources) or **piecewise constant** (such as geological strata or fault blocks), non-quadratic :math:`L_1` and Total Variation penalties preserve sharp interfaces cleanly.

Mathematical Foundation

**1. L₁ Sparsity Regularization (Basis Pursuit Denoising / Lasso)**
Replacing the squared :math:`L_2` norm with the :math:`L_1` norm :math:`\|x\|_1 = \sum_{i=1}^n |x_i|` promotes exact zeros in the recovered parameter vector:

.. math::

   x_{L_1} = \arg\min_{x} \left\{ \frac{1}{2}\|A x - b_{\text{obs}}\|_2^2 + \lambda \|x\|_1 \right\}


**2. Total Variation (TV) Regularization**
Applying the :math:`L_1` penalty to the discrete spatial gradient :math:`D_1 x` penalizes total jump oscillation without penalizing steepness at a single edge:

.. math::

   x_{\text{TV}} = \arg\min_{x} \left\{ \frac{1}{2}\|A x - b_{\text{obs}}\|_2^2 + \lambda \sum_{i=1}^{n-1} \sqrt{(x_{i+1} - x_i)^2 + \beta^2} \right\}

where :math:`\beta > 0` (e.g., :math:`\beta = 10^{-5}`) is a small Charbonnier smoothing parameter ensuring differentiability at zero jumps.

**3. Iteratively Reweighted Least Squares (IRLS)**
Both :math:`L_1` (:math:`L = I`) and smoothed TV (:math:`L = D_1`) problems can be solved by solving a sequence of weighted :math:`L_2` Tikhonov subproblems where the diagonal weight matrix :math:`W^{(k)}` updates at each iteration :math:`k`:

.. math::

   W_{ii}^{(k)} = \frac{1}{\sqrt{\left(L x^{(k)}\right)_i^2 + \beta^2}}, \qquad
   \left(A^T A + \lambda L^T W^{(k)} L\right) x^{(k+1)} = A^T b_{\text{obs}}


---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Blocky Layer Reconstruction via Total Variation IRLS

   Reconstruct a piecewise-constant layered profile containing sharp step discontinuities from blurred, noisy measurements:
   
   
   .. code-block:: csharp
   
      int n = 80;
      ColVec xGrid = Linspace(0, 1, n);
      double h = 1.0 / (n - 1);
   
      // Build Gaussian blurring operator A
      var (Xi, Xj) = Meshgrid(xGrid);
      Matrix A = h * Exp(-((Xi - Xj) / 0.05).Pow(2)) / (0.05 * Sqrt(pi));
   
      // Piecewise-constant blocky truth using logical indexing
      ColVec xTrue = Zeros(n);
      xTrue[(xGrid > 0.2) & (xGrid < 0.45)] = 2.0;
      xTrue[(xGrid >= 0.45) & (xGrid < 0.75)] = 0.8;
   
      ColVec RandomNoise = Randn(n);
      ColVec bNoisy = A * xTrue + 0.015 * RandomNoise;
   
      // First-difference operator D1 via Diff(Eye(n))
      Matrix D1 = Diff(Eye(n));
   
      // Solve TV regularization via 15 iterations of IRLS
      double lambda = 5e-4, beta = 1e-5;
      ColVec xTV = Zeros(n);
      Matrix AtA = A.T * A;
      ColVec Atb = A.T * bNoisy;
   
      for (int iter = 0; iter < 15; iter++)
      {
          ColVec dx = D1 * xTV;
          Matrix W = Diag(1.0 / Sqrt(dx.Pow(2) + beta * beta));
          xTV = Mldivide(AtA + lambda * (D1.T * W * D1), Atb);
      }
   
      Plot(xGrid, xTrue, "k--");
      HoldOn();
      Plot(xGrid, xTV, "r-");
      Legend(["True Blocky Profile", "Total Variation (IRLS)"]);
      Title("Edge-Preserving Total Variation Inversion");
      Xlabel("Spatial Position x");
      Ylabel("Property Value");
      HoldOff();
   


.. admonition:: Example 2 :  Sparse Impulse Deconvolution via Box-Constrained L₁ Optimization (Fmincon)

   Recover sparse non-negative arrival spikes using :math:`x \ge 0` inside ``Fmincon`` (for general signed signals, split :math:`x = x^+ - x^-` with :math:`x^+, x^- \ge 0` and :math:`\|x\|_1 = \sum (x_i^+ + x_i^-)`):
   
   
   .. code-block:: csharp
   
      int n = 50;
      ColVec xSparseTrue = Zeros(n);
      xSparseTrue[10] = 3.5;
      xSparseTrue[28] = 2.0;
      xSparseTrue[41] = 4.2;
   
      Matrix A = Randn(30, n); A /= Sqrt(30.0);
      ColVec RandomNoise = Randn(30);
      ColVec bObs = A * xSparseTrue + 0.05 * RandomNoise;
   
      double lam = 0.15;
      Func<ColVec, double> obj = x => 0.5 * Pow((A * x - bObs).Norm(), 2) + lam * Sum(x);
   
      // Non-negativity lower bound lb = 0 enforces |x_i| = x_i
      var Output = Bfgs(obj, Zeros(n), lb: Zeros(n));
      ColVec xEst = Output.x;
   
      Console.WriteLine($"Recovered spike at index 10: {xEst[10]:F3} (true: 3.500)");
      Console.WriteLine($"Recovered spike at index 28: {xEst[28]:F3} (true: 2.000)");
      Console.WriteLine($"Recovered spike at index 41: {xEst[41]:F3} (true: 4.200)");
   
   
   

Ouput

   
   .. terminal::
   
      ⚠️ Runtime Error: Illegal value at parameter 4


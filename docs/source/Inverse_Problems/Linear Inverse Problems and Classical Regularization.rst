Linear Inverse Problems and Classical Regularization
====================================================


2. Linear Inverse Problems and Classical Regularization
-------------------------------------------------------

To stabilize an ill-posed linear system :math:`A x \approx b_{\text{obs}}`, **regularization** replaces the unstable inverse operator with a family of nearby bounded operators parameterized by a regularization parameter that balances data fidelity against solution regularity.

Mathematical Foundation

**1. Truncated Singular Value Decomposition (TSVD)**
TSVD suppresses noise amplification by discarding all singular components beyond a truncation index :math:`k < r` where :math:`\sigma_i` drops below the noise floor:

.. math::

   x_k = \sum_{i=1}^{k} \frac{u_i^T b_{\text{obs}}}{\sigma_i} v_i


**2. Tikhonov Regularization (L₂ Penalized Least Squares)**
Instead of an abrupt spectral cutoff, Tikhonov regularization minimizes a weighted combination of the residual norm and a penalty seminorm :math:`\|L(x - x_0)\|_2^2`:

.. math::

   x_\lambda = \arg\min_{x} \left\{ \|A x - b_{\text{obs}}\|_2^2 + \lambda^2 \|L (x - x_0)\|_2^2 \right\}

where :math:`\lambda > 0` is the regularization parameter, :math:`x_0` is an optional prior reference model, and :math:`L` is a regularization operator:
* **Zeroth-order (:math:`L = I`):** Penalizes solution energy/amplitude (ridge regression).
* **First-order (:math:`L = D_1`):** Finite-difference first derivative operator penalizing steep slopes.
* **Second-order (:math:`L = D_2`):** Finite-difference Laplacian operator enforcing curvature smoothness.

Setting the gradient to zero yields the symmetric positive-definite augmented normal equations (or equivalent stacked linear least-squares system):

.. math::

   \left(A^T A + \lambda^2 L^T L\right) x_\lambda = A^T b_{\text{obs}} + \lambda^2 L^T L x_0 \quad \Longleftrightarrow \quad
   \begin{bmatrix} A \\ \lambda L \end{bmatrix} x_\lambda \approx \begin{bmatrix} b_{\text{obs}} \\ \lambda L x_0 \end{bmatrix}


**3. Selecting the Regularization Parameter (:math:`\lambda`)**
* **L-Curve Criterion:** Plotting :math:`\log \|L x_\lambda\|_2` against :math:`\log \|A x_\lambda - b_{\text{obs}}\|_2` across a range of :math:`\lambda` values produces a characteristic L-shaped curve. The optimal :math:`\lambda^*` sits at the corner of maximum curvature, balancing under-smoothing (noise domination) and over-smoothing (regularization bias).
* **Morozov's Discrepancy Principle:** When the noise variance :math:`\delta = \|\eta\|_2` is known, choose :math:`\lambda` such that the residual norm matches the noise level: :math:`\|A x_\lambda - b_{\text{obs}}\|_2 \approx \tau \delta` with :math:`\tau \approx 1.05`.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Second-Order Tikhonov Regularization via Stacked Least Squares

   Recover a smooth 1D signal from blurred, noisy observations using the second-derivative smoothness operator :math:`L = D_2`:
   
   
   .. code-block:: csharp
   
      int n = 50;
      ColVec xGrid = Linspace(0, 1, n);
      double h = 1.0 / (n - 1);
   
      // Gaussian blurring forward operator
      var (Xi, Xj) = Meshgrid(xGrid);
      Matrix A = (12.5 * h / Sqrt(pi)) * Exp(-(12.5 * (Xi - Xj)).Pow(2));
      ColVec xTrue = Sin(pi * xGrid) + 0.5 * Sin(3 * pi * xGrid);
      ColVec noise = Randn(n);
      ColVec bNoisy = A * xTrue + 0.02 * noise;
   
      // Build second-derivative finite-difference matrix D2 of size (n-2) x n
      ColVec c = Ones(n - 2);
      Matrix D2 = Diag(c) + Diag(-2*c, 1) + Diag(c, 2);
   
      double lambda = 0.05;
      // Solve stacked least-squares problem: [A; lambda * D2] * x = [bNoisy; 0]
      Matrix A_aug = Vcat(A, lambda * D2);
      ColVec b_aug = Vcat(bNoisy, Zeros(n - 2));
      ColVec xReg = Mldivide(A_aug, b_aug);
   
      Console.WriteLine($"Smooth Tikhonov Relative Error: {(xReg - xTrue).Norm() / xTrue.Norm():F4}");
   
      Plot(xGrid, xTrue, "k--");
      HoldOn();
      Plot(xGrid, xReg, "b-o");
      Legend(["True Signal", "Tikhonov Regularized (D2)"]);
      Title("Second-Order Tikhonov Deconvolution");
      HoldOff();
   
   
   

Ouput

   
   .. terminal::
   
      ⚠️ Runtime Error: Matrices dimensions must be the same


.. admonition:: Example 2 :  L-Curve Sweep for Optimal Regularization Parameter Selection

   Sweep :math:`\lambda` logarithmically from :math:`10^{-5}` to :math:`10^0` and plot the L-curve to locate the optimal trade-off corner:
   
   
   .. code-block:: csharp
   
      int n = 50;
      ColVec xGrid = Linspace(0, 1, n);
      double h = 1.0 / (n - 1);
   
      Matrix A = Zeros(n, n);
      for (int i = 0; i < n; i++)
          for (int j = 0; j < n; j++)
              A[i, j] = h * Exp(-Pow((xGrid[i] - xGrid[j]) / 0.08, 2)) / (0.08 * Sqrt(pi));
   
      ColVec xTrue = Sin(pi * xGrid) + 0.5 * Sin(3 * pi * xGrid);
      ColVec noise = Randn(n);
      ColVec bNoisy = A * xTrue + 0.02 * noise;
   
      Matrix D2 = Zeros(n - 2, n);
      for (int i = 0; i < n - 2; i++)
      {
          D2[i, i] = 1.0;
          D2[i, i + 1] = -2.0;
          D2[i, i + 2] = 1.0;
      }
   
      ColVec lambdas = Logspace(-5, 0, 30);
      ColVec resNorms = Zeros(30);
      ColVec solNorms = Zeros(30);
   
      for (int k = 0; k < 30; k++)
      {
          double lam = lambdas[k];
          ColVec xk = Mldivide(Vcat(A, lam * D2), Vcat(bNoisy, Zeros(n - 2)));
          resNorms[k] = (A * xk - bNoisy).Norm();
          solNorms[k] = (D2 * xk).Norm();
      }
   
      LogLog(resNorms, solNorms, "b-o");
      Legend(["L-Curve Trajectory"]);
      Xlabel("Residual Norm ||A x - b||_2");
      Ylabel("Seminorm ||D2 x||_2");
      Title("Tikhonov L-Curve");
   


2. Linear Inverse Problems and Classical Regularization
-------------------------------------------------------

To stabilize an ill-posed linear system :math:`A x \approx b_{\text{obs}}`, **regularization** replaces the unstable inverse operator with a family of nearby bounded operators parameterized by a regularization parameter that balances data fidelity against solution regularity.

Mathematical Foundation

**1. Truncated Singular Value Decomposition (TSVD)**
TSVD suppresses noise amplification by discarding all singular components beyond a truncation index :math:`k < r` where :math:`\sigma_i` drops below the noise floor:

.. math::

   x_k = \sum_{i=1}^{k} \frac{u_i^T b_{\text{obs}}}{\sigma_i} v_i


**2. Tikhonov Regularization (L₂ Penalized Least Squares)**
Instead of an abrupt spectral cutoff, Tikhonov regularization minimizes a weighted combination of the residual norm and a penalty seminorm :math:`\|L(x - x_0)\|_2^2`:

.. math::

   x_\lambda = \arg\min_{x} \left\{ \|A x - b_{\text{obs}}\|_2^2 + \lambda^2 \|L (x - x_0)\|_2^2 \right\}

where :math:`\lambda > 0` is the regularization parameter, :math:`x_0` is an optional prior reference model, and :math:`L` is a regularization operator:
* **Zeroth-order (:math:`L = I`):** Penalizes solution energy/amplitude (ridge regression).
* **First-order (:math:`L = D_1`):** Finite-difference first derivative operator penalizing steep slopes.
* **Second-order (:math:`L = D_2`):** Finite-difference Laplacian operator enforcing curvature smoothness.

Setting the gradient to zero yields the symmetric positive-definite augmented normal equations (or equivalent stacked linear least-squares system):

.. math::

   \left(A^T A + \lambda^2 L^T L\right) x_\lambda = A^T b_{\text{obs}} + \lambda^2 L^T L x_0 \quad \Longleftrightarrow \quad
   \begin{bmatrix} A \\ \lambda L \end{bmatrix} x_\lambda \approx \begin{bmatrix} b_{\text{obs}} \\ \lambda L x_0 \end{bmatrix}


**3. Selecting the Regularization Parameter (:math:`\lambda`)**
* **L-Curve Criterion:** Plotting :math:`\log \|L x_\lambda\|_2` against :math:`\log \|A x_\lambda - b_{\text{obs}}\|_2` across a range of :math:`\lambda` values produces a characteristic L-shaped curve. The optimal :math:`\lambda^*` sits at the corner of maximum curvature, balancing under-smoothing (noise domination) and over-smoothing (regularization bias).
* **Morozov's Discrepancy Principle:** When the noise variance :math:`\delta = \|\eta\|_2` is known, choose :math:`\lambda` such that the residual norm matches the noise level: :math:`\|A x_\lambda - b_{\text{obs}}\|_2 \approx \tau \delta` with :math:`\tau \approx 1.05`.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Second-Order Tikhonov Regularization via Stacked Least Squares

   Recover a smooth 1D signal from blurred, noisy observations using the second-derivative smoothness operator :math:`L = D_2`:
   
   
   .. code-block:: csharp
   
      int n = 50;
      ColVec xGrid = Linspace(0, 1, n);
      double h = 1.0 / (n - 1);
   
      // Gaussian blurring forward operator
      var (Xi, Xj) = Meshgrid(xGrid);
      Matrix A = (12.5 * h / Sqrt(pi)) * Exp(-(12.5 * (Xi - Xj)).Pow(2));
      ColVec xTrue = Sin(pi * xGrid) + 0.5 * Sin(3 * pi * xGrid);
      ColVec noise = Randn(n);
      ColVec bNoisy = A * xTrue + 0.02 * noise;
   
      // Build second-derivative finite-difference matrix D2 of size (n-2) x n
      ColVec c = Ones(n - 2);
      Matrix D2 = Diag(c) + Diag(-2*c, 1) + Diag(c, 2);
   
      double lambda = 0.05;
      // Solve stacked least-squares problem: [A; lambda * D2] * x = [bNoisy; 0]
      Matrix A_aug = Vcat(A, lambda * D2);
      ColVec b_aug = Vcat(bNoisy, Zeros(n - 2));
      ColVec xReg = Mldivide(A_aug, b_aug);
   
      Console.WriteLine($"Smooth Tikhonov Relative Error: {(xReg - xTrue).Norm() / xTrue.Norm():F4}");
   
      Plot(xGrid, xTrue, "k--");
      HoldOn();
      Plot(xGrid, xReg, "b-o");
      Legend(["True Signal", "Tikhonov Regularized (D2)"]);
      Title("Second-Order Tikhonov Deconvolution");
      HoldOff();
   
   
   

Ouput

   
   .. terminal::
   
      ⚠️ Runtime Error: Matrices dimensions must be the same


.. admonition:: Example 2 :  L-Curve Sweep for Optimal Regularization Parameter Selection

   Sweep :math:`\lambda` logarithmically from :math:`10^{-5}` to :math:`10^0` and plot the L-curve to locate the optimal trade-off corner:
   
   
   .. code-block:: csharp
   
      int n = 50;
      ColVec xGrid = Linspace(0, 1, n);
      double h = 1.0 / (n - 1);
   
      Matrix A = Zeros(n, n);
      for (int i = 0; i < n; i++)
          for (int j = 0; j < n; j++)
              A[i, j] = h * Exp(-Pow((xGrid[i] - xGrid[j]) / 0.08, 2)) / (0.08 * Sqrt(pi));
   
      ColVec xTrue = Sin(pi * xGrid) + 0.5 * Sin(3 * pi * xGrid);
      ColVec noise = Randn(n);
      ColVec bNoisy = A * xTrue + 0.02 * noise;
   
      Matrix D2 = Zeros(n - 2, n);
      for (int i = 0; i < n - 2; i++)
      {
          D2[i, i] = 1.0;
          D2[i, i + 1] = -2.0;
          D2[i, i + 2] = 1.0;
      }
   
      ColVec lambdas = Logspace(-5, 0, 30);
      ColVec resNorms = Zeros(30);
      ColVec solNorms = Zeros(30);
   
      for (int k = 0; k < 30; k++)
      {
          double lam = lambdas[k];
          ColVec xk = Mldivide(Vcat(A, lam * D2), Vcat(bNoisy, Zeros(n - 2)));
          resNorms[k] = (A * xk - bNoisy).Norm();
          solNorms[k] = (D2 * xk).Norm();
      }
   
      LogLog(resNorms, solNorms, "b-o");
      Legend(["L-Curve Trajectory"]);
      Xlabel("Residual Norm ||A x - b||_2");
      Ylabel("Seminorm ||D2 x||_2");
      Title("Tikhonov L-Curve");
   


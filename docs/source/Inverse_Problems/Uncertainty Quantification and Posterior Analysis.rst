Uncertainty Quantification and Posterior Analysis
=================================================


6. Uncertainty Quantification and Posterior Analysis
----------------------------------------------------

Recovering a single point estimate :math:`\hat{m}` is rarely sufficient in scientific and engineering decision-making; we also need to know **how reliable** each recovered parameter is and **how much spatial smearing** the regularization introduces.

Mathematical Foundation

**1. Posterior Covariance Matrix and Confidence Intervals**
Under Gaussian measurement noise :math:`\eta \sim \mathcal{N}(0, \sigma^2 I)` and Gaussian prior :math:`m \sim \mathcal{N}(m_{\text{prior}}, \lambda^{-2} (L^T L)^{-1})`, the linearized posterior distribution around the MAP estimate :math:`\hat{m}` is Gaussian with covariance matrix:

.. math::

   \text{Cov}(\hat{m}) \approx \hat{\sigma}^2 \left(J^T J + \lambda^2 L^T L\right)^{-1}, \qquad
   \hat{\sigma}^2 = \frac{\|\mathcal{G}(\hat{m}) - d_{\text{obs}}\|_2^2}{N_{\text{obs}} - \text{df}_{\text{eff}}}

where :math:`\text{df}_{\text{eff}} = \text{tr}\left(J (J^T J + \lambda^2 L^T L)^{-1} J^T\right)` is the effective degrees of freedom.
The :math:`95\%` marginal confidence interval for parameter :math:`\hat{m}_j` is :math:`\hat{m}_j \pm 1.96 \sqrt{\text{Cov}(\hat{m})_{jj}}`.

**2. The Model Resolution Matrix**
Substituting noise-free data :math:`d = J m_{\text{true}}` into the regularized linear estimator reveals the relationship between the estimated model and the true underlying model:

.. math::

   \hat{m} = R \, m_{\text{true}}, \qquad R = \left(J^T J + \lambda^2 L^T L\right)^{-1} J^T J

* When :math:`R = I`, every parameter is resolved independently with zero smearing.
* In ill-posed problems, rows of :math:`R` act as averaging kernels (point-spread functions): a wide peak in row :math:`j` indicates that neighboring grid blocks cannot be distinguished independently.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Computing Parameter Uncertainty Bounds and Correlation Matrix

   Quantify standard errors, :math:`95\%` confidence intervals, and parameter correlations for a regularized inverse model:
   
   
   .. code-block:: csharp
   
      int mObs = 40, p = 3;
      Matrix J = Randn(mObs, p);
      ColVec colNoise = Randn(mObs);
      J[.., 1] = J[.., 0] + 0.15 * colNoise; // Introduce collinearity between m0 and m1
   
      Matrix L = Eye(p);
      double lambda = 0.1;
      ColVec resNoise = Randn(mObs);
      ColVec r = 0.05 * resNoise;
   
      Matrix H = J.T * J + (lambda * lambda) * (L.T * L);
      Matrix Hinv = Pow(H, -1);
   
      // Effective degrees of freedom and residual variance
      double dfEff = Diag(J * Hinv * J.T).Sum();
      double rNorm = r.Norm();
      double sigma2 = (rNorm * rNorm) / (mObs - dfEff);
   
      // Posterior covariance and standard errors
      Matrix Cov = sigma2 * Hinv;
      ColVec stdErr = Sqrt(Diag(Cov));
   
      for (int j = 0; j < p; j++)
          Console.WriteLine($"Param {j}: +/- {1.96 * stdErr[j]:F4} (95% CI)");
   
      // Normalize Cov to Pearson correlation matrix
      Matrix Corr = Cov.Div(stdErr * stdErr.T);
      Console.WriteLine("Posterior Correlation Matrix:");
      Console.WriteLine(Corr);
   
   
   

Ouput

   
   .. terminal::
   
      Param 0: +/- 0.0968 (95% CI)
      Param 1: +/- 0.0975 (95% CI)
      Param 2: +/- 0.0144 (95% CI)
      Posterior Correlation Matrix:
      
         1.0000   -0.9895   -0.0127
        -0.9895    1.0000    0.0137
        -0.0127    0.0137    1.0000
      


.. admonition:: Example 2 :  Visualizing the Model Resolution Matrix and Averaging Kernels

   Compute the resolution matrix :math:`R = (A^T A + \lambda^2 D_2^T D_2)^{-1} A^T A` for a 1D blurring operator and inspect its row averaging kernels:
   
   
   .. code-block:: csharp
   
      int n = 40, m = n - 2;
      ColVec xGrid = Linspace(0, 1, n);
      double h = 1.0 / (n - 1);
   
      var (Xi, Xj) = Meshgrid(xGrid);
      Matrix A = 12.5 * h/Sqrt(pi) * Exp(-((Xi - Xj) / 0.08).Pow(2));
      
      Matrix D2 = Zeros(m, n);
      D2[(0..).Step(m + 1)] = 1;
      D2[(m..).Step(m + 1)] = -2;
      D2[((2 * m)..).Step(m + 1)] = 1;
   
      double lambda = 0.05;
      Matrix AtA = A.T * A;
      Matrix R = Mldivide(AtA + (lambda * lambda) * (D2.T * D2), AtA);
   
      // Extract rows as ColVec and plot averaging kernels for center vs boundary cells
      ColVec centerKernel = R[20, ..].T;
      ColVec boundaryKernel = R[2, ..].T;
   
      Plot(xGrid, centerKernel, "b-");
      HoldOn();
      Plot(xGrid, boundaryKernel, "r--");
      Legend(["Center Averaging Kernel (i=20)", "Boundary Averaging Kernel (i=2)"]);
      Title("Model Resolution Matrix Rows");
      HoldOff();
   


6. Uncertainty Quantification and Posterior Analysis
----------------------------------------------------

Recovering a single point estimate :math:`\hat{m}` is rarely sufficient in scientific and engineering decision-making; we also need to know **how reliable** each recovered parameter is and **how much spatial smearing** the regularization introduces.

Mathematical Foundation

**1. Posterior Covariance Matrix and Confidence Intervals**
Under Gaussian measurement noise :math:`\eta \sim \mathcal{N}(0, \sigma^2 I)` and Gaussian prior :math:`m \sim \mathcal{N}(m_{\text{prior}}, \lambda^{-2} (L^T L)^{-1})`, the linearized posterior distribution around the MAP estimate :math:`\hat{m}` is Gaussian with covariance matrix:

.. math::

   \text{Cov}(\hat{m}) \approx \hat{\sigma}^2 \left(J^T J + \lambda^2 L^T L\right)^{-1}, \qquad
   \hat{\sigma}^2 = \frac{\|\mathcal{G}(\hat{m}) - d_{\text{obs}}\|_2^2}{N_{\text{obs}} - \text{df}_{\text{eff}}}

where :math:`\text{df}_{\text{eff}} = \text{tr}\left(J (J^T J + \lambda^2 L^T L)^{-1} J^T\right)` is the effective degrees of freedom.
The :math:`95\%` marginal confidence interval for parameter :math:`\hat{m}_j` is :math:`\hat{m}_j \pm 1.96 \sqrt{\text{Cov}(\hat{m})_{jj}}`.

**2. The Model Resolution Matrix**
Substituting noise-free data :math:`d = J m_{\text{true}}` into the regularized linear estimator reveals the relationship between the estimated model and the true underlying model:

.. math::

   \hat{m} = R \, m_{\text{true}}, \qquad R = \left(J^T J + \lambda^2 L^T L\right)^{-1} J^T J

* When :math:`R = I`, every parameter is resolved independently with zero smearing.
* In ill-posed problems, rows of :math:`R` act as averaging kernels (point-spread functions): a wide peak in row :math:`j` indicates that neighboring grid blocks cannot be distinguished independently.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Computing Parameter Uncertainty Bounds and Correlation Matrix

   Quantify standard errors, :math:`95\%` confidence intervals, and parameter correlations for a regularized inverse model:
   
   
   .. code-block:: csharp
   
      int mObs = 40, p = 3;
      Matrix J = Randn(mObs, p);
      ColVec colNoise = Randn(mObs);
      J[.., 1] = J[.., 0] + 0.15 * colNoise; // Introduce collinearity between m0 and m1
   
      Matrix L = Eye(p);
      double lambda = 0.1;
      ColVec resNoise = Randn(mObs);
      ColVec r = 0.05 * resNoise;
   
      Matrix H = J.T * J + (lambda * lambda) * (L.T * L);
      Matrix Hinv = Pow(H, -1);
   
      // Effective degrees of freedom and residual variance
      double dfEff = Diag(J * Hinv * J.T).Sum();
      double rNorm = r.Norm();
      double sigma2 = (rNorm * rNorm) / (mObs - dfEff);
   
      // Posterior covariance and standard errors
      Matrix Cov = sigma2 * Hinv;
      ColVec stdErr = Sqrt(Diag(Cov));
   
      for (int j = 0; j < p; j++)
          Console.WriteLine($"Param {j}: +/- {1.96 * stdErr[j]:F4} (95% CI)");
   
      // Normalize Cov to Pearson correlation matrix
      Matrix Corr = Cov.Div(stdErr * stdErr.T);
      Console.WriteLine("Posterior Correlation Matrix:");
      Console.WriteLine(Corr);
   
   
   

Ouput

   
   .. terminal::
   
      Param 0: +/- 0.0968 (95% CI)
      Param 1: +/- 0.0975 (95% CI)
      Param 2: +/- 0.0144 (95% CI)
      Posterior Correlation Matrix:
      
         1.0000   -0.9895   -0.0127
        -0.9895    1.0000    0.0137
        -0.0127    0.0137    1.0000
      


.. admonition:: Example 2 :  Visualizing the Model Resolution Matrix and Averaging Kernels

   Compute the resolution matrix :math:`R = (A^T A + \lambda^2 D_2^T D_2)^{-1} A^T A` for a 1D blurring operator and inspect its row averaging kernels:
   
   
   .. code-block:: csharp
   
      int n = 40, m = n - 2;
      ColVec xGrid = Linspace(0, 1, n);
      double h = 1.0 / (n - 1);
   
      var (Xi, Xj) = Meshgrid(xGrid);
      Matrix A = 12.5 * h/Sqrt(pi) * Exp(-((Xi - Xj) / 0.08).Pow(2));
      
      Matrix D2 = Zeros(m, n);
      D2[(0..).Step(m + 1)] = 1;
      D2[(m..).Step(m + 1)] = -2;
      D2[((2 * m)..).Step(m + 1)] = 1;
   
      double lambda = 0.05;
      Matrix AtA = A.T * A;
      Matrix R = Mldivide(AtA + (lambda * lambda) * (D2.T * D2), AtA);
   
      // Extract rows as ColVec and plot averaging kernels for center vs boundary cells
      ColVec centerKernel = R[20, ..].T;
      ColVec boundaryKernel = R[2, ..].T;
   
      Plot(xGrid, centerKernel, "b-");
      HoldOn();
      Plot(xGrid, boundaryKernel, "r--");
      Legend(["Center Averaging Kernel (i=20)", "Boundary Averaging Kernel (i=2)"]);
      Title("Model Resolution Matrix Rows");
      HoldOff();
   


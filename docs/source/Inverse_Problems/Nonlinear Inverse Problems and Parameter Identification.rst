Nonlinear Inverse Problems and Parameter Identification
=======================================================


4. Nonlinear Inverse Problems and Parameter Identification
----------------------------------------------------------

When the forward physics :math:`\mathcal{G}(m)` depends nonlinearly on the unknown model parameters :math:`m \in \mathbb{R}^p`, the inverse problem becomes a regularized nonlinear optimization problem:

.. math::

   \min_{m \in \mathcal{C}} \; \Phi(m) = \frac{1}{2} \|\mathcal{G}(m) - d_{\text{obs}}\|_2^2 + \frac{\lambda^2}{2} \|L(m - m_{\text{prior}})\|_2^2

where :math:`\mathcal{C}` encodes physical constraints (such as positivity :math:`m_i > 0` or upper/lower engineering bounds).

Mathematical Foundation

**1. Gauss-Newton and Levenberg-Marquardt Iteration**
Linearizing the residual :math:`r(m) = \mathcal{G}(m) - d_{\text{obs}}` around the current iterate :math:`m_k` using the **sensitivity (Jacobian) matrix** :math:`J_{ij}(m_k) = \frac{\partial \mathcal{G}_i}{\partial m_j}(m_k)`:

.. math::

   \mathcal{G}(m_k + \Delta m) \approx \mathcal{G}(m_k) + J_k \Delta m

yields the regularized Gauss-Newton step update:

.. math::

   \left(J_k^T J_k + \lambda^2 L^T L + \mu_k I\right) \Delta m = -J_k^T r(m_k) - \lambda^2 L^T L (m_k - m_{\text{prior}})

where :math:`\mu_k \ge 0` is the Levenberg-Marquardt trust-region damping parameter.

**2. Parameter Identifiability and Collinearity**
Even in low-dimensional nonlinear models, two parameters may trade off against one another (e.g., product :math:`k \cdot h` in reservoir transmissibility or pre-exponential factor and activation energy in Arrhenius kinetics).
Inspecting the singular values of the sensitivity matrix :math:`J(m^*)` reveals unidentifiable parameter combinations corresponding to near-zero singular values.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Regularized Nonlinear Curve Inversion via Augmented Lsqcurvefit

   By stacking the prior penalty vector :math:`\lambda L (m - m_{\text{prior}})` onto the data residual vector, SepalSolver's ``Lsqcurvefit`` solves regularized nonlinear inverse problems directly:
   
   
   .. code-block:: csharp
   
      // Synthetic data from damped oscillatory model: y(t) = m0 * exp(-m1 * t) * cos(m2 * t)
      ColVec tData = Linspace(0, 5, 40);
      ColVec mTrue = [3.0, 0.6, 4.0];
      ColVec noise = Randn(40);
      ColVec yObs = mTrue[0] * Exp(-mTrue[1] * tData).Times(Cos(mTrue[2] * tData)) + 0.08 * noise;
   
      ColVec mPrior = [2.5, 0.5, 3.8];
      double lambda = 0.2;
   
      // Augmented forward model returning [G(m); lambda * (m - mPrior)]
      Func<ColVec, ColVec, ColVec> augModel = (m, t) =>
      {
          ColVec pred = m[0] * Exp(-m[1] * t).Times(Cos(m[2] * t));
          ColVec reg = lambda * (m - mPrior);
          return Vcat(pred, reg);
      };
   
      ColVec yAug = Vcat(yObs, Zeros(3));
      ColVec lb = [0.0, 0.0, 0.1];
      ColVec ub = [10.0, 5.0, 15.0];
   
      var Output = Lsqcurvefit(augModel, [1.5, 0.2, 3.0], tData, yAug, lb:lb, ub:ub);
      ColVec mEst = Output.x;
      Console.WriteLine($"Estimated parameters: [{mEst[0]:F3}, {mEst[1]:F3}, {mEst[2]:F3}]");
   
      ColVec yFit = mEst[0] * Exp(-mEst[1] * tData).Times(Cos(mEst[2] * tData));
      Plot(tData, yObs, "ko");
      HoldOn();
      Plot(tData, yFit, "r-");
      Legend(["Noisy Observations", "Regularized Fit"]);
      Title("Regularized Nonlinear Parameter Identification");
      HoldOff();
   
   
   

Ouput

   
   .. terminal::
   
      Estimated parameters: [3.043, 0.617, 3.990]


.. admonition:: Example 2 :  Cross-Well Seismic Travel-Time Tomography (Constrained Fmincon)

   Invert acoustic slowness :math:`s_j = 1 / v_j` across a :math:`4 \times 4` subsurface grid (16 cells) from 20 straight-ray travel-time measurements :math:`t_i = \sum_{j=1}^{16} L_{ij} s_j` subject to physical velocity bounds and smoothness regularization:
   
   
   .. code-block:: csharp
   
      int nRays = 20, nCells = 16;
      Matrix ray = Randn(nRays, nCells);
      Matrix L_ray = Abs(ray) * 15.0;               // Ray path lengths in meters
      ColVec sTrue = Repmat(4.0e-4, nCells);        // Background 2500 m/s
      sTrue[5] = 6.5e-4; sTrue[6] = 6.5e-4;         // Low-velocity anomaly zone
      ColVec noise = Randn(nRays);
      ColVec tObs = L_ray * sTrue + 1e-4 * noise;
   
      double lam = 1e-2;
      Func<ColVec, double> misfit = s =>
          0.5 * Pow((L_ray * s - tObs).Norm(), 2) + 0.5 * lam * Pow((s - 4.0e-4).Norm(), 2);
   
      ColVec lb = Repmat(1.5e-4, nCells),
             ub = Repmat(1.0e-3, nCells),
             sInit = Repmat(4.0e-4, nCells);
      var Output = Fmincon(misfit, sInit, lb: lb, ub: ub);
      ColVec sInv = Output.x;
      Console.WriteLine($"Anomaly cell 5 slowness: {sInv[5]:E3} s/m (true: 6.500E-04)");
   
   
   

Ouput

   
   .. terminal::
   
      Anomaly cell 5 slowness: 6.511E-004 s/m (true: 6.500E-04)


4. Nonlinear Inverse Problems and Parameter Identification
----------------------------------------------------------

When the forward physics :math:`\mathcal{G}(m)` depends nonlinearly on the unknown model parameters :math:`m \in \mathbb{R}^p`, the inverse problem becomes a regularized nonlinear optimization problem:

.. math::

   \min_{m \in \mathcal{C}} \; \Phi(m) = \frac{1}{2} \|\mathcal{G}(m) - d_{\text{obs}}\|_2^2 + \frac{\lambda^2}{2} \|L(m - m_{\text{prior}})\|_2^2

where :math:`\mathcal{C}` encodes physical constraints (such as positivity :math:`m_i > 0` or upper/lower engineering bounds).

Mathematical Foundation

**1. Gauss-Newton and Levenberg-Marquardt Iteration**
Linearizing the residual :math:`r(m) = \mathcal{G}(m) - d_{\text{obs}}` around the current iterate :math:`m_k` using the **sensitivity (Jacobian) matrix** :math:`J_{ij}(m_k) = \frac{\partial \mathcal{G}_i}{\partial m_j}(m_k)`:

.. math::

   \mathcal{G}(m_k + \Delta m) \approx \mathcal{G}(m_k) + J_k \Delta m

yields the regularized Gauss-Newton step update:

.. math::

   \left(J_k^T J_k + \lambda^2 L^T L + \mu_k I\right) \Delta m = -J_k^T r(m_k) - \lambda^2 L^T L (m_k - m_{\text{prior}})

where :math:`\mu_k \ge 0` is the Levenberg-Marquardt trust-region damping parameter.

**2. Parameter Identifiability and Collinearity**
Even in low-dimensional nonlinear models, two parameters may trade off against one another (e.g., product :math:`k \cdot h` in reservoir transmissibility or pre-exponential factor and activation energy in Arrhenius kinetics).
Inspecting the singular values of the sensitivity matrix :math:`J(m^*)` reveals unidentifiable parameter combinations corresponding to near-zero singular values.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Regularized Nonlinear Curve Inversion via Augmented Lsqcurvefit

   By stacking the prior penalty vector :math:`\lambda L (m - m_{\text{prior}})` onto the data residual vector, SepalSolver's ``Lsqcurvefit`` solves regularized nonlinear inverse problems directly:
   
   
   .. code-block:: csharp
   
      // Synthetic data from damped oscillatory model: y(t) = m0 * exp(-m1 * t) * cos(m2 * t)
      ColVec tData = Linspace(0, 5, 40);
      ColVec mTrue = [3.0, 0.6, 4.0];
      ColVec noise = Randn(40);
      ColVec yObs = mTrue[0] * Exp(-mTrue[1] * tData).Times(Cos(mTrue[2] * tData)) + 0.08 * noise;
   
      ColVec mPrior = [2.5, 0.5, 3.8];
      double lambda = 0.2;
   
      // Augmented forward model returning [G(m); lambda * (m - mPrior)]
      Func<ColVec, ColVec, ColVec> augModel = (m, t) =>
      {
          ColVec pred = m[0] * Exp(-m[1] * t).Times(Cos(m[2] * t));
          ColVec reg = lambda * (m - mPrior);
          return Vcat(pred, reg);
      };
   
      ColVec yAug = Vcat(yObs, Zeros(3));
      ColVec lb = [0.0, 0.0, 0.1];
      ColVec ub = [10.0, 5.0, 15.0];
   
      var Output = Lsqcurvefit(augModel, [1.5, 0.2, 3.0], tData, yAug, lb:lb, ub:ub);
      ColVec mEst = Output.x;
      Console.WriteLine($"Estimated parameters: [{mEst[0]:F3}, {mEst[1]:F3}, {mEst[2]:F3}]");
   
      ColVec yFit = mEst[0] * Exp(-mEst[1] * tData).Times(Cos(mEst[2] * tData));
      Plot(tData, yObs, "ko");
      HoldOn();
      Plot(tData, yFit, "r-");
      Legend(["Noisy Observations", "Regularized Fit"]);
      Title("Regularized Nonlinear Parameter Identification");
      HoldOff();
   
   
   

Ouput

   
   .. terminal::
   
      Estimated parameters: [3.043, 0.617, 3.990]


.. admonition:: Example 2 :  Cross-Well Seismic Travel-Time Tomography (Constrained Fmincon)

   Invert acoustic slowness :math:`s_j = 1 / v_j` across a :math:`4 \times 4` subsurface grid (16 cells) from 20 straight-ray travel-time measurements :math:`t_i = \sum_{j=1}^{16} L_{ij} s_j` subject to physical velocity bounds and smoothness regularization:
   
   
   .. code-block:: csharp
   
      int nRays = 20, nCells = 16;
      Matrix ray = Randn(nRays, nCells);
      Matrix L_ray = Abs(ray) * 15.0;               // Ray path lengths in meters
      ColVec sTrue = Repmat(4.0e-4, nCells);        // Background 2500 m/s
      sTrue[5] = 6.5e-4; sTrue[6] = 6.5e-4;         // Low-velocity anomaly zone
      ColVec noise = Randn(nRays);
      ColVec tObs = L_ray * sTrue + 1e-4 * noise;
   
      double lam = 1e-2;
      Func<ColVec, double> misfit = s =>
          0.5 * Pow((L_ray * s - tObs).Norm(), 2) + 0.5 * lam * Pow((s - 4.0e-4).Norm(), 2);
   
      ColVec lb = Repmat(1.5e-4, nCells),
             ub = Repmat(1.0e-3, nCells),
             sInit = Repmat(4.0e-4, nCells);
      var Output = Fmincon(misfit, sInit, lb: lb, ub: ub);
      ColVec sInv = Output.x;
      Console.WriteLine($"Anomaly cell 5 slowness: {sInv[5]:E3} s/m (true: 6.500E-04)");
   
   
   

Ouput

   
   .. terminal::
   
      Anomaly cell 5 slowness: 6.511E-004 s/m (true: 6.500E-04)


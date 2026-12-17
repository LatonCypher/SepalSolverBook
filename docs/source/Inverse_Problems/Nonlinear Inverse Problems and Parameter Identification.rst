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


.. admonition:: Example 3 :  MultiZone History Matching.

   Here is an example of history matching a multi-zone reservoir permeability model using ``Lsqcurvefit`` with PDE forward modeling via ``Pdepe``:
   
   
   .. code-block:: csharp
   
      ColVec HermiteFun(ColVec x, ColVec y, ColVec xq)
      {
          var N = Enumerable.Range(0, x.Numel - 2);
          double[] dy = [(y[1] - y[0]) / (x[1] - x[0]),
                          ..N.Select(n=>(y[n+2] - y[n]) / (x[n+2] - x[n])),
                         (y[^1] - y[^2]) / (x[^1] - x[^2])];
          double[] yq = new double[xq.Numel];
          int j = 1;
          for (int i = 0; i < xq.Numel; i++)
          {
              while (xq[i] > x[j]) j++;
   
              double x0 = x[j - 1], x1 = x[j], y0 = y[j - 1], y1 = y[j], m0 = dy[j - 1], m1 = dy[j];
              double dx = x1 - x0, t = (xq[i] - x0) / dx, t2 = t * t, t3 = t2 * t;
   
              double h00 = 2 * t3 - 3 * t2 + 1,
                     h10 = t3 - 2 * t2 + t,
                     h01 = -2 * t3 + 3 * t2,
                     h11 = t3 - t2;
              yq[i] = h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
          }
          return yq;
      }
      int[] idx = [1, 3]; // Pressure measurement locations (125m and 375m)
      Matrix ReservoirSimulator(ColVec Perm, ColVec t)
      {
          double L = 500;
          ColVec x = Linspace(0, L, 5);
          double dx = L / 4;
          double pref = 1.00;
          double ct = 1e-5;
          double BHP = 100;
          double alpha = 8.527e-3; // Metric Darcy unit conversion (mD, cP, bar, m, days)
   
          double[] Porosity = [0.25, 0.23, 0.24, 0.21];
          double K(double x) => Perm[Min(3, (int)(x / dx))];
          double Phi(double x) => Porosity[Min(3, (int)(x / dx))];
          double Mu(double p) => 2.02 * (1 + 1e-6 * (p - pref));
   
          (ColVec T, Matrix P) = Pdepe(
              m: 0, // Cartesian geometry
              pdefun: (x, t, p, dpdx) => (Phi(x) * ct, alpha * K(x) / Mu(p) * dpdx, 0),
              icfun: x => 300, // Initial reservoir pressure: 300 bar
              bcfun: (xl, pl, xr, pr, t) => (pl - BHP, 0, 0, 1), // Left: P = 100 bar; Right: no-flow (dp/dx = 0)
              x: x,
              t: t);
   
          return P[.., idx]; // Pressure at x = 375 m (bar)
      }
      rgnseed = 96;
      ColVec Permeability = [250, 270, 130, 270];
      double noiseStd = 1.0; // Measurement noise std dev in bar
      ColVec t = Linspace(0, 5, 11); // Time output points: 0 to 10 days
      Matrix Noise = Randn(11, 2);
      Matrix MeasuredPressure = ReservoirSimulator(Permeability, t) + noiseStd * Noise;
      var opts = OptimSet(Display: true);
      var output = Lsqcurvefit(ReservoirSimulator, Repmat(100, 4), t, MeasuredPressure,
          null, null, Repmat(5, 4), Repmat(500, 4), opts);
   
      double[] y = [.. output.y_hat[.., 0]],
          tq = Linspace(t[0], t[^1]);
   
      Subplot(2, 1, 0);
      Scatter(t, MeasuredPressure[.., 0], "fob", 10); HoldOn();
      Plot(tq, HermiteFun(t, y, tq), Linewidth: 3);
      Title("Reservoir Pressure Data at 125m");
      Subplot(2, 1, 1);
      y = [.. output.y_hat[.., 1]];
      Scatter(t, MeasuredPressure[.., 1], "fob", 10); HoldOn();
      Plot(tq, HermiteFun(t, y, tq), Linewidth: 3);
      Title("Reservoir Pressure Data at 375m");
      SaveAs("HistoryMatching.png", 600, 800);
   
   
   

Ouput

   
   .. terminal::
   
                                                  Norm of      First-order 
       Iteration   Func-count       Resnorm          step       optimality 
           0            5          9.9296e2                       3.1606e1 
           1           10          3.7368e2      6.9912e1         1.7714e1 
           2           15          1.6462e2      1.4579e2         1.3328e1 
           3           21          5.4120e1      2.3979e2         6.2828e0 
           4           28          4.6013e1      2.9397e1         5.1984e0 
           5           34          3.8158e1      2.8543e1         4.1775e0 
           6           40          3.2898e1      2.7494e1         3.3985e0 
           7           46          2.9389e1      2.6334e1         2.8039e0 
           8           52          2.6991e1      2.5096e1         2.3415e0 
           9           58          2.5312e1      2.3834e1         1.9753e0 
          10           64          2.4108e1      2.2589e1         1.6805e0 
          11           69          2.3208e1      4.0205e1         1.4343e0 
          12           75          2.1202e1      3.7827e0        6.7463e-1 
          13           83          2.0839e1     8.9274e-1        4.8657e-1 
          14           89          2.0739e1     1.6700e-1        4.1262e-1 
          15           95          2.0694e1     7.2371e-2        3.7423e-1 
          16          101          2.0672e1     3.8076e-2        3.5347e-1 
          17          107          2.0660e1     2.0614e-2        3.4217e-1 
          18          113          2.0654e1     1.1221e-2        3.3601e-1 
          19          119          2.0651e1     6.1221e-3        3.3265e-1 
          20          125          2.0649e1     3.3266e-3        3.3082e-1 
          21          131          2.0648e1     1.8090e-3        3.2983e-1 
          22          137          2.0648e1     9.8395e-4        3.2929e-1 
          23          143          2.0647e1     5.3532e-4        3.2899e-1 
          24          149          2.0647e1     2.9118e-4        3.2883e-1 
          25          155          2.0647e1     1.5876e-4        3.2875e-1 
          26          161          2.0647e1     8.6135e-5        3.2870e-1 
          27          167          2.0647e1     4.7060e-5        3.2867e-1 
          28          173          2.0647e1     2.5207e-5        3.2866e-1 
          29          179          2.0647e1     1.3848e-5        3.2865e-1 
          30          185          2.0647e1     7.5524e-6        3.2865e-1 
          31          191          2.0647e1     4.3213e-6        3.2865e-1 
          32          198          2.0552e1     3.8702e-1        2.1025e-1 
          33          204          2.0534e1     2.7671e-1        1.7763e-1 
          34          210          2.0520e1     7.7075e-2        1.4877e-1 
          35          216          2.0512e1     3.2712e-2        1.3002e-1 
          36          222          2.0509e1     1.7991e-2        1.1959e-1 
          37          228          2.0507e1     9.9692e-3        1.1379e-1 
          38          234          2.0506e1     5.5537e-3        1.1055e-1 
          39          240          2.0505e1     3.0916e-3        1.0874e-1 
          40          246          2.0505e1     1.7128e-3        1.0774e-1 
          41          252          2.0505e1     9.6603e-4        1.0718e-1 
          42          258          2.0504e1     5.3704e-4        1.0686e-1 
          43          264          2.0504e1     2.9905e-4        1.0669e-1 
          44          270          2.0504e1     1.6669e-4        1.0659e-1 
          45          276          2.0504e1     9.2899e-5        1.0654e-1 
          46          282          2.0504e1     5.1762e-5        1.0651e-1 
          47          288          2.0504e1     2.8924e-5        1.0649e-1 
          48          294          2.0504e1     1.6167e-5        1.0648e-1 
          49          300          2.0504e1     9.0764e-6        1.0647e-1 
          50          307          2.0495e1     1.1929e-1        6.9286e-2 
          51          313          2.0493e1     8.4622e-2        5.8145e-2 
          52          319          2.0491e1     2.5042e-2        4.8650e-2 
          53          325          2.0490e1     1.0546e-2        4.2421e-2 
          54          331          2.0490e1     5.6531e-3        3.8870e-2 
          55          337          2.0490e1     3.1211e-3        3.6826e-2 
          56          343          2.0490e1     1.7625e-3        3.5640e-2 
          57          349          2.0490e1     1.0114e-3        3.4948e-2 
          58          355          2.0490e1     5.8680e-4        3.4542e-2 
          59          361          2.0489e1     3.4306e-4        3.4303e-2 
          60          367          2.0489e1     2.0161e-4        3.4162e-2 
          61          373          2.0489e1     1.1883e-4        3.4078e-2 
          62          379          2.0489e1     7.0239e-5        3.4029e-2 
          63          385          2.0489e1     4.1578e-5        3.4000e-2 
          64          391          2.0489e1     2.4644e-5        3.3982e-2 
          65          397          2.0489e1     1.4585e-5        3.3972e-2 
          66          403          2.0489e1     8.6592e-6        3.3966e-2 
          67          409          2.0489e1     5.1527e-6        3.3962e-2 
          68          415          2.0489e1     3.0416e-6        3.3960e-2 
          69          421          2.0489e1     1.8378e-6        3.3959e-2 
          70          427          2.0489e1     1.0721e-6        3.3958e-2 
          71          433          2.0489e1     6.3621e-7        3.3958e-2 
          72          439          2.0489e1     5.7328e-6        3.3956e-2 
          73          446          2.0489e1     2.9587e-2        2.3517e-2 
          74          452          2.0488e1     2.3319e-2        1.9562e-2 
          75          458          2.0488e1     6.8313e-3        1.6126e-2 
          76          464          2.0488e1     3.7077e-3        1.4077e-2 
          77          470          2.0488e1     2.0066e-3        1.2845e-2 
          78          476          2.0488e1     1.1054e-3        1.2096e-2 
          79          482          2.0488e1     6.5262e-4        1.1634e-2 
          80          488          2.0488e1     4.3645e-4        1.1347e-2 
          81          494          2.0488e1     3.2712e-4        1.1165e-2 
          82          500          2.0488e1     2.5996e-4        1.1047e-2 
          83          506          2.0488e1     2.0921e-4        1.0970e-2 
          84          512          2.0488e1     1.6739e-4        1.0918e-2 
          85          518          2.0488e1     1.3251e-4        1.0883e-2 
          86          524          2.0488e1     1.0387e-4        1.0859e-2 
          87          530          2.0488e1     8.0697e-5        1.0842e-2 
          88          536          2.0488e1     6.4508e-5        1.0830e-2 
          89          542          2.0488e1     4.7056e-5        1.0821e-2 
          90          548          2.0488e1     3.6045e-5        1.0815e-2 
          91          554          2.0488e1     2.7525e-5        1.0810e-2 
          92          560          2.0488e1     2.3256e-5        1.0807e-2 
          93          566          2.0488e1     1.5154e-5        1.0805e-2 
          94          572          2.0488e1     1.1575e-5        1.0803e-2 
          95          578          2.0488e1     8.8217e-6        1.0801e-2 
          96          584          2.0488e1     6.7130e-6        1.0800e-2 
          97          590          2.0488e1     5.0966e-6        1.0799e-2 
          98          597          2.0488e1     5.2829e-3        8.4954e-3 
          99          603          2.0488e1     3.5160e-3        6.9314e-3 
         100          609          2.0488e1     2.3295e-3        5.8646e-3 
         101          615          2.0488e1     1.5289e-3        5.1373e-3 
         102          621          2.0488e1     9.9277e-4        4.6405e-3 
         103          627          2.0488e1     6.3622e-4        4.3003e-3 
         104          633          2.0488e1     4.0210e-4        4.0664e-3 
         105          639          2.0488e1     2.5237e-4        3.9050e-3 
         106          645          2.0488e1     1.6217e-4        3.7929e-3 
         107          651          2.0488e1     1.1474e-4        3.7146e-3 
         108          657          2.0488e1     9.5277e-5        3.6593e-3 
         109          663          2.0488e1     8.9221e-5        3.6198e-3 
         110          669          2.0488e1     8.6922e-5        3.5914e-3 
         111          675          2.0488e1     8.3704e-5        3.5703e-3 
         112          681          2.0488e1     8.0406e-5        3.5546e-3 
         113          687          2.0488e1     7.6194e-5        3.5427e-3 
         114          693          2.0488e1     7.2277e-5        3.5336e-3 
         115          699          2.0488e1     6.6993e-5        3.5265e-3 
         116          705          2.0488e1     6.0750e-5        3.5205e-3 
         117          711          2.0488e1     5.5743e-5        3.5155e-3 
         118          717          2.0488e1     5.1894e-5        3.5116e-3 
         119          723          2.0488e1     4.7193e-5        3.5083e-3 
         120          729          2.0488e1     4.2828e-5        3.5054e-3 
         121          735          2.0488e1     3.8828e-5        3.5029e-3 
         122          741          2.0488e1     3.5157e-5        3.5006e-3 
         123          747          2.0488e1     3.1811e-5        3.4987e-3 
         124          753          2.0488e1     2.8777e-5        3.4969e-3 
         125          759          2.0488e1     2.6005e-5        3.4954e-3 
   
   .. figure:: images/HistoryMatching.png
      :align: center
      :alt: HistoryMatching.png
   

Applied Engineering Case Study  Transient Well-Test Rate Deconvolution
======================================================================


7. Applied Engineering Case Study: Transient Well-Test Rate Deconvolution
-------------------------------------------------------------------------

In reservoir engineering, downhole pressure gauges record continuous pressure drawdown :math:`\Delta p(t)` during multi-rate production tests, whereas surface flow-rate measurements :math:`q(t)` are often sparse, noisy, or missing during shut-in transitions.
Recovering the unknown sandface flow-rate schedule :math:`q(t)` from pressure observations is a classic Volterra integral inverse problem governed by Duhamel's principle:

.. math::

   \Delta p(t) = \int_{0}^{t} q(\tau)\, g'(t - \tau)\,d\tau

where :math:`g(t)` is the unit-rate constant-flow pressure response (influence function) of the reservoir.

Discretizing onto uniform time steps :math:`t_i = i \Delta t` yields a lower-triangular Toeplitz convolution matrix :math:`G` whose entries are :math:`G_{ij} = g(t_{i-j+1}) - g(t_{i-j})` for :math:`i \ge j` and :math:`0` for :math:`i < j`.
Because well rates change in sharp step-wise choke adjustments, **Total Variation regularization** recovers crisp step changes in :math:`q(t)` while suppressing gauge noise.

End-to-End Implementation
^^^^^^^^^^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Multi-Rate Well Flow History Reconstruction via Total Variation IRLS

   Reconstruct a 3-stage step-rate production and buildup schedule from noisy pressure drawdown measurements:
   
   
   .. code-block:: csharp
   
      int n = 60;
      double dt = 0.5; // hours
      ColVec t = Linspace(dt, n * dt, n);
   
      // Unit-rate influence function g(t) = 15.0 * ln(1 + 4*t) (radial transient regime)
      ColVec g = 15.0 * Log(1.0 + 4.0 * t);
   
      // Assemble lower-triangular Toeplitz convolution matrix G
      Matrix G = Zeros(n, n);
      for (int i = 0; i < n; i++)
      {
          for (int j = 0; j <= i; j++)
          {
              int lag = i - j;
              double dg = lag == 0 ? g[0] : (g[lag] - g[lag - 1]);
              G[i, j] = dg;
          }
      }
   
      // True multi-rate production schedule (STB/day scaled): 100 -> 250 -> 0 (shut-in)
      ColVec qTrue = Zeros(n);
      for (int i = 0; i < n; i++)
      {
          if (i < 20) qTrue[i] = 100.0;
          else if (i < 42) qTrue[i] = 250.0;
          else qTrue[i] = 0.0;
      }
   
      // Synthetic noisy downhole pressure gauge measurements
      ColVec noise = Randn(n);
      ColVec dpObs = G * qTrue + 1.5 * noise;
   
      // First-difference operator D1 for Total Variation penalty
      Matrix D1 = Zeros(n - 1, n);
      for (int i = 0; i < n - 1; i++)
      {
          D1[i, i] = -1.0;
          D1[i, i + 1] = 1.0;
      }
   
      // Solve TV deconvolution via IRLS
      double lambda = 0.8, beta = 1e-3;
      ColVec qEst = Repmat(100, n);
      Matrix GtG = G.T * G;
      ColVec Gtdp = G.T * dpObs;
      ColVec ones = Ones(n - 1);
   
      for (int iter = 0; iter < 20; iter++)
      {
          ColVec dq = D1 * qEst;
          ColVec w = ones.Div(Sqrt(dq.Pow(2) + beta * beta));
          qEst = Mldivide(GtG + lambda * (D1.T * Diag(w) * D1), Gtdp);
      }
   
      Plot(t, qTrue, "k--");
      HoldOn();
      Plot(t, qEst, "b-o");
      Legend(["True Rate Schedule", "Deconvolved Rate (TV)"]);
      Xlabel("Time (hr)");
      Ylabel("Flow Rate");
      Title("Transient Well-Test Rate Deconvolution");
      HoldOff();
   


.. admonition:: Example 2 :  Multi-Zone Reservoir Permeability History Matching via Pdepe and Lsqcurvefit

   Infer unknown zone permeabilities :math:`[k_1, k_2, k_3]` (in mD) along a 1D heterogeneous reservoir (:math:`x \in [0, 300]\text{ m}`) from transient pressure recordings at two observation wells over 10 days:
   
   
   .. code-block:: csharp
   
      ColVec xMesh = Linspace(0.0, 300.0, 61);
      ColVec tMeas = Linspace(0.5, 10.0, 20);
      double phi = 0.2, mu = 1.5, ct = 1.2e-4;
      double storativity = phi * mu * ct;
   
      // Forward PDE model predicting pressure at x = 100 m and x = 220 m concatenated
      Func<ColVec, ColVec, ColVec> forwardWells = (kZones, tObs) =>
      {
          var (_, U) = Pdepe(0,
              (x, t, p, dpdx) =>
              {
                  double k = x < 100.0 ? kZones[0] : (x < 200.0 ? kZones[1] : kZones[2]);
                  return (storativity, k * dpdx, 0.0);
              },
              x => 300.0, // Initial reservoir pressure: 300 bar
              (xl, pl, xr, pr, t) => (pl - 220.0, 0.0, 0.0, 1.0), // Constant BHP at x=0, no-flow at x=300
              xMesh, tObs);
   
          int idxWell1 = 20; // x = 100 m
          int idxWell2 = 44; // x = 220 m
          ColVec pWell1 = U[.., idxWell1];
          ColVec pWell2 = U[.., idxWell2];
          return Vcat(pWell1, pWell2);
      };
   
      // Synthetic field observations with true permeabilities [120, 45, 180] mD
      ColVec tDual = Vcat(tMeas, tMeas);
      ColVec noise = Randn(40);
      ColVec pObs = forwardWells([120.0, 45.0, 180.0], tMeas) + 0.4 * noise;
   
      // History match from uniform initial guess [100, 100, 100] mD
      var Output = Lsqcurvefit(forwardWells, [100.0, 100.0, 100.0], tMeas, pObs, lb: [5.0, 5.0, 5.0], ub: [500.0, 500.0, 500.0]);
      ColVec kEst = Output.x;
      Console.WriteLine($"Matched Permeabilities (mD): k1={kEst[0]:F2}, k2={kEst[1]:F2}, k3={kEst[2]:F2}");
   
      ColVec pMatched = forwardWells(kEst, tMeas);
      Plot(tMeas, pObs[..20], "ko");
      HoldOn();
      Plot(tMeas, pMatched[..20], "b-");
      Plot(tMeas, pObs[20..], "rs");
      Plot(tMeas, pMatched[20..], "r--");
      Legend(["Well 1 Obs", "Well 1 Match", "Well 2 Obs", "Well 2 Match"]);
      Xlabel("Time (days)");
      Ylabel("Pressure (bar)");
      Title("1D Reservoir Permeability History Matching");
      HoldOff();
   
   
   

Ouput

   
   .. terminal::
   
      Matched Permeabilities (mD): k1=38.33, k2=160.33, k3=288.72


7. Applied Engineering Case Study: Transient Well-Test Rate Deconvolution
-------------------------------------------------------------------------

In reservoir engineering, downhole pressure gauges record continuous pressure drawdown :math:`\Delta p(t)` during multi-rate production tests, whereas surface flow-rate measurements :math:`q(t)` are often sparse, noisy, or missing during shut-in transitions.
Recovering the unknown sandface flow-rate schedule :math:`q(t)` from pressure observations is a classic Volterra integral inverse problem governed by Duhamel's principle:

.. math::

   \Delta p(t) = \int_{0}^{t} q(\tau)\, g'(t - \tau)\,d\tau

where :math:`g(t)` is the unit-rate constant-flow pressure response (influence function) of the reservoir.

Discretizing onto uniform time steps :math:`t_i = i \Delta t` yields a lower-triangular Toeplitz convolution matrix :math:`G` whose entries are :math:`G_{ij} = g(t_{i-j+1}) - g(t_{i-j})` for :math:`i \ge j` and :math:`0` for :math:`i < j`.
Because well rates change in sharp step-wise choke adjustments, **Total Variation regularization** recovers crisp step changes in :math:`q(t)` while suppressing gauge noise.

End-to-End Implementation
^^^^^^^^^^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Multi-Rate Well Flow History Reconstruction via Total Variation IRLS

   Reconstruct a 3-stage step-rate production and buildup schedule from noisy pressure drawdown measurements:
   
   
   .. code-block:: csharp
   
      int n = 60;
      double dt = 0.5; // hours
      ColVec t = Linspace(dt, n * dt, n);
   
      // Unit-rate influence function g(t) = 15.0 * ln(1 + 4*t) (radial transient regime)
      ColVec g = 15.0 * Log(1.0 + 4.0 * t);
   
      // Assemble lower-triangular Toeplitz convolution matrix G
      Matrix G = Zeros(n, n);
      for (int i = 0; i < n; i++)
      {
          for (int j = 0; j <= i; j++)
          {
              int lag = i - j;
              double dg = lag == 0 ? g[0] : (g[lag] - g[lag - 1]);
              G[i, j] = dg;
          }
      }
   
      // True multi-rate production schedule (STB/day scaled): 100 -> 250 -> 0 (shut-in)
      ColVec qTrue = Zeros(n);
      for (int i = 0; i < n; i++)
      {
          if (i < 20) qTrue[i] = 100.0;
          else if (i < 42) qTrue[i] = 250.0;
          else qTrue[i] = 0.0;
      }
   
      // Synthetic noisy downhole pressure gauge measurements
      ColVec noise = Randn(n);
      ColVec dpObs = G * qTrue + 1.5 * noise;
   
      // First-difference operator D1 for Total Variation penalty
      Matrix D1 = Zeros(n - 1, n);
      for (int i = 0; i < n - 1; i++)
      {
          D1[i, i] = -1.0;
          D1[i, i + 1] = 1.0;
      }
   
      // Solve TV deconvolution via IRLS
      double lambda = 0.8, beta = 1e-3;
      ColVec qEst = Repmat(100, n);
      Matrix GtG = G.T * G;
      ColVec Gtdp = G.T * dpObs;
      ColVec ones = Ones(n - 1);
   
      for (int iter = 0; iter < 20; iter++)
      {
          ColVec dq = D1 * qEst;
          ColVec w = ones.Div(Sqrt(dq.Pow(2) + beta * beta));
          qEst = Mldivide(GtG + lambda * (D1.T * Diag(w) * D1), Gtdp);
      }
   
      Plot(t, qTrue, "k--");
      HoldOn();
      Plot(t, qEst, "b-o");
      Legend(["True Rate Schedule", "Deconvolved Rate (TV)"]);
      Xlabel("Time (hr)");
      Ylabel("Flow Rate");
      Title("Transient Well-Test Rate Deconvolution");
      HoldOff();
   


.. admonition:: Example 2 :  Multi-Zone Reservoir Permeability History Matching via Pdepe and Lsqcurvefit

   Infer unknown zone permeabilities :math:`[k_1, k_2, k_3]` (in mD) along a 1D heterogeneous reservoir (:math:`x \in [0, 300]\text{ m}`) from transient pressure recordings at two observation wells over 10 days:
   
   
   .. code-block:: csharp
   
      ColVec xMesh = Linspace(0.0, 300.0, 61);
      ColVec tMeas = Linspace(0.5, 10.0, 20);
      double phi = 0.2, mu = 1.5, ct = 1.2e-4;
      double storativity = phi * mu * ct;
   
      // Forward PDE model predicting pressure at x = 100 m and x = 220 m concatenated
      Func<ColVec, ColVec, ColVec> forwardWells = (kZones, tObs) =>
      {
          var (_, U) = Pdepe(0,
              (x, t, p, dpdx) =>
              {
                  double k = x < 100.0 ? kZones[0] : (x < 200.0 ? kZones[1] : kZones[2]);
                  return (storativity, k * dpdx, 0.0);
              },
              x => 300.0, // Initial reservoir pressure: 300 bar
              (xl, pl, xr, pr, t) => (pl - 220.0, 0.0, 0.0, 1.0), // Constant BHP at x=0, no-flow at x=300
              xMesh, tObs);
   
          int idxWell1 = 20; // x = 100 m
          int idxWell2 = 44; // x = 220 m
          ColVec pWell1 = U[.., idxWell1];
          ColVec pWell2 = U[.., idxWell2];
          return Vcat(pWell1, pWell2);
      };
   
      // Synthetic field observations with true permeabilities [120, 45, 180] mD
      ColVec tDual = Vcat(tMeas, tMeas);
      ColVec noise = Randn(40);
      ColVec pObs = forwardWells([120.0, 45.0, 180.0], tMeas) + 0.4 * noise;
   
      // History match from uniform initial guess [100, 100, 100] mD
      var Output = Lsqcurvefit(forwardWells, [100.0, 100.0, 100.0], tMeas, pObs, lb: [5.0, 5.0, 5.0], ub: [500.0, 500.0, 500.0]);
      ColVec kEst = Output.x;
      Console.WriteLine($"Matched Permeabilities (mD): k1={kEst[0]:F2}, k2={kEst[1]:F2}, k3={kEst[2]:F2}");
   
      ColVec pMatched = forwardWells(kEst, tMeas);
      Plot(tMeas, pObs[..20], "ko");
      HoldOn();
      Plot(tMeas, pMatched[..20], "b-");
      Plot(tMeas, pObs[20..], "rs");
      Plot(tMeas, pMatched[20..], "r--");
      Legend(["Well 1 Obs", "Well 1 Match", "Well 2 Obs", "Well 2 Match"]);
      Xlabel("Time (days)");
      Ylabel("Pressure (bar)");
      Title("1D Reservoir Permeability History Matching");
      HoldOff();
   
   
   

Ouput

   
   .. terminal::
   
      Matched Permeabilities (mD): k1=38.33, k2=160.33, k3=288.72


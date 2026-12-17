Inverse Problems in Differential Equations (History Matching and Source Recovery)
=================================================================================


5. Inverse Problems in Differential Equations (History Matching and Source Recovery)
------------------------------------------------------------------------------------

A major class of engineering inverse problems embeds an **ordinary or partial differential equation solver inside the forward operator** :math:`\mathcal{G}(m)`.
Rather than knowing an explicit algebraic formula for the observable data, each evaluation of :math:`\mathcal{G}(m)` integrates the governing ODE/PDE forward in time and samples the predicted state at sensor locations and measurement times.

Mathematical Foundation

**1. ODE Parameter and Initial-Condition Estimation**
Given a dynamical system :math:`\dot{y} = f(t, y; \theta)` with :math:`y(0) = y_0(\theta)` and partial observations :math:`d_k \approx H y(t_k; \theta)`, the objective function is:

.. math::

   \min_{\theta} \; \frac{1}{2} \sum_{k=1}^{N_t} \|H y(t_k; \theta) - d_k\|_2^2 + \frac{\lambda^2}{2} \|\theta - \theta_0\|_2^2


**2. PDE Parameter Inversion (History Matching)**
In subsurface reservoir engineering, groundwater hydrology, and thermal nondestructive testing, unknown spatially varying diffusivity/permeability fields :math:`k(x)` or unknown boundary fluxes :math:`q(t)` are inferred by coupling ``Pdepe`` or Method-of-Lines solvers with ``Lsqcurvefit`` or ``Fmincon``.

**3. Numerical Deconvolution via Duhamel's Superposition Integral**
For linear time-invariant systems (such as wellbore pressure transient analysis), the response :math:`\Delta p(t)` to a varying input rate :math:`q(t)` obeys Duhamel's convolution integral:

.. math::

   \Delta p(t) = \int_{0}^{t} q(\tau)\, g(t - \tau)\,d\tau

Discretizing this convolution yields a lower-triangular Toeplitz matrix :math:`G q \approx \Delta p_{\text{obs}}`, which is inverted via Tikhonov or Total Variation regularization to recover the unknown rate history :math:`q(t)`.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Estimating Reaction Rate Constants in a Coupled ODE System

   Recover the unknown kinetic rate constants :math:`(k_1, k_2)` of a consecutive chemical reaction :math:`A \xrightarrow{k_1} B \xrightarrow{k_2} C` from noisy concentration measurements of species :math:`B(t)` alone:
   
   
   .. code-block:: csharp
   
      // True kinetics: k1 = 1.2, k2 = 0.4; initial concentrations [A0, B0, C0] = [1.0, 0.0, 0.0]
      ColVec tMeas = Linspace(0.2, 6.0, 20);
      double[] y0 = [1.0, 0.0, 0.0];
   
      Func<ColVec, ColVec, ColVec> forwardB = (k, tSample) =>
      {
          var sol = Ode45((t, y) => [
              -k[0] * y[0],
              k[0] * y[0] - k[1] * y[1],
              k[1] * y[1]],
              y0, [0.0, tSample.Max()]);
   
          // Evaluate species B onto measurement timestamps
          return Deval(sol, tSample)[.., 1];
      };
   
      // Generate synthetic noisy observations of B(t)
      ColVec noise = Randn(20);
      ColVec bObs = forwardB([1.2, 0.4], tMeas) + 0.015 * noise;
   
      // Invert for [k1, k2] from initial guess [0.5, 0.8]
      var Output = Lsqcurvefit((x, indvar) => forwardB(x, indvar), [0.5, 0.8], tMeas, bObs, lb: [0.01, 0.01], ub: [5.0, 5.0]);
      ColVec kEst = Output.x;
      Console.WriteLine($"Recovered kinetics: k1 = {kEst[0]:F4} (true 1.2), k2 = {kEst[1]:F4} (true 0.4)");
   
      Scatter(tMeas, bObs, "fko"); HoldOn();
      Plot(tMeas, forwardB(kEst, tMeas), "b-"); HoldOff();
      Legend(["Measured B(t)", "Calibrated ODE Trajectory"]);
      Title("Kinetic_Rate_Identification_from_Partial_Observations");
      SaveAs("Kinetic_Rate_Identification_from_Partial_Observations.png");
   
   
   

Ouput

   
   .. terminal::
   
      Recovered kinetics: k1 = 1.2926 (true 1.2), k2 = 0.4012 (true 0.4)
   
   .. figure:: images/Kinetic_Rate_Identification_from_Partial_Observations.png
      :align: center
      :alt: Kinetic_Rate_Identification_from_Partial_Observations.png
   


.. admonition:: Example 2 :  Recovering Spatially Varying Thermal Diffusivity in a 1D Rod via Pdepe

   Infer the piecewise-linear thermal conductivity profile :math:`k(x)` inside a 1D rod (:math:`x \in [0, 1]`) from interior thermocouple readings at :math:`t = 0.25`:
   
   
   .. code-block:: csharp
   
      ColVec xMesh = Linspace(0, 1, 31);
      ColVec xSensors = [0.2, 0.4, 0.6, 0.8];
      ColVec xKnots = [0.0, 0.5, 1.0];
   
      // Forward PDE solver parameterized by conductivity at [x=0, x=0.5, x=1]
      Func<ColVec, ColVec, ColVec> forwardTemp = (kNodes, sensors) =>
      {
          var (T, U) = Pdepe(0,
              (x, t, u, dudx) => (1.0, Interp1(xKnots, kNodes, x) * dudx, 0.0),
              x => 0.0,
              (xl, ul, xr, ur, t) => (ul - 100.0, 0.0, ur - 20.0, 0.0),
              xMesh, [0.0, 0.25]);
   
          ColVec uFinal = U[1, ..].T;
          return Interp1(xMesh, uFinal, sensors);
      };
   
      ColVec noise = Randn(4);
      ColVec tObs = forwardTemp([1.5, 0.6, 2.0], xSensors) + 0.2 * noise;
      var Output = Lsqcurvefit(forwardTemp, [1.0, 1.0, 1.0], xSensors, tObs, lb: [0.1, 0.1, 0.1], ub: [5.0, 5.0, 5.0]);
      ColVec kInv = Output.x;
      Console.WriteLine($"Inverted conductivities: [{kInv[0]:F3}, {kInv[1]:F3}, {kInv[2]:F3}]");
   
      Plot(xSensors, tObs, "ko");
      HoldOn();
      Plot(xSensors, forwardTemp(kInv, xSensors), "r-");
      Legend(["Sensor Readings", "Matched PDE Temperature"]);
      Title("1D Thermal Conductivity History Matching");
      HoldOff();
   
   
   

Ouput

   
   .. terminal::
   
      ⚠️ Runtime Error: Illegal value at parameter 4


5. Inverse Problems in Differential Equations (History Matching and Source Recovery)
------------------------------------------------------------------------------------

A major class of engineering inverse problems embeds an **ordinary or partial differential equation solver inside the forward operator** :math:`\mathcal{G}(m)`.
Rather than knowing an explicit algebraic formula for the observable data, each evaluation of :math:`\mathcal{G}(m)` integrates the governing ODE/PDE forward in time and samples the predicted state at sensor locations and measurement times.

Mathematical Foundation

**1. ODE Parameter and Initial-Condition Estimation**
Given a dynamical system :math:`\dot{y} = f(t, y; \theta)` with :math:`y(0) = y_0(\theta)` and partial observations :math:`d_k \approx H y(t_k; \theta)`, the objective function is:

.. math::

   \min_{\theta} \; \frac{1}{2} \sum_{k=1}^{N_t} \|H y(t_k; \theta) - d_k\|_2^2 + \frac{\lambda^2}{2} \|\theta - \theta_0\|_2^2


**2. PDE Parameter Inversion (History Matching)**
In subsurface reservoir engineering, groundwater hydrology, and thermal nondestructive testing, unknown spatially varying diffusivity/permeability fields :math:`k(x)` or unknown boundary fluxes :math:`q(t)` are inferred by coupling ``Pdepe`` or Method-of-Lines solvers with ``Lsqcurvefit`` or ``Fmincon``.

**3. Numerical Deconvolution via Duhamel's Superposition Integral**
For linear time-invariant systems (such as wellbore pressure transient analysis), the response :math:`\Delta p(t)` to a varying input rate :math:`q(t)` obeys Duhamel's convolution integral:

.. math::

   \Delta p(t) = \int_{0}^{t} q(\tau)\, g(t - \tau)\,d\tau

Discretizing this convolution yields a lower-triangular Toeplitz matrix :math:`G q \approx \Delta p_{\text{obs}}`, which is inverted via Tikhonov or Total Variation regularization to recover the unknown rate history :math:`q(t)`.

---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Estimating Reaction Rate Constants in a Coupled ODE System

   Recover the unknown kinetic rate constants :math:`(k_1, k_2)` of a consecutive chemical reaction :math:`A \xrightarrow{k_1} B \xrightarrow{k_2} C` from noisy concentration measurements of species :math:`B(t)` alone:
   
   
   .. code-block:: csharp
   
      // True kinetics: k1 = 1.2, k2 = 0.4; initial concentrations [A0, B0, C0] = [1.0, 0.0, 0.0]
      ColVec tMeas = Linspace(0.2, 6.0, 20);
      double[] y0 = [1.0, 0.0, 0.0];
   
      Func<ColVec, ColVec, ColVec> forwardB = (k, tSample) =>
      {
          var sol = Ode45((t, y) => [
              -k[0] * y[0],
              k[0] * y[0] - k[1] * y[1],
              k[1] * y[1]],
              y0, [0.0, tSample.Max()]);
   
          // Evaluate species B onto measurement timestamps
          return Deval(sol, tSample)[.., 1];
      };
   
      // Generate synthetic noisy observations of B(t)
      ColVec noise = Randn(20);
      ColVec bObs = forwardB([1.2, 0.4], tMeas) + 0.015 * noise;
   
      // Invert for [k1, k2] from initial guess [0.5, 0.8]
      var Output = Lsqcurvefit((x, indvar) => forwardB(x, indvar), [0.5, 0.8], tMeas, bObs, lb: [0.01, 0.01], ub: [5.0, 5.0]);
      ColVec kEst = Output.x;
      Console.WriteLine($"Recovered kinetics: k1 = {kEst[0]:F4} (true 1.2), k2 = {kEst[1]:F4} (true 0.4)");
   
      Scatter(tMeas, bObs, "fko"); HoldOn();
      Plot(tMeas, forwardB(kEst, tMeas), "b-"); HoldOff();
      Legend(["Measured B(t)", "Calibrated ODE Trajectory"]);
      Title("Kinetic_Rate_Identification_from_Partial_Observations");
      SaveAs("Kinetic_Rate_Identification_from_Partial_Observations.png");
   
   
   

Ouput

   
   .. terminal::
   
      Recovered kinetics: k1 = 1.2926 (true 1.2), k2 = 0.4012 (true 0.4)
   
   .. figure:: images/Kinetic_Rate_Identification_from_Partial_Observations.png
      :align: center
      :alt: Kinetic_Rate_Identification_from_Partial_Observations.png
   


.. admonition:: Example 2 :  Recovering Spatially Varying Thermal Diffusivity in a 1D Rod via Pdepe

   Infer the piecewise-linear thermal conductivity profile :math:`k(x)` inside a 1D rod (:math:`x \in [0, 1]`) from interior thermocouple readings at :math:`t = 0.25`:
   
   
   .. code-block:: csharp
   
      ColVec xMesh = Linspace(0, 1, 31);
      ColVec xSensors = [0.2, 0.4, 0.6, 0.8];
      ColVec xKnots = [0.0, 0.5, 1.0];
   
      // Forward PDE solver parameterized by conductivity at [x=0, x=0.5, x=1]
      Func<ColVec, ColVec, ColVec> forwardTemp = (kNodes, sensors) =>
      {
          var (T, U) = Pdepe(0,
              (x, t, u, dudx) => (1.0, Interp1(xKnots, kNodes, x) * dudx, 0.0),
              x => 0.0,
              (xl, ul, xr, ur, t) => (ul - 100.0, 0.0, ur - 20.0, 0.0),
              xMesh, [0.0, 0.25]);
   
          ColVec uFinal = U[1, ..].T;
          return Interp1(xMesh, uFinal, sensors);
      };
   
      ColVec noise = Randn(4);
      ColVec tObs = forwardTemp([1.5, 0.6, 2.0], xSensors) + 0.2 * noise;
      var Output = Lsqcurvefit(forwardTemp, [1.0, 1.0, 1.0], xSensors, tObs, lb: [0.1, 0.1, 0.1], ub: [5.0, 5.0, 5.0]);
      ColVec kInv = Output.x;
      Console.WriteLine($"Inverted conductivities: [{kInv[0]:F3}, {kInv[1]:F3}, {kInv[2]:F3}]");
   
      Plot(xSensors, tObs, "ko");
      HoldOn();
      Plot(xSensors, forwardTemp(kInv, xSensors), "r-");
      Legend(["Sensor Readings", "Matched PDE Temperature"]);
      Title("1D Thermal Conductivity History Matching");
      HoldOff();
   
   
   

Ouput

   
   .. terminal::
   
      ⚠️ Runtime Error: Illegal value at parameter 4


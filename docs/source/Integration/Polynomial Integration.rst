Polynomial Integration
======================


While numerical quadrature methods approximate definite integrals by sampling a function at discrete nodes, **Polynomial Integration** computes the exact analytical antiderivative directly from a polynomial's coefficient vector.
Because polynomials are closed under integration, this algebraic approach introduces zero truncation error and executes in :math:`O(n)` time, making it the fastest and most accurate method whenever an integrand is—or can be closely approximated by—a polynomial.

Mathematical Foundation
Given a degree-:math:`n` polynomial represented in SepalSolver's descending-order convention:

.. math::

   P(x) = a_n x^n + a_{n-1} x^{n-1} + \dots + a_1 x + a_0


Integrating term-by-term yields a polynomial of degree :math:`n + 1`:

.. math::

   \int P(x) \, dx = \frac{a_n}{n + 1} x^{n+1} + \frac{a_{n-1}}{n} x^{n} + \dots + \frac{a_1}{2} x^2 + a_0 x + C


where :math:`C` is an arbitrary constant of integration (defaulting to :math:`0` in ``Polyint``). To evaluate a definite integral over :math:`[a, b]`, we apply the Fundamental Theorem of Calculus using ``Polyval``:

.. math::

   \int_{a}^{b} P(x) \, dx = F(b) - F(a), \qquad F(x) = \int P(x) \, dx


---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Indefinite and Definite Integration of a Quartic Polynomial

   Evaluate the indefinite integral and the definite integral over :math:`[-1, 2]` of:
   
   .. math::
   
      P(x) = 5x^4 - 4x^3 + 3x^2 - 2x + 6
   
   
   
   .. code-block:: csharp
   
      // Descending coefficients: 5x^4 - 4x^3 + 3x^2 - 2x + 6
      double[] p = [5.0, -4.0, 3.0, -2.0, 6.0];
   
      // Compute antiderivative coefficients (constant of integration C = 0)
      var pInt = Polyint(p);
   
      // Evaluate definite integral from a = -1 to b = 2
      double I = Polyval(pInt, 2.0) - Polyval(pInt, -1.0);
      Console.WriteLine($"Definite Integral I = {I:F4}");
   
   
   

Ouput

   
   .. terminal::
   
      Definite Integral I = 42.0000
   
   Exact Analytical Result:
   
   .. math::
   
      \left[ x^5 - x^4 + x^3 - x^2 + 6x \right]_{-1}^{2} = (32 - 16 + 8 - 4 + 12) - (-1 - 1 - 1 - 1 - 6) = 32 - (-10) = 42.0000
   


.. admonition:: Example 2 :  Integrating Tabulated Data via Polynomial Fitting

   When experimental data is noisy or sampled at irregular intervals, fitting a low-degree polynomial with ``Polyfit`` and integrating with ``Polyint`` provides a smooth analytical integral that filters out high-frequency measurement noise.
   
   
   .. code-block:: csharp
   
      // Sampled time (s) and velocity (m/s) measurements
      ColVec t = [0.0, 0.5, 1.2, 2.0, 3.1, 4.0];
      ColVec v = [0.0, 2.4, 5.1, 7.2, 8.1, 7.5];
   
      // Fit a quadratic velocity profile v(t) = a*t^2 + b*t + c
      var pVel = Polyfit(t, v, 2);
   
      // Integrate analytically to obtain displacement s(t) with s(0) = 0
      var pPos = Polyint(pVel, 0.0);
   
      double totalDistance = Polyval(pPos, 4.0) - Polyval(pPos, 0.0);
      Console.WriteLine($"Total Distance = {totalDistance:F4} m");
   
   
   

Ouput

   
   .. terminal::
   
      Total Distance = 24.0250 m
   
   Unlike piecewise linear trapezoidal integration, polynomial integration captures smooth curvature between sparse sample points.


.. admonition:: Example 3 :  Exact Moments and Beam Bending Energy

   Structural mechanics calculations frequently require integrating products of polynomials, such as strain energy :math:`U = \frac{1}{2EI} \int_0^L [M(x)]^2 \, dx`. Combining ``Conv`` (polynomial multiplication) with ``Polyint`` evaluates these integrals without quadrature error.
   
   
   .. code-block:: csharp
   
      // Bending moment M(x) = -500x^2 + 2000x on a beam of length L = 4 m
      double[] M = [-500.0, 2000.0, 0.0];
      double EI = 1.0e6;
   
      // Square the polynomial via convolution: M(x)^2
      var M2 = Conv(M, M);
   
      // Integrate M(x)^2 over [0, 4]
      var M2_int = Polyint(M2);
      double integralM2 = Polyval(M2_int, 4.0) - Polyval(M2_int, 0.0);
   
      double strainEnergy = integralM2 / (2.0 * EI);
      Console.WriteLine($"Bending Strain Energy U = {strainEnergy:F4} J");
   
   
   

Ouput

   
   .. terminal::
   
      Bending Strain Energy U = 4.2667 J
   
   Exact Analytical Result:
   
   .. math::
   
      U = \frac{1}{2 \times 10^6} \int_{0}^{4} (-500x^2 + 2000x)^2 \, dx = \frac{1}{2 \times 10^6} \left(\frac{250\,000 \times 4^5}{30}\right) = 4.2667\text{ J}
   


While numerical quadrature methods approximate definite integrals by sampling a function at discrete nodes, **Polynomial Integration** computes the exact analytical antiderivative directly from a polynomial's coefficient vector.
Because polynomials are closed under integration, this algebraic approach introduces zero truncation error and executes in :math:`O(n)` time, making it the fastest and most accurate method whenever an integrand is—or can be closely approximated by—a polynomial.

Mathematical Foundation
Given a degree-:math:`n` polynomial represented in SepalSolver's descending-order convention:

.. math::

   P(x) = a_n x^n + a_{n-1} x^{n-1} + \dots + a_1 x + a_0


Integrating term-by-term yields a polynomial of degree :math:`n + 1`:

.. math::

   \int P(x) \, dx = \frac{a_n}{n + 1} x^{n+1} + \frac{a_{n-1}}{n} x^{n} + \dots + \frac{a_1}{2} x^2 + a_0 x + C


where :math:`C` is an arbitrary constant of integration (defaulting to :math:`0` in ``Polyint``). To evaluate a definite integral over :math:`[a, b]`, we apply the Fundamental Theorem of Calculus using ``Polyval``:

.. math::

   \int_{a}^{b} P(x) \, dx = F(b) - F(a), \qquad F(x) = \int P(x) \, dx


---

Applied Examples
^^^^^^^^^^^^^^^^


.. admonition:: Example 1 :  Indefinite and Definite Integration of a Quartic Polynomial

   Evaluate the indefinite integral and the definite integral over :math:`[-1, 2]` of:
   
   .. math::
   
      P(x) = 5x^4 - 4x^3 + 3x^2 - 2x + 6
   
   
   
   .. code-block:: csharp
   
      // Descending coefficients: 5x^4 - 4x^3 + 3x^2 - 2x + 6
      double[] p = [5.0, -4.0, 3.0, -2.0, 6.0];
   
      // Compute antiderivative coefficients (constant of integration C = 0)
      var pInt = Polyint(p);
   
      // Evaluate definite integral from a = -1 to b = 2
      double I = Polyval(pInt, 2.0) - Polyval(pInt, -1.0);
      Console.WriteLine($"Definite Integral I = {I:F4}");
   
   
   

Ouput

   
   .. terminal::
   
      Definite Integral I = 42.0000
   
   Exact Analytical Result:
   
   .. math::
   
      \left[ x^5 - x^4 + x^3 - x^2 + 6x \right]_{-1}^{2} = (32 - 16 + 8 - 4 + 12) - (-1 - 1 - 1 - 1 - 6) = 32 - (-10) = 42.0000
   


.. admonition:: Example 2 :  Integrating Tabulated Data via Polynomial Fitting

   When experimental data is noisy or sampled at irregular intervals, fitting a low-degree polynomial with ``Polyfit`` and integrating with ``Polyint`` provides a smooth analytical integral that filters out high-frequency measurement noise.
   
   
   .. code-block:: csharp
   
      // Sampled time (s) and velocity (m/s) measurements
      ColVec t = [0.0, 0.5, 1.2, 2.0, 3.1, 4.0];
      ColVec v = [0.0, 2.4, 5.1, 7.2, 8.1, 7.5];
   
      // Fit a quadratic velocity profile v(t) = a*t^2 + b*t + c
      var pVel = Polyfit(t, v, 2);
   
      // Integrate analytically to obtain displacement s(t) with s(0) = 0
      var pPos = Polyint(pVel, 0.0);
   
      double totalDistance = Polyval(pPos, 4.0) - Polyval(pPos, 0.0);
      Console.WriteLine($"Total Distance = {totalDistance:F4} m");
   
   
   

Ouput

   
   .. terminal::
   
      Total Distance = 24.0250 m
   
   Unlike piecewise linear trapezoidal integration, polynomial integration captures smooth curvature between sparse sample points.


.. admonition:: Example 3 :  Exact Moments and Beam Bending Energy

   Structural mechanics calculations frequently require integrating products of polynomials, such as strain energy :math:`U = \frac{1}{2EI} \int_0^L [M(x)]^2 \, dx`. Combining ``Conv`` (polynomial multiplication) with ``Polyint`` evaluates these integrals without quadrature error.
   
   
   .. code-block:: csharp
   
      // Bending moment M(x) = -500x^2 + 2000x on a beam of length L = 4 m
      double[] M = [-500.0, 2000.0, 0.0];
      double EI = 1.0e6;
   
      // Square the polynomial via convolution: M(x)^2
      var M2 = Conv(M, M);
   
      // Integrate M(x)^2 over [0, 4]
      var M2_int = Polyint(M2);
      double integralM2 = Polyval(M2_int, 4.0) - Polyval(M2_int, 0.0);
   
      double strainEnergy = integralM2 / (2.0 * EI);
      Console.WriteLine($"Bending Strain Energy U = {strainEnergy:F4} J");
   
   
   

Ouput

   
   .. terminal::
   
      Bending Strain Energy U = 4.2667 J
   
   Exact Analytical Result:
   
   .. math::
   
      U = \frac{1}{2 \times 10^6} \int_{0}^{4} (-500x^2 + 2000x)^2 \, dx = \frac{1}{2 \times 10^6} \left(\frac{250\,000 \times 4^5}{30}\right) = 4.2667\text{ J}
   


Hemite Spline
=============


Hermite Interpolation
---------------------

Hermite Interpolation is a method of interpolating data points that accounts for not only the values of the function but also the values of its derivatives. While standard linear or polynomial interpolation only ensures the curve passes through the points :math:`(x_i, y_i)`. Hermite interpolation ensures the curve matches the "slope"(tangent) at those points as well. This results in a much smoother and more physically realistic transition between points, particularly in motion planning or structural deflection models where velocity or tangency must be continuous. 

1. The Cubic Hermite Spline
^^^^^^^^^^^^^^^^^^^^^^^^^^^
The most common form is the Cubic Hermite Spline. For a single interval between :math:`x_0` and :math:`x_1`
the interpolant is a third-degree polynomial.To construct it, we need four pieces of information: 
* The starting and ending values: :math:`y_0` and :math:`y_1` 
* The starting and ending derivatives (slopes): :math:`y'_0` and :math:`y'_1` 

The resulting curve is expressed using Hermite Basis Functions, which act as weights for the coordinates and the slopes.


.. code-block:: csharp

   ColVec t = Linspace(0, 1), t2 = t.Pow(2), t3 = t.Pow(3);
   ColVec h00 = 2 * t3 - 3 * t2 + 1, h10 = t3 - 2 * t2 + t,
          h01 = -2 * t3 + 3 * t2, h11 = t3 - t2;

   Plot(t, h00, "r", 3); HoldOn();
   Plot(t, h10, "g", 3);
   Plot(t, h01, "b", 3);
   Plot(t, h11, "k", 3); HoldOff();
   Legend(["h00", "h10", "h01", "h11"], MiddleLeft);
   SaveAs("hermite_modes.png");



.. figure:: images/hermite_modes.png
   :align: center
   :alt: hermite_modes.png

2. Implementation in SepalSolver
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
In SepalSolver, Hermite interpolation is often used when the user provides a "slope vector" alongside their dataset. This is common in trajectory generation where you know where a robot should be and how fast it should be moving at that specific moment. 

.. code-block:: csharp

   double[] x = [0.0, 1.0]; 
   double[] y = [0.0, 10.0];
   double[] dy = [0.0, 0.0]; // Zero velocity at start and end
   
   // Estimate value at x = 0.5
   double xq = 0.5;

   // Manually implementing Hermite interpolation
   double x0 = x[0], x1 = x[1], y0 = y[0], y1 = y[1], m0 = dy[0], m1 = dy[1];
   double dx = x1 - x0, t = (xq - x0) / dx, t2 = t * t, t3 = t2 * t;
   double h00 = 2 * t3 - 3 * t2 + 1, 
          h10 = t3 - 2 * t2 + t,
          h01 = -2 * t3 + 3 * t2, 
          h11 = t3 - t2;
   double result = h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
   
   // Because slopes are 0, this creates an S-curve rather than a straight line
   Console.WriteLine($"Smooth transition value: {result}"); 




Ouput


.. terminal::

   Smooth transition value: 5


Examples
--------


.. admonition:: Example 1 :  Compare Linear and Hermite interpolation for sparsely compited sin(x)

   If sin(x) is give at 7 points between :math:`0` and :math:`\pi`. Interpolate for sin(x) for 100 points between :math:`0` and :math:`\pi` using linear and hermite spline and compare the plots.
   
   .. code-block:: csharp
   
      // Using linear interpolation
      ColVec x = Linspace(0, 2*pi, 7), s = Sin(x);
      ColVec xq = Linspace(0, 2*pi), sq = Interp1(x, s, xq);
      Scatter(x, s, "fob", 10); HoldOn();
      Plot(xq, sq, "g");
               
      // using hermite interpolation
      int j = 1;
      ColVec c = Cos(x);
      
      ColVec sh = Zeros(xq.Numel);
      for (int i = 0; i < xq.Numel; i++)
      {
          while (xq[i] > x[j]) j++;
   
          double x0 = x[j-1], x1 = x[j], y0 = s[j-1], y1 = s[j], m0 = c[j-1], m1 = c[j];
          double dx = x1 - x0, t = (xq[i] - x0) / dx, t2 = t * t, t3 = t2 * t;
   
          double h00 = 2 * t3 - 3 * t2 + 1, 
                 h10 = t3 - 2 * t2 + t,
                 h01 = -2 * t3 + 3 * t2, 
                 h11 = t3 - t2;
          sh[i] = h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
      }
      Plot(xq, sh, "r", 3);
      Plot(xq, Sin(xq), "--k", 2); HoldOff();
      SaveAs("hermite_vs_linear.png");
   
   
   .. figure:: images/hermite_vs_linear.png
      :align: center
      :alt: hermite_vs_linear.png
   
   




.. admonition:: Example 2 : 

   If a robot moves from point A to point B, a linear path causes an abrupt change in velocity at the corners. By using Hermite interpolation and specifying the desired entry/exit velocity vectors, we create a path that the robot can follow without stopping or jerking. 
   
   
   .. code-block:: csharp
   
      double[] t = [0, 5, 10];    // Time
      double[] pos = [0, 20, 50]; // Position
      double[] vel = [0, 10, 0];  // Specific velocities at those times
   

Key Difference: Hermite vs. Cubic Spline
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^

.. list-table:: 
   :header-rows: 1

   * - Feature
     - Hermite Interpolation
     - Cubic Spline
   * - **Input Requirements**
     - Requires :math:`y` and :math:`y'` (slopes)
     - Requires only :math:`y`
   * - **Local Control**
     - Changing one slope only affects the two adjacent segments
     - Changing one point can affect the entire curve
   * - **Complexity**
     - Mathematically simpler (local calculation)
     - Requires solving a system of equations (global)
     - 

Exercise: Animation of Slope Impact
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
**Task**: Observe how changing the slope :math:`dy` at the first point affects the plot of the function. 

.. code-block:: csharp

   //define hemitespline function
   double[] HermiteFun(double[] x, double[] y, double[] dy, double[] xq)
   {
       double[] yq = new double[xq.Length];
       int j = 1;
       for (int i = 0; i < xq.Length; i++)
       {
           while (xq[i] > x[j]) j++;
           double x0 = x[j-1], x1 = x[j], y0 = y[j-1], y1 = y[j], m0 = dy[j-1], m1 = dy[j];
           double dx = x1 - x0, t = (xq[i] - x0) / dx, t2 = t * t, t3 = t2 * t;
           double h00 = 2 * t3 - 3 * t2 + 1,
                  h10 = t3 - 2 * t2 + t,
                  h01 = -2 * t3 + 3 * t2,
                  h11 = t3 - t2;
           yq[i] = h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
       }
       return yq;
   }

   // define x and y
   double[] x = [0, 1];
   double[] y = [0, 0];

   // start with this slope
   double[] dy = [-1, 1];

   // define querry points
   double[] xq = Linspace(0, 1);
   double[] yq = HermiteFun(x, y, dy, xq);

   // plot the result.
   var plt = Plot(xq, yq, Linewidth: 2);
   Axis([0, 1, -0.3, 0.2]);

   // set up animation function
   byte[] animfun(int i)
   {
       dy[0] = Sin(pi + i * 0.02*pi);           // increase the starting slope
       plt.Ydata = HermiteFun(x, y, dy, xq);    // update interpolated values
       return GetFrame();                       //  return the frame
   }

   // Animate the plot
   AnimationMaker(animfun, "Impact_of_changing_slope_at_x_0.gif", 30, 100);



.. figure:: images/Impact_of_changing_slope_at_x_0.gif
   :align: center
   :alt: Impact_of_changing_slope_at_x_0.gif


</example>



.. admonition:: Example 5 :  Using Hermite Spline as Sin Approximator

   Lets use table of Sine and Cosine at 15 degrees interval given in table
   
   .. list-table:: 
      :header-rows: 1
   
      * - Angle (°)
        - Sine (:math:`\sin`)
        - Cosine (:math:`\cos`)
      * - 0°
        - :math:`0`
        - :math:`1`
      * - 15°
        - :math:`\cfrac{\sqrt{6} - \sqrt{2}}{4}`
        - :math:`\cfrac{\sqrt{6} + \sqrt{2}}{4}`
      * - 30°
        - :math:`\cfrac{1}{2}`
        - :math:`\cfrac{\sqrt{3}}{2}`
      * - 45°
        - :math:`\cfrac{\sqrt{2}}{2}`
        - :math:`\cfrac{\sqrt{2}}{2}`
      * - 60°
        - :math:`\cfrac{\sqrt{3}}{2}`
        - :math:`\cfrac{1}{2}`
      * - 75°
        - :math:`\cfrac{\sqrt{6} + \sqrt{2}}{4}`
        - :math:`\cfrac{\sqrt{6} - \sqrt{2}}{4}`
      * - 90°
        - :math:`1`
        - :math:`0`
   
   
   .. code-block:: csharp
   
      // compute square roots of 2 and 3;
      double sqrt2 = Sqrt(2), sqrt3 = Sqrt(3);
   
      // define arrays of angle, sine and cosines
      double[] Sines = [0, sqrt2*(sqrt3-1)/4, 0.5, sqrt2/2, sqrt3/2, sqrt2*(sqrt3+1)/4, 1];
      double[] Cosines = [1, sqrt2*(sqrt3+1)/4, sqrt3/2, sqrt2/2, 0.5, sqrt2*(sqrt3-1)/4, 0];
   
      double SineByHermite(double a)
      {
          double da = 15;
          int i = (int)(a/da);
          double t = (a - i*da)/da;
          if (t == 0)
              return Sines[i];
          else
          {
             
              double t2 = t * t, t3 = t2 * t, dx = da*pi/180;
              double y0 = Sines[i], y1 = Sines[i+1], m0 = Cosines[i], m1 = Cosines[i+1];
              double h00 = 2 * t3 - 3 * t2 + 1,  h10 = t3 - 2 * t2 + t,
                     h01 = -2 * t3 + 3 * t2,  h11 = t3 - t2;
              return h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
          }
      }
   
      double[] x = [.. Rand(20).Select(a => 80*a+10)];
      Console.WriteLine("""
            Angle  |  Sineapprox  |    Sine
          ---------+--------------+-------------
          """);
      foreach (double a in x)
          Console.WriteLine($"""
                {a:F2}  |   {SineByHermite(a):F6}   |  {Sin(a*pi/180):F6}
              """);
   
   
   

Ouput

   
   .. terminal::
   
        Angle  |  Sineapprox  |    Sine
      ---------+--------------+-------------
        34.54  |   0.566916   |  0.566922
        48.82  |   0.752600   |  0.752605
        56.07  |   0.829748   |  0.829754
        28.08  |   0.470762   |  0.470763
        61.54  |   0.879138   |  0.879139
        58.25  |   0.850333   |  0.850335
        76.19  |   0.971106   |  0.971107
        65.37  |   0.908973   |  0.908982
        62.34  |   0.885689   |  0.885692
        71.60  |   0.948861   |  0.948867
        20.63  |   0.352358   |  0.352362
        46.34  |   0.723462   |  0.723463
        71.22  |   0.946755   |  0.946761
        83.58  |   0.993720   |  0.993732
        51.53  |   0.782930   |  0.782940
        30.01  |   0.500139   |  0.500139
        50.59  |   0.772654   |  0.772663
        52.18  |   0.789949   |  0.789959
        45.73  |   0.716050   |  0.716051
        12.48  |   0.216062   |  0.216062

Hermite Interpolation
---------------------

Hermite Interpolation is a method of interpolating data points that accounts for not only the values of the function but also the values of its derivatives. While standard linear or polynomial interpolation only ensures the curve passes through the points :math:`(x_i, y_i)`. Hermite interpolation ensures the curve matches the "slope"(tangent) at those points as well. This results in a much smoother and more physically realistic transition between points, particularly in motion planning or structural deflection models where velocity or tangency must be continuous. 

1. The Cubic Hermite Spline
^^^^^^^^^^^^^^^^^^^^^^^^^^^
The most common form is the Cubic Hermite Spline. For a single interval between :math:`x_0` and :math:`x_1`
the interpolant is a third-degree polynomial.To construct it, we need four pieces of information: 
* The starting and ending values: :math:`y_0` and :math:`y_1` 
* The starting and ending derivatives (slopes): :math:`y'_0` and :math:`y'_1` 

The resulting curve is expressed using Hermite Basis Functions, which act as weights for the coordinates and the slopes.


.. code-block:: csharp

   ColVec t = Linspace(0, 1), t2 = t.Pow(2), t3 = t.Pow(3);
   ColVec h00 = 2 * t3 - 3 * t2 + 1, h10 = t3 - 2 * t2 + t,
          h01 = -2 * t3 + 3 * t2, h11 = t3 - t2;

   Plot(t, h00, "r", 3); HoldOn();
   Plot(t, h10, "g", 3);
   Plot(t, h01, "b", 3);
   Plot(t, h11, "k", 3); HoldOff();
   Legend(["h00", "h10", "h01", "h11"], MiddleLeft);
   SaveAs("hermite_modes.png");



.. figure:: images/hermite_modes.png
   :align: center
   :alt: hermite_modes.png

2. Implementation in SepalSolver
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
In SepalSolver, Hermite interpolation is often used when the user provides a "slope vector" alongside their dataset. This is common in trajectory generation where you know where a robot should be and how fast it should be moving at that specific moment. 

.. code-block:: csharp

   double[] x = [0.0, 1.0]; 
   double[] y = [0.0, 10.0];
   double[] dy = [0.0, 0.0]; // Zero velocity at start and end
   
   // Estimate value at x = 0.5
   double xq = 0.5;

   // Manually implementing Hermite interpolation
   double x0 = x[0], x1 = x[1], y0 = y[0], y1 = y[1], m0 = dy[0], m1 = dy[1];
   double dx = x1 - x0, t = (xq - x0) / dx, t2 = t * t, t3 = t2 * t;
   double h00 = 2 * t3 - 3 * t2 + 1, 
          h10 = t3 - 2 * t2 + t,
          h01 = -2 * t3 + 3 * t2, 
          h11 = t3 - t2;
   double result = h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
   
   // Because slopes are 0, this creates an S-curve rather than a straight line
   Console.WriteLine($"Smooth transition value: {result}"); 




Ouput


.. terminal::

   Smooth transition value: 5


Examples
--------


.. admonition:: Example 1 :  Compare Linear and Hermite interpolation for sparsely compited sin(x)

   If sin(x) is give at 7 points between :math:`0` and :math:`\pi`. Interpolate for sin(x) for 100 points between :math:`0` and :math:`\pi` using linear and hermite spline and compare the plots.
   
   .. code-block:: csharp
   
      // Using linear interpolation
      ColVec x = Linspace(0, 2*pi, 7), s = Sin(x);
      ColVec xq = Linspace(0, 2*pi), sq = Interp1(x, s, xq);
      Scatter(x, s, "fob", 10); HoldOn();
      Plot(xq, sq, "g");
               
      // using hermite interpolation
      int j = 1;
      ColVec c = Cos(x);
      
      ColVec sh = Zeros(xq.Numel);
      for (int i = 0; i < xq.Numel; i++)
      {
          while (xq[i] > x[j]) j++;
   
          double x0 = x[j-1], x1 = x[j], y0 = s[j-1], y1 = s[j], m0 = c[j-1], m1 = c[j];
          double dx = x1 - x0, t = (xq[i] - x0) / dx, t2 = t * t, t3 = t2 * t;
   
          double h00 = 2 * t3 - 3 * t2 + 1, 
                 h10 = t3 - 2 * t2 + t,
                 h01 = -2 * t3 + 3 * t2, 
                 h11 = t3 - t2;
          sh[i] = h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
      }
      Plot(xq, sh, "r", 3);
      Plot(xq, Sin(xq), "--k", 2); HoldOff();
      SaveAs("hermite_vs_linear.png");
   
   
   .. figure:: images/hermite_vs_linear.png
      :align: center
      :alt: hermite_vs_linear.png
   
   




.. admonition:: Example 2 : 

   If a robot moves from point A to point B, a linear path causes an abrupt change in velocity at the corners. By using Hermite interpolation and specifying the desired entry/exit velocity vectors, we create a path that the robot can follow without stopping or jerking. 
   
   
   .. code-block:: csharp
   
      double[] t = [0, 5, 10];    // Time
      double[] pos = [0, 20, 50]; // Position
      double[] vel = [0, 10, 0];  // Specific velocities at those times
   

Key Difference: Hermite vs. Cubic Spline
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^

.. list-table:: 
   :header-rows: 1

   * - Feature
     - Hermite Interpolation
     - Cubic Spline
   * - **Input Requirements**
     - Requires :math:`y` and :math:`y'` (slopes)
     - Requires only :math:`y`
   * - **Local Control**
     - Changing one slope only affects the two adjacent segments
     - Changing one point can affect the entire curve
   * - **Complexity**
     - Mathematically simpler (local calculation)
     - Requires solving a system of equations (global)
     - 

Exercise: Animation of Slope Impact
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
**Task**: Observe how changing the slope :math:`dy` at the first point affects the plot of the function. 

.. code-block:: csharp

   //define hemitespline function
   double[] HermiteFun(double[] x, double[] y, double[] dy, double[] xq)
   {
       double[] yq = new double[xq.Length];
       int j = 1;
       for (int i = 0; i < xq.Length; i++)
       {
           while (xq[i] > x[j]) j++;
           double x0 = x[j-1], x1 = x[j], y0 = y[j-1], y1 = y[j], m0 = dy[j-1], m1 = dy[j];
           double dx = x1 - x0, t = (xq[i] - x0) / dx, t2 = t * t, t3 = t2 * t;
           double h00 = 2 * t3 - 3 * t2 + 1,
                  h10 = t3 - 2 * t2 + t,
                  h01 = -2 * t3 + 3 * t2,
                  h11 = t3 - t2;
           yq[i] = h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
       }
       return yq;
   }

   // define x and y
   double[] x = [0, 1];
   double[] y = [0, 0];

   // start with this slope
   double[] dy = [-1, 1];

   // define querry points
   double[] xq = Linspace(0, 1);
   double[] yq = HermiteFun(x, y, dy, xq);

   // plot the result.
   var plt = Plot(xq, yq, Linewidth: 2);
   Axis([0, 1, -0.3, 0.2]);

   // set up animation function
   byte[] animfun(int i)
   {
       dy[0] = Sin(pi + i * 0.02*pi);           // increase the starting slope
       plt.Ydata = HermiteFun(x, y, dy, xq);    // update interpolated values
       return GetFrame();                       //  return the frame
   }

   // Animate the plot
   AnimationMaker(animfun, "Impact_of_changing_slope_at_x_0.gif", 30, 100);



.. figure:: images/Impact_of_changing_slope_at_x_0.gif
   :align: center
   :alt: Impact_of_changing_slope_at_x_0.gif


</example>



.. admonition:: Example 5 :  Using Hermite Spline as Sin Approximator

   Lets use table of Sine and Cosine at 15 degrees interval given in table
   
   .. list-table:: 
      :header-rows: 1
   
      * - Angle (°)
        - Sine (:math:`\sin`)
        - Cosine (:math:`\cos`)
      * - 0°
        - :math:`0`
        - :math:`1`
      * - 15°
        - :math:`\cfrac{\sqrt{6} - \sqrt{2}}{4}`
        - :math:`\cfrac{\sqrt{6} + \sqrt{2}}{4}`
      * - 30°
        - :math:`\cfrac{1}{2}`
        - :math:`\cfrac{\sqrt{3}}{2}`
      * - 45°
        - :math:`\cfrac{\sqrt{2}}{2}`
        - :math:`\cfrac{\sqrt{2}}{2}`
      * - 60°
        - :math:`\cfrac{\sqrt{3}}{2}`
        - :math:`\cfrac{1}{2}`
      * - 75°
        - :math:`\cfrac{\sqrt{6} + \sqrt{2}}{4}`
        - :math:`\cfrac{\sqrt{6} - \sqrt{2}}{4}`
      * - 90°
        - :math:`1`
        - :math:`0`
   
   
   .. code-block:: csharp
   
      // compute square roots of 2 and 3;
      double sqrt2 = Sqrt(2), sqrt3 = Sqrt(3);
   
      // define arrays of angle, sine and cosines
      double[] Sines = [0, sqrt2*(sqrt3-1)/4, 0.5, sqrt2/2, sqrt3/2, sqrt2*(sqrt3+1)/4, 1];
      double[] Cosines = [1, sqrt2*(sqrt3+1)/4, sqrt3/2, sqrt2/2, 0.5, sqrt2*(sqrt3-1)/4, 0];
   
      double SineByHermite(double a)
      {
          double da = 15;
          int i = (int)(a/da);
          double t = (a - i*da)/da;
          if (t == 0)
              return Sines[i];
          else
          {
             
              double t2 = t * t, t3 = t2 * t, dx = da*pi/180;
              double y0 = Sines[i], y1 = Sines[i+1], m0 = Cosines[i], m1 = Cosines[i+1];
              double h00 = 2 * t3 - 3 * t2 + 1,  h10 = t3 - 2 * t2 + t,
                     h01 = -2 * t3 + 3 * t2,  h11 = t3 - t2;
              return h00 * y0 + h10 * dx * m0 + h01 * y1 + h11 * dx * m1;
          }
      }
   
      double[] x = [.. Rand(20).Select(a => 80*a+10)];
      Console.WriteLine("""
            Angle  |  Sineapprox  |    Sine
          ---------+--------------+-------------
          """);
      foreach (double a in x)
          Console.WriteLine($"""
                {a:F2}  |   {SineByHermite(a):F6}   |  {Sin(a*pi/180):F6}
              """);
   
   
   

Ouput

   
   .. terminal::
   
        Angle  |  Sineapprox  |    Sine
      ---------+--------------+-------------
        42.45  |   0.674950   |  0.674953
        74.85  |   0.965228   |  0.965228
        64.62  |   0.903490   |  0.903498
        79.04  |   0.981764   |  0.981771
        23.74  |   0.402507   |  0.402512
        57.28  |   0.841324   |  0.841327
        37.54  |   0.609365   |  0.609372
        58.25  |   0.850310   |  0.850311
        70.22  |   0.941002   |  0.941011
        73.27  |   0.957652   |  0.957654
        56.10  |   0.830040   |  0.830045
        19.58  |   0.335050   |  0.335054
        60.23  |   0.868028   |  0.868028
        62.09  |   0.883653   |  0.883655
        50.81  |   0.774995   |  0.775004
        52.35  |   0.791726   |  0.791736
        16.30  |   0.280606   |  0.280607
        22.90  |   0.389109   |  0.389113
        38.67  |   0.624781   |  0.624788
        46.44  |   0.724653   |  0.724654

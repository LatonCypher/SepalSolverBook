NonLinear Optimization
**********************

Nonlinear optimization (also known as nonlinear programming, or NLP) deals with the problem of finding an optimal input vector :math:`x \in \mathbb{R}^n` that minimizes or maximizes an objective function subject to a set of equality and inequality constraints, where at least one of the functions involved is nonlinear.

Mathematical Formulation
------------------------
The canonical minimization formulation of a nonlinear optimization problem is defined as:

.. math::

   \min_{x \in \mathbb{R}^n} f(x)



.. math::

   g_i(x) \le 0, \quad i = 1, \dots, m



.. math::

   h_j(x) = 0, \quad j = 1, \dots, p


where:

* :math:`f: \mathbb{R}^n \to \mathbb{R}` is the objective function.
* :math:`g_i: \mathbb{R}^n \to \mathbb{R}` are the inequality constraint functions.
* :math:`h_j: \mathbb{R}^n \to \mathbb{R}` are the equality constraint functions.
* :math:`\Omega = \{x \in \mathbb{R}^n \mid g_i(x) \le 0, \; h_j(x) = 0\}` defines the feasible region.

The sepalsolver library provides a suite of optimization algorithms for solving nonlinear optimization problems, 
including gradient-based methods, derivative-free methods, and global optimization techniques.


.. admonition:: Example 1 :  Rosenbrook funcion with constraint 

   
   The goal is to find the parameter vector :math:`\mathbf{x} = [x_0, x_1]^T` that 
   minimizes the non - convex Rosenbrock objective function:
   
   
   .. math::
   
      \min_{\mathbf{ x} } f(x_0, x_1) = 100(x_1 - x_0 ^ 2) ^ 2 + (1 - x_0) ^ 2
   
   
   subject to the non-linear inequality constraint restricting the domain to the unit disk:
   
   .. math::
   
      g(\mathbf{ x}) = x_0 ^ 2 + x_1 ^ 2 - 1 \le 0
   
   
   * **Initial Guess**: 
   :math:`\mathbf{ x}_0 = (0, 0)`
   
   
   .. code-block:: csharp
   
      static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
      static ColVec Ineq(ColVec x) => Pow(x[0], 2) + Pow(x[1], 2) - 1;
      ColVec x0 = [0, 0];
      var result = Fmincon(fun, x0, Ineq);
      Console.WriteLine($"x = {result.x.T}");
   
   
   

Ouput

   
   .. terminal::
   
      x = 
         0.7864    0.6177
      



.. admonition:: Example 2 :  Rosenbrook funcion with constraint, Lower and Upperbound

   
   
   .. code-block:: csharp
   
      // Define the quadratic objective function
      static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
   
      // Define Inequality constraint
      static ColVec Ineq(ColVec x) => Pow(x[0] - 0.333, 2) + Pow(x[1] - 0.333, 2) - 0.11111;
   
      ColVec lb = [0.0, 0.2], ub = [0.5, 0.8], x0 = [0.25, 0.25];
   
      // Solve the optimization problem
      var result = Fmincon(fun, x0, Ineq, null, lb, ub);
      Console.WriteLine($"x = {result.x.T}");
   
   
   

Ouput

   
   .. terminal::
   
      x = 
         0.5000    0.2500
      




.. admonition:: Example 3 :  Rosenbrock function with constraint, Lower and Upperbound </example>

   
   Minimizes the Rosenbrock objective subject to a shifted circular inequality constraint combined with explicit lower (lb) and upper (ub) parameter boundaries:
   
   
   .. math::
   
      g(\mathbf{x}) = (x_0 - 0.333)^2 + (x_1 - 0.333)^2 - 0.11111 \le 0
   
   
   
   .. math::
   
      0.0 \le x_0 \le 0.5, \quad 0.2 \le x_1 \le 0.8
   
   
   
   
   .. code-block:: csharp
   
      // Define the objective function
      static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
      // Define Inequality constraint
      static ColVec Ineq(ColVec x) => Pow(x[0] - 0.333, 2) + Pow(x[1] - 0.333, 2) - 0.11111;
   
      ColVec lb = [0.0, 0.2], ub = [0.5, 0.8], x0 = [0.25, 0.25];
   
      // Solve the constrained optimization problem
      var result = Fmincon(fun, x0, Ineq, null, lb, ub);
      Console.WriteLine($"x = {result.x.T}");
   
   
   

Ouput

   
   .. terminal::
   
      x = 
         0.5000    0.2500
      



.. admonition:: Example 4 :  Unconstrained Derivative-Free Optimization with Fminsearch 

   
   When gradient information is unavailable or the objective is non-differentiable, optimzation can still be performed using Fminsearch.
   
   Fminsearch uses the Nelder-Mead Simplex algorithm to locate the unconstrained global minimum at :math:`\mathbf{x}^* = (1, 1)` where :math:`f(\mathbf{x}^*) = 0`.
   
   * Initial Guess: :math:`\mathbf{x}_0 = (-1.2, 1.0)`
   
   
   .. code-block:: csharp
   
      // Define unconstrained objective function
      static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
      ColVec x0 = [-1.2, 1.0];
   
      // Solve using Nelder-Mead direct search
      var result = Fminsearch(fun, x0);
      Console.WriteLine($"x = {result.x.T}");
   
   
   

Ouput

   
   .. terminal::
   
      x = 
         1.0000    1.0000
      


.. admonition:: Example 5 :  Global Stochastic Optimization with Genetic Algorithm 

   
   For non-convex or multimodal objective functions where gradient-based solvers risk getting trapped in local minima, the Genetic Algorithm (GA) uses population-based operators to explore bounded search spaces without requiring an initial guess.
   
   
   .. math::
   
      -2.0 \le x_0 \le 2.0, \quad -2.0 \le x_1 \le 2.0
   
   
   
   .. code-block:: csharp
   
      // Define the objective function
      static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
   
      ColVec lb = [-2.0, -2.0], ub = [2.0, 2.0];
   
      // Configure GA options
   
      var opts = OptimSet(
          Display: true,
          PopulationSize: 80,
          MaxIter: 150,
          MaxFunEvals: 80 * 150,
          MaxStallGenerations: 50,
          FuncTol: 1e-6
      );
   
      var (xBest, isConverged, fval, ineq, eq) = Ga(fun,lb, ub,   options: opts);
   
      // Solve for global minimum within bounds
      Console.WriteLine($"\nConverged: {isConverged}");
      Console.WriteLine($"Best x:    [{xBest[0]:F6}, {xBest[1]:F6}]  (Exact: [1, 1])");
      Console.WriteLine($"Best f(x): {fval:F6}                 (Exact: 0)");
      
   
   
   

Ouput

   
   .. terminal::
   
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
            1           80           0.60600          451.735             0                0        
            2           120          0.02035          92.1651             0                0        
            3           160          0.02035          39.4876             0                1        
            4           200          0.02035          16.4577             0                2        
            5           240          0.02035          7.72054             0                3        
            6           280          0.02035          3.84249             0                4        
            7           320          0.02035          2.38225             0                5        
            8           360          0.02035          1.60349             0                6        
            9           400          0.02035          1.22873             0                7        
           10           440          0.02035          0.93167             0                8        
           11           480          0.02035          0.81583             0                9        
           12           520          0.02035          0.68161             0               10        
           13           560          0.02035          0.51124             0               11        
           14           600          0.01910          0.43081             0                0        
           15           640          0.01910          0.38935             0                1        
           16           680          0.01843          0.34227             0                0        
           17           720          0.01843          0.29285             0                1        
           18           760          0.01843          0.27874             0                2        
           19           800          0.01843          0.25805             0                3        
           20           840          0.01843          0.24015             0                4        
           21           880          0.01843          0.21791             0                5        
           22           920          0.00222          0.19543             0                0        
           23           960          0.00222          0.17447             0                1        
           24          1000          0.00222          0.15570             0                2        
           25          1040          0.00222          0.14348             0                3        
           26          1080          0.00222          0.12220             0                4        
           27          1120          0.00222          0.10287             0                5        
           28          1160          0.00222          0.08964             0                6        
           29          1200        3.332e-004         0.07662             0                0        
           30          1240        3.332e-004         0.07019             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280        3.332e-004         0.06244             0                2        
           32          1320        3.332e-004         0.05597             0                3        
           33          1360        3.332e-004         0.04559             0                4        
           34          1400        3.332e-004         0.03878             0                5        
           35          1440        3.332e-004         0.02963             0                6        
           36          1480        2.942e-004         0.02118             0                0        
           37          1520        2.288e-004         0.01132             0                0        
           38          1560        5.320e-005         0.00691             0                0        
           39          1600        5.320e-005         0.00462             0                1        
           40          1640        5.320e-005         0.00309             0                2        
           41          1680        5.320e-005         0.00226             0                3        
           42          1720        5.320e-005         0.00120             0                4        
           43          1760        5.320e-005       6.495e-004            0                5        
           44          1800        5.320e-005       4.149e-004            0                6        
           45          1840        5.320e-005       3.411e-004            0                7        
           46          1880        5.320e-005       3.157e-004            0                8        
           47          1920        5.320e-005       3.020e-004            0                9        
           48          1960        5.320e-005       2.905e-004            0               10        
           49          2000        5.320e-005       2.790e-004            0               11        
           50          2040        5.320e-005       2.738e-004            0               12        
           51          2080        5.320e-005       2.712e-004            0               13        
           52          2120        5.320e-005       2.694e-004            0               14        
           53          2160        5.320e-005       2.680e-004            0               15        
           54          2200        5.320e-005       2.667e-004            0               16        
           55          2240        5.320e-005       2.637e-004            0               17        
           56          2280        5.320e-005       2.628e-004            0               18        
           57          2320        5.320e-005       2.625e-004            0               19        
           58          2360        5.320e-005       2.622e-004            0               20        
           59          2400        5.320e-005       2.618e-004            0               21        
           60          2440        5.320e-005       2.615e-004            0               22        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480        1.927e-005       2.581e-004            0                0        
           62          2520        1.927e-005       2.578e-004            0                1        
           63          2560        9.604e-006       2.436e-004            0                0        
           64          2600        9.604e-006       2.405e-004            0                1        
           65          2640        9.604e-006       2.343e-004            0                2        
           66          2680        9.604e-006       2.321e-004            0                3        
           67          2720        9.604e-006       2.280e-004            0                4        
           68          2760        9.604e-006       2.267e-004            0                5        
           69          2800        9.604e-006       2.204e-004            0                6        
           70          2840        9.604e-006       2.136e-004            0                7        
           71          2880        9.604e-006       2.060e-004            0                8        
           72          2920        9.604e-006       2.011e-004            0                9        
           73          2960        9.604e-006       1.949e-004            0               10        
           74          3000        9.604e-006       1.836e-004            0               11        
           75          3040        9.604e-006       1.624e-004            0               12        
           76          3080        9.604e-006       1.484e-004            0               13        
           77          3120        9.604e-006       1.354e-004            0               14        
           78          3160        9.604e-006       1.260e-004            0               15        
           79          3200        9.604e-006       1.152e-004            0               16        
           80          3240        9.604e-006       1.022e-004            0               17        
           81          3280        1.070e-006       9.747e-005            0                0        
           82          3320        1.070e-006       8.927e-005            0                1        
           83          3360        1.070e-006       8.089e-005            0                2        
           84          3400        1.070e-006       7.394e-005            0                3        
           85          3440        1.070e-006       7.051e-005            0                4        
           86          3480        1.070e-006       6.436e-005            0                5        
           87          3520        1.070e-006       6.018e-005            0                6        
           88          3560        1.070e-006       5.491e-005            0                7        
           89          3600        1.070e-006       4.955e-005            0                8        
           90          3640        1.070e-006       4.585e-005            0                9        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680        1.070e-006       4.379e-005            0               10        
           92          3720        1.070e-006       3.989e-005            0               11        
           93          3760        1.070e-006       3.849e-005            0               12        
           94          3800        1.070e-006       3.463e-005            0               13        
           95          3840        1.070e-006       2.939e-005            0               14        
           96          3880        1.070e-006       2.564e-005            0               15        
           97          3920        1.070e-006       2.164e-005            0               16        
           98          3960        1.070e-006       1.815e-005            0               17        
           99          4000        1.070e-006       1.541e-005            0               18        
           100         4040        1.070e-006       1.397e-005            0               19        
           101         4080        1.070e-006       1.348e-005            0               20        
           102         4120        1.070e-006       1.285e-005            0               21        
           103         4160        1.070e-006       1.230e-005            0               22        
           104         4200        1.070e-006       1.170e-005            0               23        
           105         4240        1.070e-006       1.136e-005            0               24        
           106         4280        1.070e-006       1.098e-005            0               25        
           107         4320        1.070e-006       1.063e-005            0               26        
           108         4360        1.070e-006       9.936e-006            0               27        
           109         4400        1.070e-006       9.227e-006            0               28        
           110         4440        1.070e-006       8.541e-006            0               29        
           111         4480        1.070e-006       7.807e-006            0               30        
           112         4520        1.070e-006       6.726e-006            0               31        
           113         4560        1.070e-006       6.352e-006            0               32        
      Stopping: population converged.
      
      Converged: True
      Best x:    [1.001013, 1.002007]  (Exact: [1, 1])
      Best f(x): 0.000001                 (Exact: 0)


.. admonition:: Example 6 :  Constrained Global Optimization with Genetic Algorithm

   
   When optimization variables are subject to nonlinear inequality constraints
   g(x) &lt;= 0, the Genetic Algorithm (GA) enforces feasibility via direct
   constraint-domination ranking—evaluating the objective only on feasible
   candidates and driving the population toward the active constraint boundary
   without requiring derivatives or penalty-weight tuning.
   
   
   .. math::
   
      \min_{x_0, x_1} \; (x_0 - 2)^2 + (x_1 - 1)^2
   
   
   .. math::
   
      g_0(x) = x_0^2 + x_1^2 - 1 \le 0, \quad g_1(x) = x_0 - 2x_1^2 - 0.5 \le 0
   
   
   .. math::
   
      -2.0 \le x_0 \le 3.0, \quad -2.0 \le x_1 \le 3.0
   
   
   
   .. code-block:: csharp
   
      // Define the objective function: squared distance to (2, 1)
      static double fun(ColVec x) => Pow(x[0] - 2.0, 2) + Pow(x[1] - 1.0, 2);
   
      // Define nonlinear inequality constraints: g(x) <= 0
      static ColVec funInEq(ColVec x) =>
      [
          x[0] * x[0] + x[1] * x[1] - 1.0,      // Inside unit circle
          x[0] - 2.0 * x[1] * x[1] - 0.5        // Left of parabola
      ];
   
      ColVec lb = [-2.0, -2.0], ub = [3.0, 3.0];
   
      // Configure GA options
      var opts = OptimSet(
          Display: true,
          PopulationSize: 80,
          MaxIter: 150,
          MaxFunEvals: 80 * 150,
          MaxStallGenerations: 30,
          FuncTol: 1e-6
      );
   
      // Solve for constrained global minimum within bounds
      var (xBest, isConverged, fval, ineq, eq) = Ga(
          fun,
          lb,
          ub,
          funInEq: funInEq,
          options: opts
      );
   
      Console.WriteLine($"\nConverged: {isConverged}");
      Console.WriteLine($"Best x:    [{xBest[0]:F6}, {xBest[1]:F6}]  (Exact: [0.894427, 0.447214])");
      Console.WriteLine($"Best f(x): {fval:F6}                 (Exact: 1.527864)");
      Console.WriteLine($"g0(x):     {ineq[0]:E3}  (<= 0)");
      Console.WriteLine($"g1(x):     {ineq[1]:E3}  (<= 0)");
   
   
   

Ouput

   
   .. terminal::
   
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
            1            9           2.29346          0.65634          235.514             0        
            2           20           1.85543          1.27805          17.3848             0        
            3           46           1.77428          3.11128          1.65071             0        
            4           71           1.77428          4.63450          0.04545             1        
            5           97           1.60853          4.38201             0                0        
            6           129          1.60853          3.57351             0                1        
            7           162          1.60853          3.00590             0                2        
            8           191          1.60853          2.64842             0                3        
            9           218          1.60853          2.39072             0                4        
           10           246          1.60853          2.26870             0                5        
           11           277          1.60853          2.15116             0                6        
           12           306          1.59828          2.06274             0                0        
           13           332          1.59828          1.99166             0                1        
           14           360          1.59828          1.90416             0                2        
           15           385          1.59828          1.85657             0                3        
           16           408          1.59828          1.81586             0                4        
           17           434          1.59828          1.76806             0                5        
           18           463          1.59828          1.71412             0                6        
           19           489          1.59828          1.68742             0                7        
           20           517          1.59828          1.66160             0                8        
           21           549          1.57905          1.64669             0                0        
           22           578          1.55097          1.62982             0                0        
           23           608          1.55097          1.61593             0                1        
           24           633          1.55097          1.60771             0                2        
           25           659          1.55097          1.59745             0                3        
           26           681          1.55097          1.58930             0                4        
           27           706          1.54905          1.58177             0                0        
           28           736          1.54796          1.57494             0                0        
           29           754          1.54796          1.57214             0                1        
           30           779          1.53704          1.56780             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           809          1.53704          1.56149             0                1        
           32           833          1.53704          1.55836             0                2        
           33           863          1.53704          1.55426             0                3        
           34           889          1.53704          1.55159             0                4        
           35           913          1.53704          1.54881             0                5        
           36           933          1.53704          1.54737             0                6        
           37           956          1.53704          1.54618             0                7        
           38           980          1.53704          1.54512             0                8        
           39          1003          1.53704          1.54457             0                9        
           40          1035          1.53704          1.54342             0               10        
           41          1063          1.53704          1.54256             0               11        
           42          1085          1.53704          1.54198             0               12        
           43          1107          1.53704          1.54162             0               13        
           44          1130          1.53692          1.54106             0                0        
           45          1154          1.53692          1.54068             0                1        
           46          1178          1.53692          1.54034             0                2        
           47          1202          1.53692          1.54001             0                3        
           48          1222          1.53659          1.53983             0                0        
           49          1241          1.53659          1.53971             0                1        
           50          1262          1.53659          1.53963             0                2        
           51          1283          1.53659          1.53955             0                3        
           52          1304          1.53659          1.53942             0                4        
           53          1324          1.53659          1.53931             0                5        
           54          1345          1.53659          1.53922             0                6        
           55          1370          1.53659          1.53913             0                7        
           56          1393          1.53659          1.53902             0                8        
           57          1415          1.53659          1.53882             0                9        
           58          1434          1.53659          1.53863             0               10        
           59          1456          1.53627          1.53830             0                0        
           60          1476          1.53580          1.53792             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1501          1.53580          1.53752             0                1        
           62          1524          1.53580          1.53717             0                2        
           63          1548          1.53580          1.53696             0                3        
           64          1573          1.53580          1.53681             0                4        
           65          1599          1.53580          1.53671             0                5        
           66          1623          1.53580          1.53664             0                6        
           67          1640          1.53580          1.53660             0                7        
           68          1657          1.53570          1.53656             0                0        
           69          1679          1.53570          1.53654             0                1        
           70          1698          1.53570          1.53650             0                2        
           71          1716          1.53570          1.53648             0                3        
           72          1738          1.53570          1.53644             0                4        
           73          1761          1.53570          1.53641             0                5        
           74          1784          1.53570          1.53640             0                6        
           75          1806          1.53552          1.53634             0                0        
           76          1821          1.53552          1.53631             0                1        
           77          1846          1.53552          1.53628             0                2        
           78          1870          1.53552          1.53622             0                3        
           79          1891          1.53552          1.53617             0                4        
           80          1913          1.53552          1.53612             0                5        
           81          1935          1.53552          1.53606             0                6        
           82          1964          1.53552          1.53601             0                7        
           83          1993          1.53552          1.53597             0                8        
           84          2012          1.53552          1.53595             0                9        
           85          2037          1.53533          1.53589             0                0        
           86          2059          1.53533          1.53585             0                1        
           87          2084          1.53533          1.53581             0                2        
           88          2110          1.53533          1.53576             0                3        
           89          2134          1.53533          1.53573             0                4        
           90          2148          1.53533          1.53571             0                5        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2172          1.53533          1.53568             0                6        
           92          2197          1.53533          1.53566             0                7        
           93          2218          1.53533          1.53564             0                8        
           94          2244          1.53533          1.53562             0                9        
           95          2269          1.53533          1.53561             0               10        
           96          2300          1.53533          1.53559             0               11        
           97          2325          1.53533          1.53557             0               12        
           98          2347          1.53533          1.53556             0               13        
           99          2362          1.53533          1.53554             0               14        
           100         2387          1.53533          1.53553             0               15        
           101         2403          1.53533          1.53552             0               16        
           102         2424          1.53533          1.53550             0               17        
           103         2448          1.53533          1.53549             0               18        
           104         2467          1.53533          1.53548             0               19        
           105         2487          1.53533          1.53547             0               20        
           106         2511          1.53533          1.53546             0               21        
           107         2533          1.53533          1.53545             0               22        
           108         2558          1.53533          1.53544             0               23        
           109         2583          1.53533          1.53543             0               24        
           110         2606          1.53533          1.53542             0               25        
           111         2627          1.53533          1.53541             0               26        
           112         2644          1.53533          1.53541             0               27        
           113         2671          1.53533          1.53540             0               28        
           114         2692          1.53533          1.53539             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.867108, 0.498113]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.535334                 (Exact: 1.527864)
      g0(x):     -6.917E-006  (<= 0)
      g1(x):     -1.291E-001  (<= 0)


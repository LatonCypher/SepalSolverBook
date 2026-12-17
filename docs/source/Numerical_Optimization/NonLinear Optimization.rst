NonLinear Optimization
======================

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
            1           80           0.11775          301.145             0                0        
            2           120          0.11775          84.8443             0                1        
            3           160          0.11775          33.6801             0                2        
            4           200          0.08053          14.2232             0                0        
            5           240          0.08053          7.12443             0                1        
            6           280          0.04377          3.31929             0                0        
            7           320          0.04377          1.89203             0                1        
            8           360          0.04377          1.24038             0                2        
            9           400          0.02690          0.88853             0                0        
           10           440          0.02690          0.65521             0                1        
           11           480          0.02690          0.53414             0                2        
           12           520          0.02690          0.41235             0                3        
           13           560          0.02690          0.37090             0                4        
           14           600          0.02690          0.31765             0                5        
           15           640          0.02690          0.28558             0                6        
           16           680          0.02690          0.24849             0                7        
           17           720          0.02690          0.22945             0                8        
           18           760          0.02690          0.19213             0                9        
           19           800          0.02690          0.17540             0               10        
           20           840          0.02690          0.14464             0               11        
           21           880          0.02690          0.12708             0               12        
           22           920        6.889e-004         0.10944             0                0        
           23           960        6.889e-004         0.10035             0                1        
           24          1000        6.889e-004         0.09216             0                2        
           25          1040        6.889e-004         0.08425             0                3        
           26          1080        6.889e-004         0.07865             0                4        
           27          1120        6.889e-004         0.06979             0                5        
           28          1160        6.889e-004         0.06345             0                6        
           29          1200        6.889e-004         0.05841             0                7        
           30          1240        6.889e-004         0.05060             0                8        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280        6.889e-004         0.04659             0                9        
           32          1320        6.889e-004         0.04158             0               10        
           33          1360        6.889e-004         0.03678             0               11        
           34          1400        6.889e-004         0.03170             0               12        
           35          1440        6.889e-004         0.02763             0               13        
           36          1480        6.889e-004         0.02604             0               14        
           37          1520        6.889e-004         0.02523             0               15        
           38          1560        6.889e-004         0.02448             0               16        
           39          1600        6.889e-004         0.02397             0               17        
           40          1640        6.889e-004         0.02373             0               18        
           41          1680        6.889e-004         0.02349             0               19        
           42          1720        6.889e-004         0.02323             0               20        
           43          1760        6.889e-004         0.02261             0               21        
           44          1800        6.889e-004         0.02193             0               22        
           45          1840        6.889e-004         0.02156             0               23        
           46          1880        6.889e-004         0.02137             0               24        
           47          1920        6.889e-004         0.02095             0               25        
           48          1960        6.889e-004         0.02009             0               26        
           49          2000        6.889e-004         0.01902             0               27        
           50          2040        6.889e-004         0.01772             0               28        
           51          2080        6.889e-004         0.01671             0               29        
           52          2120        6.889e-004         0.01603             0               30        
           53          2160        6.889e-004         0.01543             0               31        
           54          2200        6.889e-004         0.01493             0               32        
           55          2240        6.889e-004         0.01453             0               33        
           56          2280        6.889e-004         0.01407             0               34        
           57          2320        5.308e-004         0.01355             0                0        
           58          2360        5.308e-004         0.01317             0                1        
           59          2400        5.308e-004         0.01279             0                2        
           60          2440        5.308e-004         0.01243             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480        5.308e-004         0.01210             0                4        
           62          2520        5.308e-004         0.01199             0                5        
           63          2560        5.308e-004         0.01184             0                6        
           64          2600        5.308e-004         0.01163             0                7        
           65          2640        5.308e-004         0.01159             0                8        
           66          2680        5.308e-004         0.01149             0                9        
           67          2720        5.308e-004         0.01141             0               10        
           68          2760        5.308e-004         0.01133             0               11        
           69          2800        5.308e-004         0.01121             0               12        
           70          2840        5.308e-004         0.01118             0               13        
           71          2880        5.308e-004         0.01080             0               14        
           72          2920        5.308e-004         0.01049             0               15        
           73          2960        5.308e-004         0.01018             0               16        
           74          3000        5.308e-004         0.00999             0               17        
           75          3040        5.308e-004         0.00955             0               18        
           76          3080        5.308e-004         0.00940             0               19        
           77          3120        5.308e-004         0.00914             0               20        
           78          3160        5.308e-004         0.00897             0               21        
           79          3200        5.308e-004         0.00876             0               22        
           80          3240        5.308e-004         0.00838             0               23        
           81          3280        5.308e-004         0.00801             0               24        
           82          3320        3.768e-004         0.00763             0                0        
           83          3360        3.768e-004         0.00713             0                1        
           84          3400        3.768e-004         0.00646             0                2        
           85          3440        3.768e-004         0.00610             0                3        
           86          3480        3.768e-004         0.00556             0                4        
           87          3520        3.693e-004         0.00466             0                0        
           88          3560        1.617e-004         0.00393             0                0        
           89          3600        1.617e-004         0.00323             0                1        
           90          3640        1.617e-004         0.00231             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680        1.617e-004         0.00149             0                3        
           92          3720        1.370e-004       9.702e-004            0                0        
           93          3760        1.370e-004       7.167e-004            0                1        
           94          3800        1.370e-004       5.883e-004            0                2        
           95          3840        1.370e-004       4.803e-004            0                3        
           96          3880        1.370e-004       4.146e-004            0                4        
           97          3920        1.370e-004       3.489e-004            0                5        
           98          3960        1.245e-004       3.010e-004            0                0        
           99          4000        1.245e-004       2.802e-004            0                1        
           100         4040        1.245e-004       2.559e-004            0                2        
           101         4080        1.245e-004       2.332e-004            0                3        
           102         4120        1.245e-004       2.131e-004            0                4        
           103         4160        1.245e-004       1.950e-004            0                5        
           104         4200        1.245e-004       1.872e-004            0                6        
           105         4240        1.245e-004       1.837e-004            0                7        
           106         4280        1.245e-004       1.811e-004            0                8        
           107         4320        1.245e-004       1.797e-004            0                9        
           108         4360        1.245e-004       1.781e-004            0               10        
           109         4400        1.245e-004       1.769e-004            0               11        
           110         4440        1.245e-004       1.755e-004            0               12        
           111         4480        1.245e-004       1.727e-004            0               13        
           112         4520        1.245e-004       1.717e-004            0               14        
           113         4560        1.245e-004       1.704e-004            0               15        
           114         4600        1.245e-004       1.703e-004            0               16        
           115         4640        1.245e-004       1.693e-004            0               17        
           116         4680        1.245e-004       1.678e-004            0               18        
           117         4720        1.245e-004       1.645e-004            0               19        
           118         4760        1.245e-004       1.633e-004            0               20        
           119         4800        1.245e-004       1.624e-004            0               21        
           120         4840        1.245e-004       1.601e-004            0               22        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880        1.161e-004       1.566e-004            0                0        
           122         4920        1.161e-004       1.549e-004            0                1        
           123         4960        1.161e-004       1.536e-004            0                2        
           124         5000        1.161e-004       1.506e-004            0                3        
           125         5040        1.161e-004       1.485e-004            0                4        
           126         5080        1.161e-004       1.472e-004            0                5        
           127         5120        1.161e-004       1.443e-004            0                6        
           128         5160        1.161e-004       1.417e-004            0                7        
           129         5200        1.161e-004       1.392e-004            0                8        
           130         5240        1.161e-004       1.375e-004            0                9        
           131         5280        1.136e-004       1.353e-004            0                0        
           132         5320        1.136e-004       1.330e-004            0                1        
           133         5360        1.120e-004       1.316e-004            0                0        
           134         5400        1.120e-004       1.299e-004            0                1        
           135         5440        1.120e-004       1.269e-004            0                2        
           136         5480        1.120e-004       1.247e-004            0                3        
           137         5520        1.120e-004       1.227e-004            0                4        
           138         5560        1.120e-004       1.197e-004            0                5        
           139         5600        1.093e-004       1.172e-004            0                0        
           140         5640        1.093e-004       1.166e-004            0                1        
           141         5680        1.084e-004       1.161e-004            0                2        
           142         5720        1.084e-004       1.158e-004            0                3        
           143         5760        1.066e-004       1.153e-004            0                0        
           144         5800        1.066e-004       1.151e-004            0                1        
           145         5840        1.066e-004       1.148e-004            0                2        
           146         5880        1.066e-004       1.145e-004            0                3        
           147         5920        1.060e-004       1.141e-004            0                4        
           148         5960        1.055e-004       1.134e-004            0                0        
           149         6000        1.055e-004       1.130e-004            0                1        
           150         6040        1.055e-004       1.125e-004            0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [1.010269, 1.020670]  (Exact: [1, 1])
      Best f(x): 0.000106                 (Exact: 0)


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
            1            8           2.18086          0.54490          136.455             0        
            2           18           1.61913          1.34459          12.0875             0        
            3           32           1.61913          2.39732          2.39742             1        
            4           61           1.61913          4.62811          0.15606             2        
            5           92           1.61913          5.50378             0                3        
            6           122          1.61913          4.51116             0                4        
            7           154          1.61913          3.73930             0                5        
            8           187          1.61913          3.20036             0                6        
            9           213          1.61913          2.87714             0                7        
           10           244          1.61913          2.64563             0                8        
           11           277          1.61913          2.46227             0                9        
           12           307          1.61913          2.33335             0               10        
           13           337          1.61913          2.23794             0               11        
           14           362          1.61913          2.12545             0               12        
           15           391          1.61913          2.01592             0               13        
           16           422          1.60705          1.94277             0                0        
           17           449          1.60705          1.88811             0                1        
           18           474          1.60705          1.84164             0                2        
           19           502          1.60705          1.80328             0                3        
           20           524          1.60705          1.77380             0                4        
           21           553          1.56254          1.74059             0                0        
           22           576          1.56254          1.72290             0                1        
           23           601          1.56254          1.70470             0                2        
           24           624          1.56254          1.69233             0                3        
           25           644          1.56254          1.67731             0                4        
           26           671          1.55014          1.66121             0                0        
           27           696          1.55014          1.64720             0                1        
           28           725          1.55014          1.62886             0                2        
           29           754          1.55014          1.61900             0                3        
           30           781          1.54945          1.61060             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           802          1.54945          1.60424             0                1        
           32           825          1.54685          1.59935             0                0        
           33           852          1.54685          1.59167             0                1        
           34           873          1.54424          1.58652             0                0        
           35           894          1.54424          1.58297             0                1        
           36           913          1.53802          1.57709             0                0        
           37           938          1.53802          1.56884             0                1        
           38           963          1.53780          1.56019             0                0        
           39           990          1.52930          1.55335             0                0        
           40          1017          1.52930          1.55077             0                1        
           41          1034          1.52930          1.54957             0                2        
           42          1055          1.52930          1.54803             0                3        
           43          1080          1.52930          1.54652             0                4        
           44          1102          1.52930          1.54531             0                5        
           45          1123          1.52930          1.54437             0                6        
           46          1142          1.52930          1.54342             0                7        
           47          1160          1.52930          1.54299             0                8        
           48          1191          1.52930          1.54184             0                9        
           49          1213          1.52930          1.54118             0               10        
           50          1237          1.52930          1.54083             0               11        
           51          1258          1.52930          1.54045             0               12        
           52          1278          1.52930          1.54014             0               13        
           53          1298          1.52930          1.53995             0               14        
           54          1323          1.52930          1.53967             0               15        
           55          1344          1.52930          1.53946             0               16        
           56          1365          1.52930          1.53936             0               17        
           57          1386          1.52930          1.53916             0               18        
           58          1410          1.52930          1.53900             0               19        
           59          1434          1.52930          1.53873             0               20        
           60          1450          1.52930          1.53861             0               21        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1469          1.52930          1.53852             0               22        
           62          1488          1.52930          1.53839             0               23        
           63          1514          1.52930          1.53819             0               24        
           64          1533          1.52930          1.53808             0               25        
           65          1552          1.52930          1.53798             0               26        
           66          1571          1.52930          1.53787             0               27        
           67          1593          1.52930          1.53767             0               28        
           68          1615          1.52930          1.53745             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.883411, 0.468462]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.529304                 (Exact: 1.527864)
      g0(x):     -1.288E-004  (<= 0)
      g1(x):     -5.550E-002  (<= 0)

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
            1           80           0.04402          494.582             0                0        
            2           120          0.04402          120.941             0                1        
            3           160          0.04402          47.8331             0                2        
            4           200          0.04402          27.0142             0                3        
            5           240          0.04402          13.8578             0                4        
            6           280          0.04402          7.71981             0                5        
            7           320          0.04402          3.92558             0                6        
            8           360          0.04402          2.45220             0                7        
            9           400          0.04402          1.71784             0                8        
           10           440          0.04402          1.37633             0                9        
           11           480          0.04402          1.13781             0               10        
           12           520          0.04402          0.94118             0               11        
           13           560          0.04402          0.78491             0               12        
           14           600          0.04402          0.68240             0               13        
           15           640          0.04402          0.61531             0               14        
           16           680          0.04402          0.53668             0               15        
           17           720          0.04402          0.48804             0               16        
           18           760          0.04402          0.41969             0               17        
           19           800          0.04402          0.36953             0               18        
           20           840          0.04402          0.33996             0               19        
           21           880          0.04402          0.32058             0               20        
           22           920          0.04402          0.29714             0               21        
           23           960          0.04402          0.28090             0               22        
           24          1000          0.04402          0.26146             0               23        
           25          1040          0.04402          0.25256             0               24        
           26          1080          0.04402          0.24292             0               25        
           27          1120          0.04402          0.22359             0               26        
           28          1160          0.04402          0.21918             0               27        
           29          1200          0.04402          0.20998             0               28        
           30          1240          0.04402          0.20439             0               29        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.03552          0.19313             0                0        
           32          1320          0.03552          0.18690             0                1        
           33          1360          0.03552          0.18005             0                2        
           34          1400          0.03552          0.17406             0                3        
           35          1440          0.03552          0.16205             0                4        
           36          1480          0.03552          0.15283             0                5        
           37          1520          0.03552          0.15030             0                6        
           38          1560          0.01524          0.13993             0                0        
           39          1600          0.01524          0.13363             0                1        
           40          1640          0.01407          0.12721             0                0        
           41          1680          0.01407          0.12258             0                1        
           42          1720          0.01407          0.11153             0                2        
           43          1760          0.01407          0.10489             0                3        
           44          1800          0.01401          0.09977             0                0        
           45          1840          0.01401          0.09601             0                1        
           46          1880          0.01174          0.08648             0                0        
           47          1920          0.01174          0.08133             0                1        
           48          1960          0.01174          0.07400             0                2        
           49          2000          0.01174          0.06682             0                3        
           50          2040          0.00998          0.05630             0                0        
           51          2080          0.00998          0.04523             0                1        
           52          2120          0.00998          0.03165             0                2        
           53          2160          0.00998          0.02365             0                3        
           54          2200          0.00998          0.01949             0                4        
           55          2240          0.00998          0.01626             0                5        
           56          2280          0.00998          0.01499             0                6        
           57          2320          0.00998          0.01434             0                7        
           58          2360          0.00898          0.01393             0                0        
           59          2400          0.00898          0.01366             0                1        
           60          2440          0.00898          0.01356             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00898          0.01335             0                3        
           62          2520          0.00898          0.01326             0                4        
           63          2560          0.00898          0.01311             0                5        
           64          2600          0.00898          0.01292             0                6        
           65          2640          0.00802          0.01260             0                0        
           66          2680          0.00802          0.01236             0                1        
           67          2720          0.00802          0.01193             0                2        
           68          2760          0.00792          0.01135             0                0        
           69          2800          0.00792          0.01095             0                1        
           70          2840          0.00780          0.01049             0                0        
           71          2880          0.00780          0.01031             0                1        
           72          2920          0.00780          0.00997             0                2        
           73          2960          0.00768          0.00964             0                0        
           74          3000          0.00715          0.00923             0                0        
           75          3040          0.00715          0.00903             0                1        
           76          3080          0.00715          0.00874             0                2        
           77          3120          0.00715          0.00847             0                3        
           78          3160          0.00715          0.00824             0                4        
           79          3200          0.00715          0.00802             0                5        
           80          3240          0.00715          0.00789             0                6        
           81          3280          0.00715          0.00782             0                7        
           82          3320          0.00708          0.00777             0                0        
           83          3360          0.00708          0.00771             0                1        
           84          3400          0.00708          0.00768             0                2        
           85          3440          0.00708          0.00766             0                3        
           86          3480          0.00292          0.00757             0                0        
           87          3520          0.00292          0.00755             0                1        
           88          3560          0.00292          0.00752             0                2        
           89          3600          0.00292          0.00750             0                3        
           90          3640          0.00292          0.00748             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680          0.00292          0.00745             0                5        
           92          3720          0.00292          0.00742             0                6        
           93          3760          0.00292          0.00737             0                7        
           94          3800          0.00292          0.00735             0                8        
           95          3840          0.00292          0.00731             0                9        
           96          3880          0.00292          0.00729             0               10        
           97          3920          0.00292          0.00725             0               11        
           98          3960          0.00292          0.00722             0               12        
           99          4000          0.00292          0.00719             0               13        
           100         4040          0.00292          0.00716             0               14        
           101         4080          0.00292          0.00712             0               15        
           102         4120          0.00292          0.00709             0               16        
           103         4160          0.00292          0.00707             0               17        
           104         4200          0.00292          0.00705             0               18        
           105         4240          0.00292          0.00698             0               19        
           106         4280          0.00292          0.00697             0               20        
           107         4320          0.00292          0.00696             0               21        
           108         4360          0.00292          0.00693             0               22        
           109         4400          0.00292          0.00690             0               23        
           110         4440          0.00292          0.00688             0               24        
           111         4480          0.00292          0.00685             0               25        
           112         4520          0.00292          0.00684             0               26        
           113         4560          0.00292          0.00683             0               27        
           114         4600          0.00292          0.00682             0               28        
           115         4640          0.00292          0.00682             0               29        
           116         4680          0.00292          0.00681             0               30        
           117         4720        6.336e-004         0.00668             0                0        
           118         4760        6.336e-004         0.00668             0                1        
           119         4800        6.336e-004         0.00666             0                2        
           120         4840        6.336e-004         0.00663             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880        6.336e-004         0.00651             0                4        
           122         4920        6.336e-004         0.00645             0                5        
           123         4960        6.336e-004         0.00638             0                6        
           124         5000        6.336e-004         0.00638             0                7        
           125         5040        6.336e-004         0.00629             0                8        
           126         5080        6.336e-004         0.00624             0                9        
           127         5120        6.336e-004         0.00620             0               10        
           128         5160        6.336e-004         0.00610             0               11        
           129         5200        6.336e-004         0.00597             0               12        
           130         5240        6.336e-004         0.00583             0               13        
           131         5280        6.336e-004         0.00571             0               14        
           132         5320        6.336e-004         0.00547             0               15        
           133         5360        6.336e-004         0.00516             0               16        
           134         5400        6.336e-004         0.00476             0               17        
           135         5440        6.336e-004         0.00437             0               18        
           136         5480        6.336e-004         0.00406             0               19        
           137         5520        6.336e-004         0.00368             0               20        
           138         5560        6.336e-004         0.00328             0               21        
           139         5600        6.336e-004         0.00297             0               22        
           140         5640        6.336e-004         0.00272             0               23        
           141         5680        6.336e-004         0.00252             0               24        
           142         5720        6.336e-004         0.00232             0               25        
           143         5760        6.336e-004         0.00222             0               26        
           144         5800        6.336e-004         0.00215             0               27        
           145         5840        6.336e-004         0.00211             0               28        
           146         5880        6.336e-004         0.00207             0               29        
           147         5920        4.469e-004         0.00202             0                0        
           148         5960        4.469e-004         0.00201             0                1        
           149         6000        4.469e-004         0.00199             0                2        
           150         6040        4.469e-004         0.00198             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [1.006067, 1.014196]  (Exact: [1, 1])
      Best f(x): 0.000447                 (Exact: 0)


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
            1           16           3.15080          1.08402          187.602             0        
            2           37           2.69494          2.61376          13.2877             0        
            3           63           1.78307          4.14318          0.86247             0        
            4           90           1.78307          4.87871             0                1        
            5           119          1.78307          4.16190             0                2        
            6           152          1.78307          3.53865             0                3        
            7           186          1.78307          3.08260             0                4        
            8           215          1.74192          2.73984             0                0        
            9           246          1.74192          2.45175             0                1        
           10           277          1.74192          2.26774             0                2        
           11           309          1.74192          2.12049             0                3        
           12           341          1.72591          2.01569             0                0        
           13           369          1.67383          1.95079             0                0        
           14           396          1.54211          1.89749             0                0        
           15           422          1.54211          1.86315             0                1        
           16           448          1.54211          1.83384             0                2        
           17           477          1.54211          1.80109             0                3        
           18           507          1.54211          1.77831             0                4        
           19           533          1.54211          1.76423             0                5        
           20           562          1.54211          1.74492             0                6        
           21           594          1.54211          1.71939             0                7        
           22           620          1.54211          1.70102             0                8        
           23           647          1.54211          1.67917             0                9        
           24           675          1.54211          1.65819             0               10        
           25           708          1.54211          1.63834             0               11        
           26           734          1.54211          1.62526             0               12        
           27           759          1.54211          1.61425             0               13        
           28           786          1.54211          1.60215             0               14        
           29           812          1.54211          1.59438             0               15        
           30           835          1.54211          1.58700             0               16        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           856          1.54211          1.58228             0               17        
           32           884          1.54211          1.57655             0               18        
           33           914          1.54211          1.57270             0               19        
           34           940          1.54211          1.56984             0               20        
           35           969          1.54211          1.56822             0               21        
           36           995          1.53669          1.56601             0                0        
           37          1015          1.53669          1.56516             0                1        
           38          1043          1.53669          1.56361             0                2        
           39          1066          1.53669          1.56226             0                3        
           40          1093          1.53584          1.56033             0                0        
           41          1112          1.53584          1.55954             0                1        
           42          1137          1.53584          1.55841             0                2        
           43          1159          1.53321          1.55688             0                0        
           44          1179          1.53321          1.55536             0                1        
           45          1204          1.53321          1.55348             0                2        
           46          1226          1.53164          1.55060             0                0        
           47          1247          1.53164          1.54763             0                1        
           48          1272          1.53089          1.54524             0                0        
           49          1295          1.53089          1.54290             0                1        
           50          1316          1.53089          1.54120             0                2        
           51          1338          1.53089          1.53972             0                3        
           52          1355          1.53089          1.53883             0                4        
           53          1379          1.53082          1.53741             0                0        
           54          1401          1.53039          1.53617             0                0        
           55          1424          1.53039          1.53527             0                1        
           56          1446          1.53036          1.53453             0                0        
           57          1467          1.53036          1.53386             0                1        
           58          1492          1.53036          1.53317             0                2        
           59          1513          1.53034          1.53256             0                0        
           60          1533          1.53034          1.53226             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1560          1.53034          1.53179             0                2        
           62          1584          1.53008          1.53156             0                0        
           63          1605          1.52975          1.53136             0                0        
           64          1623          1.52975          1.53117             0                1        
           65          1638          1.52975          1.53106             0                2        
           66          1659          1.52975          1.53094             0                3        
           67          1681          1.52975          1.53085             0                4        
           68          1700          1.52975          1.53079             0                5        
           69          1720          1.52913          1.53066             0                0        
           70          1742          1.52913          1.53060             0                1        
           71          1764          1.52913          1.53054             0                2        
           72          1780          1.52913          1.53048             0                3        
           73          1798          1.52891          1.53042             0                0        
           74          1822          1.52891          1.53035             0                1        
           75          1847          1.52891          1.53027             0                2        
           76          1864          1.52891          1.53022             0                3        
           77          1886          1.52891          1.53019             0                4        
           78          1907          1.52891          1.53017             0                5        
           79          1930          1.52891          1.53010             0                6        
           80          1950          1.52891          1.53002             0                7        
           81          1967          1.52891          1.52997             0                8        
           82          1989          1.52891          1.52990             0                9        
           83          2006          1.52891          1.52984             0               10        
           84          2030          1.52891          1.52977             0               11        
           85          2048          1.52891          1.52973             0               12        
           86          2065          1.52891          1.52968             0               13        
           87          2081          1.52891          1.52964             0               14        
           88          2101          1.52891          1.52961             0               15        
           89          2121          1.52891          1.52954             0               16        
           90          2146          1.52891          1.52948             0               17        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2162          1.52891          1.52943             0               18        
           92          2184          1.52891          1.52940             0               19        
           93          2200          1.52891          1.52937             0               20        
           94          2215          1.52891          1.52932             0               21        
           95          2229          1.52891          1.52929             0               22        
           96          2252          1.52891          1.52925             0               23        
           97          2272          1.52891          1.52919             0               24        
           98          2287          1.52891          1.52916             0               25        
           99          2311          1.52891          1.52912             0               26        
           100         2330          1.52882          1.52909             0                0        
           101         2352          1.52882          1.52906             0                1        
           102         2364          1.52882          1.52906             0                2        
           103         2385          1.52882          1.52904             0                3        
           104         2409          1.52882          1.52902             0                4        
           105         2431          1.52882          1.52900             0                5        
           106         2450          1.52882          1.52899             0                6        
           107         2471          1.52882          1.52898             0                7        
           108         2493          1.52882          1.52897             0                8        
           109         2519          1.52882          1.52895             0                9        
           110         2539          1.52882          1.52895             0               10        
           111         2561          1.52882          1.52894             0               11        
           112         2585          1.52882          1.52893             0               12        
           113         2607          1.52882          1.52893             0               13        
           114         2637          1.52882          1.52893             0               14        
           115         2661          1.52882          1.52892             0               15        
           116         2688          1.52882          1.52892             0               16        
           117         2711          1.52882          1.52892             0               17        
           118         2736          1.52882          1.52892             0               18        
           119         2765          1.52882          1.52891             0               19        
           120         2784          1.52882          1.52891             0               20        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         2813          1.52877          1.52891             0                0        
           122         2838          1.52877          1.52891             0                1        
           123         2863          1.52877          1.52891             0                2        
           124         2887          1.52877          1.52891             0                3        
           125         2911          1.52877          1.52891             0                4        
           126         2934          1.52877          1.52891             0                5        
           127         2956          1.52877          1.52891             0                6        
           128         2982          1.52877          1.52891             0                7        
           129         3000          1.52877          1.52891             0                8        
           130         3024          1.52877          1.52891             0                9        
           131         3050          1.52877          1.52891             0               10        
           132         3074          1.52877          1.52891             0               11        
           133         3101          1.52877          1.52891             0               12        
           134         3119          1.52877          1.52891             0               13        
           135         3145          1.52877          1.52891             0               14        
           136         3164          1.52877          1.52891             0               15        
           137         3186          1.52877          1.52891             0               16        
           138         3203          1.52877          1.52891             0               17        
           139         3227          1.52877          1.52891             0               18        
           140         3250          1.52877          1.52890             0               19        
           141         3270          1.52877          1.52890             0               20        
           142         3287          1.52877          1.52890             0               21        
           143         3309          1.52877          1.52890             0               22        
           144         3333          1.52877          1.52890             0               23        
           145         3362          1.52877          1.52890             0               24        
           146         3379          1.52877          1.52890             0               25        
           147         3401          1.52877          1.52890             0               26        
           148         3422          1.52877          1.52890             0               27        
           149         3442          1.52877          1.52890             0               28        
           150         3469          1.52877          1.52890             0               29        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.885234, 0.465142]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.528776                 (Exact: 1.527864)
      g0(x):     -3.197E-006  (<= 0)
      g1(x):     -4.748E-002  (<= 0)


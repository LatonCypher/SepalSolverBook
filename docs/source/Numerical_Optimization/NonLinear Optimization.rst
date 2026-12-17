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


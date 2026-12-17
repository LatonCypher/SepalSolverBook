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
            1           80           0.03000          438.609             0                0        
            2           120          0.03000          100.514             0                1        
            3           160          0.03000          51.6039             0                2        
            4           200          0.03000          24.1986             0                3        
            5           240          0.03000          13.7683             0                4        
            6           280          0.03000          8.81579             0                5        
            7           320          0.03000          5.37666             0                6        
            8           360          0.03000          3.78419             0                7        
            9           400          0.03000          2.92943             0                8        
           10           440          0.03000          2.42105             0                9        
           11           480          0.03000          2.03872             0               10        
           12           520          0.03000          1.59291             0               11        
           13           560          0.03000          1.33127             0               12        
           14           600          0.03000          0.96550             0               13        
           15           640          0.03000          0.55212             0               14        
           16           680          0.03000          0.34623             0               15        
           17           720          0.03000          0.25821             0               16        
           18           760          0.02320          0.19379             0                0        
           19           800          0.02320          0.16101             0                1        
           20           840          0.02320          0.13206             0                2        
           21           880          0.02320          0.11737             0                3        
           22           920          0.02320          0.09779             0                4        
           23           960          0.02320          0.08070             0                5        
           24          1000          0.02320          0.06617             0                6        
           25          1040          0.02320          0.05652             0                7        
           26          1080          0.02320          0.04921             0                8        
           27          1120          0.02320          0.04228             0                9        
           28          1160          0.02246          0.03549             0                0        
           29          1200          0.02246          0.03049             0                1        
           30          1240          0.02246          0.02832             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.02246          0.02673             0                3        
           32          1320          0.02246          0.02562             0                4        
           33          1360          0.02246          0.02498             0                5        
           34          1400          0.02246          0.02444             0                6        
           35          1440          0.02246          0.02410             0                7        
           36          1480          0.02246          0.02386             0                8        
           37          1520          0.02234          0.02360             0                0        
           38          1560          0.02234          0.02342             0                1        
           39          1600          0.02234          0.02328             0                0        
           40          1640          0.02234          0.02322             0                1        
           41          1680          0.02234          0.02305             0                2        
           42          1720          0.02227          0.02283             0                0        
           43          1760          0.02227          0.02266             0                1        
           44          1800          0.02227          0.02255             0                2        
           45          1840          0.02227          0.02250             0                3        
           46          1880          0.02227          0.02244             0                4        
           47          1920          0.02224          0.02241             0                0        
           48          1960          0.02224          0.02240             0                1        
           49          2000          0.02224          0.02239             0                2        
           50          2040          0.02224          0.02238             0                3        
           51          2080          0.02222          0.02237             0                0        
           52          2120          0.02222          0.02235             0                1        
           53          2160          0.02222          0.02234             0                2        
           54          2200          0.02222          0.02232             0                3        
           55          2240          0.02222          0.02231             0                4        
           56          2280          0.02222          0.02229             0                0        
           57          2320          0.00362          0.02205             0                0        
           58          2360          0.00362          0.02203             0                1        
           59          2400          0.00362          0.02203             0                2        
           60          2440          0.00362          0.02202             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00362          0.02201             0                4        
           62          2520          0.00362          0.02200             0                5        
           63          2560          0.00362          0.02181             0                6        
           64          2600          0.00362          0.02180             0                7        
           65          2640          0.00362          0.02179             0                8        
           66          2680          0.00362          0.02178             0                9        
           67          2720          0.00362          0.02163             0               10        
           68          2760          0.00362          0.02162             0               11        
           69          2800          0.00288          0.02138             0                0        
           70          2840          0.00288          0.02124             0                1        
           71          2880          0.00288          0.02124             0                2        
           72          2920          0.00288          0.02102             0                3        
           73          2960          0.00288          0.02102             0                4        
           74          3000          0.00288          0.02100             0                5        
           75          3040          0.00288          0.02100             0                6        
           76          3080          0.00288          0.02100             0                7        
           77          3120          0.00288          0.02096             0                8        
           78          3160          0.00288          0.02089             0                9        
           79          3200        3.884e-004         0.02033             0                0        
           80          3240        3.884e-004         0.02015             0                1        
           81          3280        3.884e-004         0.01986             0                2        
           82          3320        3.884e-004         0.01899             0                3        
           83          3360        3.884e-004         0.01869             0                4        
           84          3400        3.884e-004         0.01762             0                5        
           85          3440        3.884e-004         0.01672             0                6        
           86          3480        3.884e-004         0.01534             0                7        
           87          3520        3.884e-004         0.01451             0                8        
           88          3560        3.884e-004         0.01337             0                9        
           89          3600        3.884e-004         0.01179             0               10        
           90          3640        3.884e-004         0.00967             0               11        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680        3.884e-004         0.00748             0               12        
           92          3720        3.884e-004         0.00598             0               13        
           93          3760        3.884e-004         0.00428             0               14        
           94          3800        3.884e-004         0.00325             0               15        
           95          3840        3.014e-004         0.00266             0                0        
           96          3880        3.014e-004         0.00205             0                1        
           97          3920        3.014e-004         0.00135             0                2        
           98          3960        3.014e-004       9.591e-004            0                3        
           99          4000        3.014e-004       8.097e-004            0                4        
           100         4040        3.014e-004       7.309e-004            0                5        
           101         4080        3.014e-004       6.814e-004            0                6        
           102         4120        3.014e-004       6.475e-004            0                7        
           103         4160        3.014e-004       6.287e-004            0                8        
           104         4200        3.014e-004       6.148e-004            0                9        
           105         4240        3.014e-004       6.112e-004            0               10        
           106         4280        3.014e-004       5.974e-004            0               11        
           107         4320        3.014e-004       5.934e-004            0               12        
           108         4360        3.014e-004       5.890e-004            0               13        
           109         4400        3.014e-004       5.818e-004            0               14        
           110         4440        3.014e-004       5.789e-004            0               15        
           111         4480        3.014e-004       5.745e-004            0               16        
           112         4520        2.639e-005       5.615e-004            0                0        
           113         4560        2.639e-005       5.566e-004            0                1        
           114         4600        2.639e-005       5.500e-004            0                2        
           115         4640        2.639e-005       5.416e-004            0                3        
           116         4680        2.639e-005       5.349e-004            0                4        
           117         4720        2.639e-005       5.175e-004            0                5        
           118         4760        2.639e-005       5.049e-004            0                6        
           119         4800        2.639e-005       4.872e-004            0                7        
           120         4840        2.639e-005       4.741e-004            0                8        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880        2.639e-005       4.594e-004            0                9        
           122         4920        2.639e-005       4.390e-004            0               10        
           123         4960        2.639e-005       4.248e-004            0               11        
           124         5000        2.639e-005       4.151e-004            0               12        
           125         5040        2.639e-005       4.116e-004            0               13        
           126         5080        2.639e-005       4.051e-004            0               14        
           127         5120        2.639e-005       4.035e-004            0               15        
           128         5160        2.639e-005       3.963e-004            0               16        
           129         5200        2.639e-005       3.865e-004            0               17        
           130         5240        2.639e-005       3.858e-004            0               18        
           131         5280        2.639e-005       3.832e-004            0               19        
           132         5320        2.639e-005       3.798e-004            0               20        
           133         5360        2.639e-005       3.739e-004            0               21        
           134         5400        2.639e-005       3.640e-004            0               22        
           135         5440        2.639e-005       3.586e-004            0               23        
           136         5480        2.639e-005       3.497e-004            0               24        
           137         5520        2.639e-005       3.471e-004            0               25        
           138         5560        2.639e-005       3.387e-004            0               26        
           139         5600        2.639e-005       3.329e-004            0               27        
           140         5640        1.244e-005       3.174e-004            0                0        
           141         5680        1.244e-005       3.074e-004            0                1        
           142         5720        1.244e-005       2.868e-004            0                2        
           143         5760        1.244e-005       2.730e-004            0                3        
           144         5800        1.244e-005       2.637e-004            0                4        
           145         5840        2.899e-006       2.504e-004            0                0        
           146         5880        2.899e-006       2.444e-004            0                1        
           147         5920        2.899e-006       2.353e-004            0                2        
           148         5960        2.899e-006       2.307e-004            0                3        
           149         6000        2.899e-006       2.196e-004            0                4        
           150         6040        2.899e-006       2.165e-004            0                5        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.999915, 0.999999]  (Exact: [1, 1])
      Best f(x): 0.000003                 (Exact: 0)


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
            1           10           2.76513          0.64530          203.713             0        
            2           20           2.76513          1.38074          14.8377             1        
            3           37           2.35481          2.66625          1.50154             0        
            4           62           2.13949          4.33783          0.07470             0        
            5           89           2.08757          4.87507             0                0        
            6           123          2.08757          3.86256             0                1        
            7           157          1.99203          3.39918             0                0        
            8           191          1.99203          3.04137             0                1        
            9           219          1.99203          2.84707             0                2        
           10           250          1.75807          2.69668             0                0        
           11           283          1.75807          2.55106             0                1        
           12           317          1.75807          2.43563             0                2        
           13           350          1.60755          2.34887             0                0        
           14           385          1.60755          2.20285             0                1        
           15           415          1.60755          2.10239             0                2        
           16           438          1.60755          2.03507             0                3        
           17           466          1.56030          1.96237             0                0        
           18           491          1.55749          1.88693             0                0        
           19           518          1.55749          1.81965             0                1        
           20           542          1.55642          1.76536             0                0        
           21           567          1.55642          1.71147             0                1        
           22           598          1.54610          1.66308             0                0        
           23           624          1.54610          1.63730             0                1        
           24           655          1.54256          1.61155             0                0        
           25           687          1.54256          1.59012             0                1        
           26           707          1.54097          1.58197             0                0        
           27           731          1.53498          1.57088             0                0        
           28           758          1.53498          1.56240             0                1        
           29           779          1.53498          1.55844             0                2        
           30           805          1.53498          1.55462             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           826          1.53498          1.55291             0                4        
           32           852          1.53412          1.55035             0                0        
           33           880          1.53412          1.54847             0                1        
           34           901          1.53412          1.54748             0                2        
           35           923          1.53412          1.54670             0                3        
           36           944          1.53412          1.54578             0                4        
           37           965          1.53412          1.54456             0                5        
           38           980          1.53412          1.54383             0                6        
           39          1001          1.53139          1.54289             0                0        
           40          1023          1.53139          1.54197             0                1        
           41          1042          1.53139          1.54152             0                2        
           42          1066          1.53139          1.54084             0                3        
           43          1091          1.53139          1.54020             0                4        
           44          1116          1.53139          1.53926             0                5        
           45          1140          1.53139          1.53848             0                6        
           46          1166          1.53139          1.53786             0                7        
           47          1196          1.53139          1.53694             0                8        
           48          1219          1.53139          1.53636             0                9        
           49          1240          1.53139          1.53584             0               10        
           50          1265          1.53139          1.53528             0               11        
           51          1287          1.53139          1.53487             0               12        
           52          1311          1.53098          1.53448             0                0        
           53          1340          1.53098          1.53404             0                1        
           54          1361          1.53098          1.53375             0                2        
           55          1378          1.53098          1.53353             0                3        
           56          1401          1.53098          1.53334             0                4        
           57          1428          1.53098          1.53317             0                5        
           58          1452          1.53098          1.53293             0                6        
           59          1474          1.53098          1.53282             0                7        
           60          1493          1.53098          1.53272             0                8        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1515          1.53098          1.53261             0                9        
           62          1528          1.53098          1.53256             0               10        
           63          1547          1.53098          1.53250             0               11        
           64          1559          1.53098          1.53247             0               12        
           65          1580          1.53098          1.53243             0               13        
           66          1605          1.53098          1.53238             0               14        
           67          1625          1.53098          1.53231             0               15        
           68          1641          1.53098          1.53227             0               16        
           69          1662          1.53098          1.53224             0               17        
           70          1682          1.53098          1.53221             0               18        
           71          1703          1.53098          1.53212             0               19        
           72          1722          1.53098          1.53206             0               20        
           73          1735          1.53098          1.53202             0               21        
           74          1757          1.53098          1.53195             0               22        
           75          1781          1.53098          1.53185             0               23        
           76          1803          1.53098          1.53177             0               24        
           77          1823          1.53098          1.53169             0               25        
           78          1843          1.53098          1.53162             0               26        
           79          1865          1.53098          1.53153             0               27        
           80          1886          1.53098          1.53147             0               28        
           81          1906          1.53098          1.53139             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.877093, 0.480321]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.530987                 (Exact: 1.527864)
      g0(x):     -2.847E-007  (<= 0)
      g1(x):     -8.432E-002  (<= 0)


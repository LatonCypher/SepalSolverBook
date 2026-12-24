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
            1           80           0.07197          431.603             0                0        
            2           120          0.07197          111.620             0                1        
            3           160          0.07197          45.4366             0                2        
            4           200          0.07197          19.2121             0                3        
            5           240          0.07197          9.71094             0                4        
            6           280          0.07197          4.69347             0                5        
            7           320          0.04079          2.61332             0                0        
            8           360          0.02968          1.70393             0                0        
            9           400          0.02968          1.43216             0                1        
           10           440          0.01684          1.03633             0                0        
           11           480          0.01684          0.82353             0                1        
           12           520          0.01684          0.63612             0                2        
           13           560          0.01684          0.52928             0                3        
           14           600          0.01684          0.37497             0                4        
           15           640          0.01684          0.30792             0                5        
           16           680          0.01684          0.26441             0                6        
           17           720          0.01684          0.23573             0                7        
           18           760          0.01684          0.21757             0                8        
           19           800          0.01684          0.20745             0                9        
           20           840          0.01684          0.18190             0               10        
           21           880          0.01684          0.15922             0               11        
           22           920          0.01207          0.13994             0                0        
           23           960          0.01207          0.12708             0                1        
           24          1000          0.01207          0.10890             0                2        
           25          1040          0.01207          0.09788             0                3        
           26          1080          0.00934          0.08002             0                0        
           27          1120          0.00795          0.06471             0                0        
           28          1160          0.00431          0.05219             0                0        
           29          1200          0.00431          0.04778             0                1        
           30          1240          0.00431          0.04078             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.00431          0.03471             0                3        
           32          1320          0.00232          0.03143             0                0        
           33          1360          0.00232          0.03001             0                1        
           34          1400          0.00232          0.02790             0                2        
           35          1440          0.00232          0.02695             0                3        
           36          1480          0.00232          0.02586             0                4        
           37          1520          0.00232          0.02493             0                5        
           38          1560          0.00232          0.02461             0                6        
           39          1600          0.00232          0.02438             0                7        
           40          1640          0.00232          0.02346             0                8        
           41          1680          0.00232          0.02299             0                9        
           42          1720          0.00232          0.02218             0               10        
           43          1760          0.00232          0.02154             0               11        
           44          1800          0.00232          0.02134             0               12        
           45          1840          0.00232          0.02035             0               13        
           46          1880          0.00232          0.01951             0               14        
           47          1920          0.00232          0.01821             0               15        
           48          1960        1.514e-004         0.01674             0                0        
           49          2000        1.514e-004         0.01582             0                1        
           50          2040        1.514e-004         0.01515             0                2        
           51          2080        1.514e-004         0.01405             0                3        
           52          2120        1.514e-004         0.01320             0                4        
           53          2160        1.514e-004         0.01200             0                5        
           54          2200        1.514e-004         0.01141             0                6        
           55          2240        1.514e-004         0.01071             0                7        
           56          2280        1.514e-004         0.01013             0                8        
           57          2320        1.514e-004         0.00985             0                9        
           58          2360        1.514e-004         0.00940             0               10        
           59          2400        1.514e-004         0.00870             0               11        
           60          2440        1.514e-004         0.00818             0               12        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480        1.514e-004         0.00770             0               13        
           62          2520        1.514e-004         0.00720             0               14        
           63          2560        1.514e-004         0.00676             0               15        
           64          2600        1.514e-004         0.00662             0               16        
           65          2640        1.502e-004         0.00600             0                0        
           66          2680        1.502e-004         0.00578             0                1        
           67          2720        1.502e-004         0.00525             0                2        
           68          2760        1.996e-005         0.00440             0                0        
           69          2800        1.996e-005         0.00376             0                1        
           70          2840        1.996e-005         0.00318             0                2        
           71          2880        1.996e-005         0.00272             0                3        
           72          2920        1.996e-005         0.00210             0                4        
           73          2960        1.996e-005         0.00162             0                5        
           74          3000        1.996e-005         0.00145             0                6        
           75          3040        1.996e-005         0.00127             0                7        
           76          3080        1.996e-005         0.00107             0                8        
           77          3120        1.996e-005         0.00100             0                9        
           78          3160        1.996e-005       9.454e-004            0               10        
           79          3200        1.996e-005       8.948e-004            0               11        
           80          3240        1.996e-005       8.582e-004            0               12        
           81          3280        1.996e-005       8.168e-004            0               13        
           82          3320        1.487e-005       7.637e-004            0                0        
           83          3360        7.347e-006       7.264e-004            0                0        
           84          3400        7.347e-006       6.968e-004            0                1        
           85          3440        7.347e-006       6.771e-004            0                2        
           86          3480        7.347e-006       6.430e-004            0                3        
           87          3520        6.466e-006       5.913e-004            0                4        
           88          3560        6.466e-006       5.061e-004            0                5        
           89          3600        6.466e-006       4.124e-004            0                6        
           90          3640        3.263e-006       3.358e-004            0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680        1.612e-006       2.208e-004            0                0        
           92          3720        9.305e-007       1.036e-004            0                1        
           93          3760        2.750e-007       5.564e-005            0                0        
           94          3800        2.750e-007       2.674e-005            0                1        
           95          3840        1.087e-007       1.312e-005            0                2        
           96          3880        1.087e-007       8.349e-006            0                3        
           97          3920        1.087e-007       5.372e-006            0                4        
           98          3960        7.409e-008       3.729e-006            0                5        
           99          4000        7.409e-008       2.530e-006            0                6        
           100         4040        7.409e-008       1.945e-006            0                7        
           101         4080        7.409e-008       1.444e-006            0                8        
      Stopping: population converged.
      
      Converged: True
      Best x:    [0.999762, 0.999537]  (Exact: [1, 1])
      Best f(x): 0.000000                 (Exact: 0)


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
            1           12           1.89844          0.67648          181.073             0        
            2           27           1.60198          1.60592          21.3586             0        
            3           46           1.60198          2.92100          2.32120             1        
            4           75           1.60198          4.64769          0.00422             2        
            5           105          1.60198          4.12545             0                3        
            6           139          1.60198          3.37006             0                4        
            7           164          1.60198          3.10153             0                5        
            8           192          1.60198          2.82817             0                6        
            9           221          1.60198          2.63751             0                7        
           10           250          1.60198          2.46000             0                8        
           11           281          1.60198          2.29056             0                9        
           12           311          1.60198          2.16440             0               10        
           13           336          1.60198          2.07782             0               11        
           14           365          1.60198          2.00745             0               12        
           15           395          1.60198          1.93433             0               13        
           16           422          1.60198          1.87647             0               14        
           17           443          1.60198          1.83495             0               15        
           18           475          1.60198          1.77583             0               16        
           19           499          1.60198          1.73210             0               17        
           20           527          1.60198          1.69160             0               18        
           21           554          1.60198          1.66974             0               19        
           22           581          1.60198          1.65482             0               20        
           23           616          1.57858          1.63945             0                0        
           24           645          1.57858          1.63123             0                1        
           25           668          1.57858          1.62489             0                2        
           26           692          1.57858          1.61927             0                3        
           27           715          1.57858          1.61572             0                4        
           28           743          1.57858          1.61070             0                5        
           29           765          1.57858          1.60834             0                6        
           30           788          1.57858          1.60608             0                7        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           811          1.57858          1.60441             0                8        
           32           836          1.57629          1.60123             0                0        
           33           857          1.57629          1.59952             0                1        
           34           883          1.57203          1.59631             0                0        
           35           905          1.57203          1.59491             0                1        
           36           933          1.57203          1.59205             0                2        
           37           957          1.57203          1.58937             0                3        
           38           979          1.57203          1.58720             0                4        
           39          1005          1.57203          1.58504             0                5        
           40          1026          1.57203          1.58437             0                6        
           41          1049          1.57203          1.58319             0                7        
           42          1076          1.57203          1.58194             0                8        
           43          1099          1.57203          1.58101             0                9        
           44          1120          1.57152          1.58022             0                0        
           45          1148          1.57152          1.57914             0                1        
           46          1173          1.57125          1.57829             0                0        
           47          1197          1.57125          1.57739             0                1        
           48          1221          1.57122          1.57660             0                0        
           49          1243          1.57118          1.57575             0                0        
           50          1263          1.57118          1.57515             0                1        
           51          1288          1.57118          1.57437             0                2        
           52          1319          1.57098          1.57358             0                0        
           53          1343          1.57098          1.57303             0                1        
           54          1368          1.57098          1.57251             0                2        
           55          1397          1.57090          1.57213             0                0        
           56          1422          1.57090          1.57188             0                1        
           57          1446          1.57090          1.57171             0                2        
           58          1474          1.57090          1.57153             0                3        
           59          1503          1.57083          1.57139             0                0        
           60          1528          1.57083          1.57129             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1555          1.57083          1.57122             0                2        
           62          1579          1.57068          1.57112             0                0        
           63          1599          1.57068          1.57107             0                1        
           64          1621          1.57068          1.57103             0                2        
           65          1649          1.57066          1.57098             0                0        
           66          1679          1.57065          1.57092             0                0        
           67          1712          1.57058          1.57086             0                0        
           68          1735          1.57058          1.57083             0                1        
           69          1760          1.57058          1.57081             0                2        
           70          1787          1.57058          1.57078             0                3        
           71          1813          1.56155          1.57063             0                0        
           72          1844          1.55638          1.57042             0                0        
           73          1869          1.55638          1.57041             0                1        
           74          1892          1.55638          1.57040             0                2        
           75          1915          1.55638          1.57039             0                3        
           76          1941          1.54819          1.57009             0                0        
           77          1966          1.54819          1.56996             0                1        
           78          1982          1.54819          1.56995             0                2        
           79          1999          1.54819          1.56995             0                3        
           80          2024          1.54819          1.56994             0                4        
           81          2046          1.54819          1.56993             0                5        
           82          2068          1.54819          1.56993             0                6        
           83          2093          1.54819          1.56974             0                7        
           84          2120          1.54819          1.56922             0                8        
           85          2150          1.54759          1.56879             0                0        
           86          2175          1.54759          1.56833             0                1        
           87          2203          1.54182          1.56780             0                0        
           88          2230          1.54182          1.56763             0                1        
           89          2252          1.52912          1.56629             0                0        
           90          2275          1.52912          1.56572             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2303          1.52912          1.56518             0                2        
           92          2332          1.52912          1.56425             0                3        
           93          2352          1.52912          1.56299             0                4        
           94          2377          1.52912          1.56028             0                5        
           95          2403          1.52912          1.55666             0                6        
           96          2425          1.52912          1.55300             0                7        
           97          2448          1.52912          1.54978             0                8        
           98          2471          1.52912          1.54677             0                9        
           99          2496          1.52912          1.54443             0               10        
           100         2520          1.52912          1.54297             0               11        
           101         2548          1.52912          1.54087             0               12        
           102         2571          1.52912          1.53980             0               13        
           103         2596          1.52912          1.53866             0               14        
           104         2614          1.52912          1.53819             0               15        
           105         2634          1.52912          1.53760             0               16        
           106         2654          1.52912          1.53719             0               17        
           107         2674          1.52912          1.53681             0               18        
           108         2703          1.52912          1.53655             0               19        
           109         2726          1.52912          1.53641             0               20        
           110         2750          1.52912          1.53620             0               21        
           111         2769          1.52912          1.53615             0               22        
           112         2787          1.52912          1.53594             0               23        
           113         2805          1.52912          1.53576             0               24        
           114         2829          1.52912          1.53565             0               25        
           115         2852          1.52912          1.53549             0               26        
           116         2874          1.52912          1.53534             0               27        
           117         2897          1.52912          1.53510             0               28        
           118         2926          1.52912          1.53481             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.885873, 0.463488]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.529125                 (Exact: 1.527864)
      g0(x):     -4.084E-004  (<= 0)
      g1(x):     -4.377E-002  (<= 0)


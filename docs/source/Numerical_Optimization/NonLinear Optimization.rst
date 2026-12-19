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
            1           80           0.17679          426.240             0                0        
            2           120          0.13576          87.0291             0                0        
            3           160          0.08370          23.9652             0                0        
            4           200          0.08370          9.69897             0                1        
            5           240          0.08370          4.12068             0                2        
            6           280          0.00651          2.82011             0                0        
            7           320          0.00414          1.82977             0                0        
            8           360          0.00414          1.11641             0                1        
            9           400          0.00414          0.76973             0                2        
           10           440          0.00414          0.59727             0                3        
           11           480          0.00414          0.49012             0                4        
           12           520          0.00414          0.41609             0                5        
           13           560          0.00414          0.35828             0                6        
           14           600          0.00414          0.31824             0                7        
           15           640          0.00414          0.27991             0                8        
           16           680        2.743e-004         0.24710             0                0        
           17           720        2.743e-004         0.18001             0                1        
           18           760        2.743e-004         0.14688             0                2        
           19           800        2.743e-004         0.11731             0                3        
           20           840        2.743e-004         0.09957             0                4        
           21           880        2.743e-004         0.08241             0                5        
           22           920        2.743e-004         0.06790             0                6        
           23           960        2.743e-004         0.05200             0                7        
           24          1000        2.743e-004         0.03790             0                8        
           25          1040        2.743e-004         0.03092             0                9        
           26          1080        2.743e-004         0.02675             0               10        
           27          1120        2.743e-004         0.02247             0               11        
           28          1160        2.743e-004         0.01724             0               12        
           29          1200        2.743e-004         0.01411             0               13        
           30          1240        2.743e-004         0.01132             0               14        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280        2.743e-004         0.00923             0               15        
           32          1320        2.743e-004         0.00819             0               16        
           33          1360        2.743e-004         0.00745             0               17        
           34          1400        2.743e-004         0.00677             0               18        
           35          1440        2.743e-004         0.00643             0               19        
           36          1480        2.743e-004         0.00617             0               20        
           37          1520        2.743e-004         0.00599             0               21        
           38          1560        2.743e-004         0.00586             0               22        
           39          1600        2.743e-004         0.00577             0               23        
           40          1640        2.743e-004         0.00566             0               24        
           41          1680        2.743e-004         0.00555             0               25        
           42          1720        2.743e-004         0.00547             0               26        
           43          1760        2.743e-004         0.00542             0               27        
           44          1800        2.743e-004         0.00533             0               28        
           45          1840        2.743e-004         0.00521             0               29        
           46          1880        2.743e-004         0.00515             0               30        
           47          1920        2.743e-004         0.00514             0               31        
           48          1960        2.743e-004         0.00510             0               32        
           49          2000        2.743e-004         0.00507             0               33        
           50          2040        2.743e-004         0.00502             0               34        
           51          2080        2.743e-004         0.00497             0               35        
           52          2120        2.743e-004         0.00489             0               36        
           53          2160        2.743e-004         0.00480             0               37        
           54          2200        2.743e-004         0.00477             0               38        
           55          2240        2.743e-004         0.00460             0               39        
           56          2280        2.743e-004         0.00444             0               40        
           57          2320        2.743e-004         0.00429             0               41        
           58          2360        2.743e-004         0.00418             0               42        
           59          2400        2.743e-004         0.00413             0               43        
           60          2440        2.743e-004         0.00402             0               44        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480        2.743e-004         0.00395             0               45        
           62          2520        2.743e-004         0.00394             0               46        
           63          2560        2.743e-004         0.00390             0               47        
           64          2600        2.743e-004         0.00387             0               48        
           65          2640        2.743e-004         0.00380             0               49        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [1.006018, 1.013615]  (Exact: [1, 1])
      Best f(x): 0.000274                 (Exact: 0)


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
            1            6           1.89992          0.38347          104.727             0        
            2           16           1.89992          1.17231          13.5091             1        
            3           37           1.74466          2.88835          1.49717             0        
            4           67           1.74466          5.24748          0.03776             1        
            5           97           1.74466          5.29958             0                2        
            6           128          1.74466          4.30538             0                3        
            7           161          1.74466          3.62443             0                4        
            8           188          1.62839          3.11986             0                0        
            9           215          1.62839          2.75752             0                1        
           10           245          1.55515          2.37325             0                0        
           11           272          1.55515          2.06666             0                1        
           12           295          1.55515          1.95000             0                2        
           13           318          1.55515          1.87299             0                3        
           14           349          1.55515          1.82647             0                4        
           15           380          1.55515          1.78261             0                5        
           16           409          1.55515          1.75158             0                6        
           17           437          1.55515          1.72209             0                7        
           18           460          1.55515          1.70133             0                8        
           19           483          1.55515          1.68060             0                9        
           20           506          1.55515          1.65926             0               10        
           21           531          1.55515          1.63809             0               11        
           22           552          1.55515          1.62524             0               12        
           23           582          1.55515          1.61771             0               13        
           24           612          1.55515          1.60852             0               14        
           25           631          1.55515          1.60275             0               15        
           26           652          1.55515          1.59741             0               16        
           27           675          1.55515          1.59084             0               17        
           28           701          1.55081          1.58466             0                0        
           29           721          1.53585          1.57892             0                0        
           30           746          1.53585          1.57300             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           771          1.53585          1.56982             0                2        
           32           798          1.53585          1.56552             0                3        
           33           821          1.53585          1.56289             0                4        
           34           846          1.53585          1.56057             0                5        
           35           869          1.53585          1.55918             0                6        
           36           891          1.53585          1.55837             0                7        
           37           919          1.53585          1.55680             0                8        
           38           948          1.53491          1.55506             0                0        
           39           976          1.53491          1.55420             0                1        
           40           998          1.53491          1.55369             0                2        
           41          1020          1.53491          1.55308             0                3        
           42          1039          1.53491          1.55249             0                4        
           43          1062          1.53491          1.55174             0                5        
           44          1086          1.53491          1.55087             0                6        
           45          1110          1.53491          1.55002             0                7        
           46          1132          1.53491          1.54947             0                8        
           47          1151          1.53279          1.54849             0                0        
           48          1173          1.53279          1.54804             0                1        
           49          1194          1.53279          1.54753             0                2        
           50          1213          1.53279          1.54700             0                3        
           51          1234          1.53279          1.54610             0                4        
           52          1258          1.53279          1.54516             0                5        
           53          1275          1.53279          1.54429             0                6        
           54          1297          1.53279          1.54321             0                7        
           55          1316          1.53279          1.54226             0                8        
           56          1339          1.53279          1.54171             0                9        
           57          1364          1.53247          1.54093             0                0        
           58          1385          1.53226          1.54025             0                0        
           59          1402          1.53226          1.53959             0                1        
           60          1422          1.53226          1.53897             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1445          1.53226          1.53827             0                3        
           62          1469          1.53226          1.53749             0                4        
           63          1494          1.53183          1.53640             0                0        
           64          1514          1.53183          1.53605             0                1        
           65          1536          1.53183          1.53555             0                2        
           66          1557          1.53183          1.53519             0                3        
           67          1581          1.53183          1.53485             0                4        
           68          1599          1.53176          1.53453             0                0        
           69          1622          1.53176          1.53428             0                1        
           70          1643          1.53176          1.53405             0                2        
           71          1667          1.53176          1.53366             0                3        
           72          1695          1.53176          1.53327             0                4        
           73          1718          1.53176          1.53301             0                5        
           74          1740          1.53176          1.53281             0                6        
           75          1761          1.53176          1.53266             0                7        
           76          1783          1.53176          1.53252             0                8        
           77          1805          1.53139          1.53235             0                0        
           78          1822          1.53139          1.53230             0                1        
           79          1846          1.53139          1.53220             0                2        
           80          1872          1.53139          1.53214             0                3        
           81          1893          1.53139          1.53210             0                4        
           82          1913          1.53139          1.53206             0                5        
           83          1939          1.53139          1.53203             0                6        
           84          1966          1.53139          1.53199             0                7        
           85          1984          1.53139          1.53198             0                8        
           86          2007          1.53120          1.53195             0                0        
           87          2029          1.53120          1.53193             0                1        
           88          2047          1.53120          1.53192             0                2        
           89          2069          1.53120          1.53190             0                3        
           90          2089          1.53120          1.53189             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2109          1.53120          1.53188             0                5        
           92          2131          1.53120          1.53186             0                6        
           93          2154          1.53120          1.53186             0                7        
           94          2173          1.53120          1.53184             0                8        
           95          2189          1.53120          1.53183             0                9        
           96          2204          1.53090          1.53180             0                0        
           97          2227          1.53090          1.53179             0                1        
           98          2252          1.53090          1.53178             0                2        
           99          2275          1.53090          1.53176             0                3        
           100         2294          1.53090          1.53176             0                4        
           101         2316          1.53090          1.53175             0                5        
           102         2337          1.53090          1.53174             0                6        
           103         2359          1.53090          1.53172             0                7        
           104         2379          1.53090          1.53171             0                8        
           105         2395          1.53090          1.53171             0                9        
           106         2418          1.53090          1.53169             0               10        
           107         2442          1.53090          1.53166             0               11        
           108         2466          1.53090          1.53164             0               12        
           109         2489          1.53090          1.53163             0               13        
           110         2512          1.53090          1.53161             0               14        
           111         2538          1.53090          1.53158             0               15        
           112         2561          1.53090          1.53158             0               16        
           113         2584          1.53090          1.53154             0               17        
           114         2604          1.53090          1.53151             0               18        
           115         2628          1.53090          1.53148             0               19        
           116         2653          1.53090          1.53140             0               20        
           117         2680          1.53090          1.53136             0               21        
           118         2704          1.53090          1.53131             0               22        
           119         2730          1.53090          1.53127             0               23        
           120         2753          1.53090          1.53124             0               24        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         2778          1.53090          1.53121             0               25        
           122         2801          1.53090          1.53119             0               26        
           123         2827          1.53090          1.53118             0               27        
           124         2855          1.53090          1.53116             0               28        
           125         2874          1.53090          1.53115             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.877410, 0.479716]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.530904                 (Exact: 1.527864)
      g0(x):     -2.434E-005  (<= 0)
      g1(x):     -8.285E-002  (<= 0)


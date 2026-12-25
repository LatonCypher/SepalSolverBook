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
            1           80           0.03745          456.955             0                0        
            2           120          0.03745          133.099             0                1        
            3           160          0.03745          48.6021             0                2        
            4           200          0.03745          23.4950             0                3        
            5           240          0.03745          12.0157             0                4        
            6           280          0.03745          5.77808             0                5        
            7           320          0.03745          3.14924             0                6        
            8           360          0.03745          2.22304             0                7        
            9           400          0.00757          1.71514             0                0        
           10           440          0.00757          1.13382             0                1        
           11           480          0.00757          0.84623             0                2        
           12           520          0.00757          0.64935             0                3        
           13           560          0.00757          0.49207             0                4        
           14           600          0.00757          0.43127             0                5        
           15           640          0.00757          0.31914             0                6        
           16           680          0.00757          0.26730             0                7        
           17           720          0.00757          0.24689             0                8        
           18           760          0.00757          0.21614             0                9        
           19           800          0.00757          0.19527             0               10        
           20           840          0.00757          0.18053             0               11        
           21           880          0.00757          0.16835             0               12        
           22           920          0.00757          0.14857             0               13        
           23           960        5.193e-004         0.13570             0                0        
           24          1000        5.193e-004         0.12542             0                1        
           25          1040        5.193e-004         0.11371             0                2        
           26          1080        5.193e-004         0.10198             0                3        
           27          1120        5.193e-004         0.09559             0                4        
           28          1160        5.193e-004         0.08317             0                5        
           29          1200        5.193e-004         0.07808             0                6        
           30          1240        5.193e-004         0.06978             0                7        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280        5.193e-004         0.05139             0                8        
           32          1320        5.193e-004         0.04502             0                9        
           33          1360        5.193e-004         0.03660             0               10        
           34          1400        5.193e-004         0.03163             0               11        
           35          1440        5.193e-004         0.02841             0               12        
           36          1480        5.193e-004         0.02298             0               13        
           37          1520        1.123e-004         0.01793             0                0        
           38          1560        9.430e-005         0.01529             0                0        
           39          1600        9.430e-005         0.01436             0                1        
           40          1640        8.388e-005         0.01190             0                0        
           41          1680        8.388e-005         0.01085             0                1        
           42          1720        8.388e-005         0.01002             0                2        
           43          1760        8.388e-005         0.00909             0                3        
           44          1800        8.388e-005         0.00760             0                4        
           45          1840        8.388e-005         0.00719             0                5        
           46          1880        8.388e-005         0.00661             0                6        
           47          1920        8.388e-005         0.00589             0                7        
           48          1960        8.388e-005         0.00560             0                8        
           49          2000        8.388e-005         0.00531             0                9        
           50          2040        8.388e-005         0.00470             0               10        
           51          2080        8.145e-006         0.00380             0                0        
           52          2120        8.145e-006         0.00318             0                1        
           53          2160        8.145e-006         0.00250             0                2        
           54          2200        8.145e-006         0.00211             0                3        
           55          2240        8.145e-006         0.00154             0                4        
           56          2280        8.145e-006         0.00113             0                5        
           57          2320        4.569e-006       8.981e-004            0                0        
           58          2360        3.012e-006       5.624e-004            0                0        
           59          2400        3.012e-006       4.383e-004            0                1        
           60          2440        3.012e-006       2.645e-004            0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480        3.012e-006       1.678e-004            0                3        
           62          2520        3.012e-006       1.216e-004            0                4        
           63          2560        3.012e-006       8.135e-005            0                5        
           64          2600        3.012e-006       5.708e-005            0                6        
           65          2640        3.012e-006       3.790e-005            0                7        
           66          2680        3.012e-006       2.390e-005            0                8        
           67          2720        3.012e-006       1.897e-005            0                9        
           68          2760        3.012e-006       1.132e-005            0               10        
           69          2800        3.012e-006       8.701e-006            0               11        
           70          2840        2.049e-006       7.320e-006            0               12        
           71          2880        2.049e-006       6.685e-006            0               13        
           72          2920        2.049e-006       5.976e-006            0               14        
           73          2960        2.049e-006       5.141e-006            0               15        
      Stopping: population converged.
      
      Converged: True
      Best x:    [0.998575, 0.997165]  (Exact: [1, 1])
      Best f(x): 0.000002                 (Exact: 0)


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
            1           10           2.60483          0.70272          169.218             0        
            2           22           1.87233          1.58644          11.3433             0        
            3           43           1.87233          2.95237          1.42945             1        
            4           64           1.87233          4.56480          0.08004             2        
            5           92           1.87233          5.09314             0                3        
            6           125          1.87233          4.15356             0                4        
            7           157          1.77501          3.62957             0                0        
            8           185          1.77501          3.27299             0                1        
            9           217          1.68741          2.93926             0                0        
           10           248          1.68741          2.63444             0                1        
           11           278          1.68741          2.39924             0                2        
           12           312          1.68741          2.21032             0                3        
           13           337          1.68741          2.09742             0                4        
           14           364          1.68741          1.97830             0                5        
           15           387          1.68741          1.92080             0                6        
           16           413          1.61761          1.86147             0                0        
           17           440          1.61761          1.81750             0                1        
           18           472          1.61761          1.76814             0                2        
           19           502          1.61761          1.73742             0                3        
           20           526          1.61761          1.72306             0                4        
           21           552          1.61370          1.70734             0                0        
           22           582          1.61370          1.69801             0                1        
           23           617          1.59445          1.67994             0                0        
           24           642          1.59445          1.66975             0                1        
           25           673          1.56206          1.65518             0                0        
           26           695          1.56206          1.65028             0                1        
           27           724          1.56206          1.64044             0                2        
           28           753          1.56206          1.63039             0                3        
           29           777          1.56206          1.62128             0                4        
           30           796          1.56206          1.61427             0                5        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           821          1.56206          1.60852             0                6        
           32           847          1.56206          1.59935             0                7        
           33           873          1.55677          1.59033             0                0        
           34           898          1.55677          1.58345             0                1        
           35           921          1.55677          1.57924             0                2        
           36           944          1.55677          1.57611             0                3        
           37           969          1.55677          1.57306             0                4        
           38           997          1.55677          1.57080             0                5        
           39          1018          1.55677          1.56947             0                6        
           40          1044          1.55677          1.56763             0                7        
           41          1063          1.55677          1.56637             0                8        
           42          1087          1.55580          1.56498             0                0        
           43          1111          1.55543          1.56366             0                0        
           44          1141          1.55543          1.56218             0                1        
           45          1165          1.55341          1.56138             0                0        
           46          1184          1.55341          1.56074             0                1        
           47          1205          1.55341          1.56021             0                2        
           48          1228          1.55341          1.55963             0                3        
           49          1253          1.55262          1.55912             0                0        
           50          1275          1.55262          1.55853             0                1        
           51          1302          1.55262          1.55784             0                2        
           52          1327          1.55262          1.55732             0                3        
           53          1347          1.55262          1.55687             0                4        
           54          1369          1.55134          1.55606             0                0        
           55          1388          1.55134          1.55565             0                1        
           56          1409          1.54967          1.55515             0                0        
           57          1430          1.54967          1.55483             0                1        
           58          1448          1.54967          1.55459             0                2        
           59          1470          1.54967          1.55430             0                3        
           60          1496          1.54967          1.55386             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1519          1.54933          1.55343             0                0        
           62          1544          1.54933          1.55309             0                1        
           63          1560          1.54933          1.55297             0                2        
           64          1579          1.54933          1.55280             0                3        
           65          1605          1.54933          1.55256             0                4        
           66          1633          1.54933          1.55228             0                5        
           67          1662          1.54933          1.55209             0                6        
           68          1688          1.54933          1.55188             0                7        
           69          1713          1.54933          1.55176             0                8        
           70          1738          1.54931          1.55165             0                0        
           71          1758          1.54931          1.55153             0                1        
           72          1781          1.54931          1.55142             0                2        
           73          1799          1.54931          1.55128             0                3        
           74          1819          1.54931          1.55118             0                4        
           75          1840          1.54931          1.55107             0                5        
           76          1866          1.54931          1.55089             0                6        
           77          1894          1.54931          1.55071             0                7        
           78          1921          1.54931          1.55048             0                8        
           79          1948          1.54931          1.55021             0                9        
           80          1974          1.54931          1.55001             0               10        
           81          2004          1.54931          1.54987             0               11        
           82          2035          1.54930          1.54972             0                0        
           83          2063          1.54930          1.54961             0                1        
           84          2090          1.54930          1.54954             0                2        
           85          2112          1.54930          1.54950             0                3        
           86          2135          1.54930          1.54946             0                4        
           87          2162          1.54926          1.54943             0                0        
           88          2191          1.54926          1.54940             0                1        
           89          2215          1.54924          1.54938             0                0        
           90          2244          1.54922          1.54936             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2261          1.54919          1.54935             0                0        
           92          2283          1.54919          1.54934             0                1        
           93          2312          1.54919          1.54932             0                2        
           94          2335          1.54919          1.54931             0                3        
           95          2356          1.54919          1.54930             0                4        
           96          2381          1.54917          1.54929             0                0        
           97          2408          1.54917          1.54928             0                1        
           98          2426          1.54917          1.54927             0                2        
           99          2448          1.54917          1.54927             0                3        
           100         2470          1.54917          1.54926             0                4        
           101         2497          1.54917          1.54926             0                5        
           102         2519          1.54917          1.54925             0                6        
           103         2537          1.54917          1.54925             0                7        
           104         2563          1.54914          1.54924             0                0        
           105         2588          1.54914          1.54924             0                1        
           106         2613          1.54723          1.54921             0                0        
           107         2641          1.54723          1.54920             0                1        
           108         2664          1.54723          1.54920             0                2        
           109         2681          1.54723          1.54920             0                3        
           110         2709          1.54723          1.54919             0                4        
           111         2738          1.54723          1.54918             0                5        
           112         2761          1.54723          1.54918             0                6        
           113         2784          1.53358          1.54898             0                0        
           114         2805          1.53358          1.54897             0                1        
           115         2834          1.53358          1.54897             0                2        
           116         2857          1.53358          1.54894             0                3        
           117         2879          1.53358          1.54894             0                4        
           118         2902          1.53358          1.54886             0                5        
           119         2927          1.53358          1.54869             0                6        
           120         2953          1.53358          1.54857             0                7        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         2971          1.53358          1.54857             0                8        
           122         2996          1.53358          1.54850             0                9        
           123         3017          1.53358          1.54848             0               10        
           124         3037          1.53358          1.54839             0               11        
           125         3064          1.53358          1.54810             0               12        
           126         3092          1.53358          1.54796             0               13        
           127         3113          1.53358          1.54775             0               14        
           128         3135          1.53358          1.54751             0               15        
           129         3159          1.53358          1.54735             0               16        
           130         3182          1.53358          1.54667             0               17        
           131         3213          1.53358          1.54567             0               18        
           132         3236          1.53358          1.54463             0               19        
           133         3264          1.53358          1.54348             0               20        
           134         3294          1.53358          1.54245             0               21        
           135         3321          1.53358          1.54182             0               22        
           136         3342          1.53358          1.54145             0               23        
           137         3371          1.53358          1.54089             0               24        
           138         3395          1.53358          1.54037             0               25        
           139         3421          1.53358          1.53988             0               26        
           140         3442          1.53358          1.53965             0               27        
           141         3466          1.53358          1.53933             0               28        
           142         3496          1.53358          1.53885             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.886743, 0.457556]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.533586                 (Exact: 1.527864)
      g0(x):     -4.329E-003  (<= 0)
      g1(x):     -3.197E-002  (<= 0)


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
      



.. admonition:: Example 3 :  Rosenbrock function with constraint 

   
   The goal is to find the parameter vector :math:`\mathbf{x} = [x_0, x_1]^T` that
   minimizes the non-convex Rosenbrock objective function:
   
   
   .. math::
   
      \min_{\mathbf{x}} f(x_0, x_1) = 100(x_1 - x_0^2)^2 + (1 - x_0)^2
   
   
   subject to the non-linear inequality constraint restricting the domain to the unit disk:
   
   
   .. math::
   
      g(\mathbf{x}) = x_0^2 + x_1^2 - 1 \le 0
   
   
   * Initial Guess: :math:`\mathbf{x}_0 = (0, 0)`
   
   
   .. code-block:: csharp
   
      // Define the objective function
      static double fun(ColVec x) => 100 * Pow(x[1] - x[0] * x[0], 2) + Pow(1 - x[0], 2);
      // Define Inequality constraint
      static ColVec Ineq(ColVec x) => Pow(x[0], 2) + Pow(x[1], 2) - 1;
      ColVec x0 = [0, 0];
      var result = Fmincon(fun, x0, Ineq);
      Console.WriteLine($"x = {result.x.T}");
   
   
   

Ouput

   
   .. terminal::
   
      x = 
         0.7864    0.6177
      


.. admonition:: Example 4 :  Rosenbrock function with constraint, Lower and Upperbound </example>

   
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
      



.. admonition:: Example 5 :  Unconstrained Derivative-Free Optimization with Fminsearch 

   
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
      


.. admonition:: Example 6 :  Global Stochastic Optimization with Genetic Algorithm 

   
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
          MaxStallGenerations: 30,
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
            1           80           0.26405          389.108             0                0        
            2           120          0.10632          78.4598             0                0        
            3           160          0.10632          37.1088             0                1        
            4           200          0.10632          16.0417             0                2        
            5           240          0.10632          7.11889             0                3        
            6           280          0.10107          4.52935             0                0        
            7           320          0.10107          3.14663             0                1        
            8           360          0.06381          2.15274             0                0        
            9           400          0.02138          1.45668             0                0        
           10           440          0.02138          1.03219             0                1        
           11           480          0.02138          0.66341             0                2        
           12           520          0.02138          0.42250             0                3        
           13           560          0.02138          0.28369             0                4        
           14           600          0.02138          0.18278             0                5        
           15           640          0.02138          0.15028             0                6        
           16           680          0.02138          0.11371             0                7        
           17           720          0.02138          0.09597             0                8        
           18           760          0.02138          0.08671             0                9        
           19           800          0.02138          0.07543             0               10        
           20           840          0.02138          0.07092             0               11        
           21           880          0.02138          0.06504             0               12        
           22           920          0.02138          0.05992             0               13        
           23           960          0.02138          0.05511             0               14        
           24          1000          0.02138          0.05151             0               15        
           25          1040          0.02138          0.04567             0               16        
           26          1080          0.02138          0.04344             0               17        
           27          1120          0.02138          0.04016             0               18        
           28          1160          0.02138          0.03861             0               19        
           29          1200          0.02138          0.03736             0               20        
           30          1240          0.02138          0.03633             0               21        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.02138          0.03445             0               22        
           32          1320          0.02138          0.03249             0               23        
           33          1360          0.02138          0.03130             0               24        
           34          1400          0.02138          0.03032             0               25        
           35          1440          0.02138          0.02898             0               26        
           36          1480          0.02138          0.02820             0               27        
           37          1520          0.02138          0.02717             0               28        
           38          1560          0.02138          0.02657             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.853786, 0.729274]  (Exact: [1, 1])
      Best f(x): 0.021389                 (Exact: 0)


.. admonition:: Example 7 :  Constrained Global Optimization with Genetic Algorithm

   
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
            1           10           2.71643          0.82489          175.248             0        
            2           22           2.71643          1.96749          16.9196             1        
            3           37           1.99950          2.98495          2.51015             0        
            4           63           1.82595          4.98541          0.05850             0        
            5           92           1.82595          5.89704             0                1        
            6           122          1.82595          4.65227             0                2        
            7           151          1.82595          3.78242             0                3        
            8           184          1.82595          3.39522             0                4        
            9           213          1.82595          3.06425             0                5        
           10           247          1.71009          2.78026             0                0        
           11           277          1.71009          2.51545             0                1        
           12           304          1.71009          2.27432             0                2        
           13           332          1.71009          2.05752             0                3        
           14           361          1.67777          1.96271             0                0        
           15           389          1.66678          1.90359             0                0        
           16           417          1.66678          1.87343             0                1        
           17           444          1.66678          1.83953             0                2        
           18           468          1.63592          1.81337             0                0        
           19           497          1.63592          1.79328             0                1        
           20           520          1.63592          1.77559             0                2        
           21           544          1.63592          1.76082             0                3        
           22           571          1.63592          1.74960             0                4        
           23           597          1.63373          1.73307             0                0        
           24           623          1.63373          1.71878             0                1        
           25           652          1.56013          1.70139             0                0        
           26           685          1.56013          1.68496             0                1        
           27           707          1.56013          1.67854             0                2        
           28           740          1.56013          1.66476             0                3        
           29           768          1.56013          1.65559             0                4        
           30           790          1.56013          1.65091             0                5        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           814          1.54951          1.64441             0                0        
           32           844          1.54951          1.63689             0                1        
           33           870          1.54951          1.63181             0                2        
           34           896          1.54951          1.62819             0                3        
           35           918          1.54951          1.62513             0                4        
           36           940          1.54951          1.62348             0                5        
           37           966          1.54951          1.61855             0                6        
           38           988          1.54951          1.61600             0                7        
           39          1009          1.54951          1.61364             0                8        
           40          1042          1.54951          1.60975             0                9        
           41          1067          1.54951          1.60558             0               10        
           42          1093          1.54951          1.60061             0               11        
           43          1118          1.54951          1.59580             0               12        
           44          1143          1.54951          1.59205             0               13        
           45          1169          1.54951          1.58851             0               14        
           46          1190          1.54814          1.58458             0                0        
           47          1214          1.54814          1.58069             0                1        
           48          1235          1.54814          1.57750             0                2        
           49          1260          1.54814          1.57346             0                3        
           50          1280          1.54814          1.57136             0                4        
           51          1304          1.54814          1.56814             0                5        
           52          1323          1.54814          1.56631             0                6        
           53          1346          1.54814          1.56463             0                7        
           54          1369          1.54814          1.56316             0                8        
           55          1392          1.54720          1.56148             0                0        
           56          1415          1.54720          1.56046             0                1        
           57          1438          1.54720          1.55913             0                2        
           58          1460          1.54720          1.55762             0                3        
           59          1482          1.54720          1.55618             0                4        
           60          1513          1.54720          1.55474             0                5        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1533          1.54720          1.55390             0                6        
           62          1554          1.54720          1.55304             0                7        
           63          1580          1.54720          1.55216             0                8        
           64          1607          1.54720          1.55126             0                9        
           65          1631          1.54720          1.55070             0               10        
           66          1650          1.54720          1.55004             0               11        
           67          1679          1.54720          1.54940             0               12        
           68          1705          1.54720          1.54895             0               13        
           69          1733          1.54720          1.54864             0               14        
           70          1761          1.54720          1.54839             0               15        
           71          1791          1.54709          1.54812             0                0        
           72          1810          1.54709          1.54803             0                1        
           73          1835          1.54709          1.54793             0                2        
           74          1852          1.54709          1.54786             0                3        
           75          1868          1.54709          1.54779             0                4        
           76          1893          1.54709          1.54769             0                5        
           77          1917          1.54707          1.54761             0                0        
           78          1940          1.54707          1.54752             0                1        
           79          1958          1.54701          1.54744             0                0        
           80          1981          1.54696          1.54738             0                0        
           81          2007          1.54696          1.54731             0                1        
           82          2032          1.54696          1.54725             0                2        
           83          2057          1.54696          1.54722             0                3        
           84          2078          1.54696          1.54720             0                4        
           85          2097          1.54696          1.54719             0                5        
           86          2120          1.54696          1.54717             0                6        
           87          2138          1.54696          1.54717             0                7        
           88          2160          1.54696          1.54716             0                8        
           89          2183          1.54696          1.54715             0                9        
           90          2203          1.54696          1.54714             0               10        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2228          1.54696          1.54713             0               11        
           92          2251          1.54696          1.54712             0               12        
           93          2275          1.54696          1.54711             0               13        
           94          2301          1.54696          1.54710             0               14        
           95          2328          1.54696          1.54708             0               15        
           96          2353          1.54696          1.54707             0               16        
           97          2379          1.54696          1.54706             0               17        
           98          2403          1.54696          1.54705             0               18        
           99          2427          1.54696          1.54704             0               19        
           100         2451          1.54696          1.54703             0               20        
           101         2478          1.54696          1.54703             0               21        
           102         2498          1.54694          1.54702             0                0        
           103         2523          1.54694          1.54702             0                1        
           104         2551          1.54694          1.54701             0                2        
           105         2574          1.54694          1.54701             0                3        
           106         2596          1.54694          1.54701             0                4        
           107         2619          1.54694          1.54701             0                5        
           108         2643          1.54694          1.54701             0                6        
           109         2663          1.54694          1.54701             0                7        
           110         2687          1.54694          1.54700             0                8        
           111         2714          1.54694          1.54700             0                9        
           112         2741          1.54694          1.54700             0               10        
           113         2765          1.54694          1.54700             0               11        
           114         2790          1.54693          1.54699             0                0        
           115         2815          1.54692          1.54699             0                0        
           116         2835          1.54689          1.54699             0                0        
           117         2861          1.54689          1.54698             0                1        
           118         2889          1.54689          1.54698             0                2        
           119         2917          1.54689          1.54697             0                3        
           120         2942          1.54689          1.54697             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         2963          1.54689          1.54696             0                5        
           122         2993          1.54689          1.54696             0                6        
           123         3016          1.54689          1.54695             0                7        
           124         3043          1.54689          1.54694             0                8        
           125         3071          1.54689          1.54694             0                9        
           126         3101          1.54689          1.54693             0               10        
           127         3129          1.54689          1.54693             0               11        
           128         3151          1.54689          1.54693             0               12        
           129         3173          1.54689          1.54692             0               13        
           130         3202          1.54689          1.54692             0               14        
           131         3225          1.54689          1.54692             0               15        
           132         3247          1.53588          1.54678             0                0        
           133         3271          1.53588          1.54678             0                1        
           134         3294          1.53588          1.54677             0                2        
           135         3320          1.53588          1.54677             0                3        
           136         3347          1.53588          1.54677             0                4        
           137         3374          1.53588          1.54677             0                5        
           138         3395          1.53588          1.54676             0                6        
           139         3426          1.53588          1.54676             0                7        
           140         3451          1.53588          1.54670             0                8        
           141         3477          1.53588          1.54670             0                9        
           142         3501          1.53588          1.54670             0               10        
           143         3524          1.53588          1.54667             0               11        
           144         3544          1.53588          1.54660             0               12        
           145         3565          1.53588          1.54656             0               13        
           146         3586          1.53588          1.54651             0               14        
           147         3613          1.53588          1.54651             0               15        
           148         3633          1.53588          1.54643             0               16        
           149         3653          1.53588          1.54628             0               17        
           150         3680          1.53588          1.54623             0               18        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.866306, 0.499374]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.535888                 (Exact: 1.527864)
      g0(x):     -1.389E-004  (<= 0)
      g1(x):     -1.324E-001  (<= 0)


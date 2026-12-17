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
            1           80           0.79726          503.739             0                0        
            2           120          0.10439          132.379             0                0        
            3           160          0.10439          54.2185             0                1        
            4           200          0.10439          24.0575             0                2        
            5           240          0.10439          13.1242             0                3        
            6           280          0.10439          7.21083             0                4        
            7           320          0.10439          4.81064             0                5        
            8           360          0.03485          3.66808             0                0        
            9           400          0.03485          2.58413             0                1        
           10           440          0.03485          2.13959             0                2        
           11           480          0.00390          1.55320             0                0        
           12           520          0.00390          1.22150             0                1        
           13           560          0.00390          1.02233             0                2        
           14           600          0.00390          0.71086             0                3        
           15           640          0.00390          0.51547             0                4        
           16           680          0.00390          0.43173             0                5        
           17           720          0.00390          0.35356             0                6        
           18           760          0.00390          0.28918             0                7        
           19           800          0.00390          0.24279             0                8        
           20           840          0.00390          0.18396             0                9        
           21           880          0.00390          0.14711             0               10        
           22           920          0.00390          0.11379             0               11        
           23           960          0.00390          0.08893             0               12        
           24          1000          0.00390          0.07874             0               13        
           25          1040          0.00390          0.07331             0               14        
           26          1080          0.00390          0.06777             0               15        
           27          1120          0.00390          0.06172             0               16        
           28          1160          0.00390          0.05600             0               17        
           29          1200          0.00390          0.05041             0               18        
           30          1240          0.00390          0.04386             0               19        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.00390          0.03950             0               20        
           32          1320          0.00390          0.03542             0               21        
           33          1360          0.00390          0.03212             0               22        
           34          1400          0.00390          0.02978             0               23        
           35          1440          0.00390          0.02737             0               24        
           36          1480          0.00390          0.02473             0               25        
           37          1520          0.00390          0.02358             0               26        
           38          1560          0.00390          0.02119             0               27        
           39          1600          0.00390          0.02020             0               28        
           40          1640          0.00390          0.01888             0               29        
           41          1680          0.00390          0.01779             0               30        
           42          1720          0.00390          0.01704             0               31        
           43          1760          0.00390          0.01626             0               32        
           44          1800          0.00390          0.01506             0               33        
           45          1840          0.00390          0.01467             0               34        
           46          1880          0.00390          0.01403             0               35        
           47          1920          0.00390          0.01356             0               36        
           48          1960          0.00390          0.01337             0               37        
           49          2000          0.00390          0.01284             0               38        
           50          2040          0.00390          0.01217             0               39        
           51          2080          0.00390          0.01144             0               40        
           52          2120          0.00385          0.00983             0                0        
           53          2160          0.00368          0.00878             0                0        
           54          2200          0.00368          0.00753             0                1        
           55          2240          0.00368          0.00635             0                2        
           56          2280          0.00368          0.00547             0                3        
           57          2320          0.00368          0.00517             0                4        
           58          2360          0.00368          0.00497             0                5        
           59          2400          0.00368          0.00477             0                6        
           60          2440          0.00367          0.00459             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00367          0.00452             0                1        
           62          2520          0.00367          0.00438             0                2        
           63          2560          0.00362          0.00427             0                0        
           64          2600          0.00362          0.00419             0                1        
           65          2640          0.00338          0.00409             0                0        
           66          2680          0.00338          0.00404             0                1        
           67          2720          0.00338          0.00399             0                2        
           68          2760          0.00337          0.00393             0                0        
           69          2800          0.00337          0.00389             0                1        
           70          2840          0.00337          0.00385             0                2        
           71          2880          0.00337          0.00380             0                3        
           72          2920          0.00337          0.00376             0                4        
           73          2960          0.00337          0.00373             0                5        
           74          3000          0.00337          0.00370             0                6        
           75          3040          0.00337          0.00368             0                7        
           76          3080          0.00337          0.00364             0                8        
           77          3120          0.00337          0.00363             0                9        
           78          3160          0.00337          0.00362             0               10        
           79          3200          0.00337          0.00361             0               11        
           80          3240          0.00334          0.00359             0                0        
           81          3280          0.00334          0.00357             0                1        
           82          3320          0.00334          0.00355             0                2        
           83          3360          0.00334          0.00353             0                3        
           84          3400          0.00334          0.00352             0                4        
           85          3440          0.00334          0.00350             0                5        
           86          3480          0.00333          0.00348             0                0        
           87          3520          0.00333          0.00347             0                1        
           88          3560          0.00333          0.00345             0                2        
           89          3600          0.00332          0.00343             0                0        
           90          3640          0.00332          0.00341             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680          0.00331          0.00339             0                0        
           92          3720          0.00331          0.00338             0                1        
           93          3760          0.00331          0.00337             0                2        
           94          3800          0.00331          0.00336             0                3        
           95          3840          0.00331          0.00335             0                4        
           96          3880          0.00331          0.00334             0                5        
           97          3920          0.00331          0.00334             0                6        
           98          3960          0.00331          0.00333             0                7        
           99          4000          0.00331          0.00333             0                8        
           100         4040          0.00331          0.00333             0                0        
           101         4080          0.00331          0.00333             0                1        
           102         4120          0.00331          0.00332             0                2        
           103         4160          0.00331          0.00332             0                3        
           104         4200          0.00331          0.00332             0                4        
           105         4240          0.00331          0.00332             0                0        
           106         4280          0.00331          0.00332             0                1        
           107         4320          0.00331          0.00332             0                2        
           108         4360          0.00331          0.00331             0                3        
           109         4400          0.00331          0.00331             0                4        
           110         4440          0.00331          0.00331             0                0        
           111         4480          0.00331          0.00331             0                1        
           112         4520          0.00331          0.00331             0                2        
           113         4560          0.00331          0.00331             0                3        
      Stopping: population converged.
      
      Converged: True
      Best x:    [1.057567, 1.118507]  (Exact: [1, 1])
      Best f(x): 0.003314                 (Exact: 0)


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
            1            7           4.37143          0.57789          227.314             0        
            2           17           3.64684          1.31510          16.7876             0        
            3           32           2.06049          2.42884          3.18972             0        
            4           58           2.06049          4.19943          0.11768             1        
            5           87           2.06049          5.36134             0                2        
            6           118          2.06049          4.37951             0                3        
            7           149          2.06049          3.72704             0                4        
            8           180          2.06049          3.27500             0                5        
            9           218          2.04864          2.97519             0                0        
           10           250          2.04864          2.75152             0                1        
           11           281          2.04864          2.60457             0                2        
           12           312          2.04864          2.49691             0                3        
           13           342          1.55975          2.40622             0                0        
           14           377          1.55975          2.34071             0                1        
           15           407          1.55975          2.29171             0                2        
           16           439          1.55975          2.23234             0                3        
           17           467          1.55975          2.19907             0                4        
           18           499          1.55975          2.16305             0                5        
           19           520          1.55975          2.13359             0                6        
           20           543          1.55975          2.09789             0                7        
           21           575          1.55975          2.05894             0                8        
           22           598          1.55975          2.02144             0                9        
           23           626          1.55975          1.98166             0               10        
           24           654          1.55975          1.94010             0               11        
           25           679          1.55975          1.89298             0               12        
           26           707          1.55975          1.83801             0               13        
           27           738          1.55975          1.77873             0               14        
           28           764          1.55975          1.73864             0               15        
           29           789          1.55975          1.71026             0               16        
           30           817          1.55975          1.67577             0               17        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           843          1.55975          1.65213             0               18        
           32           876          1.55975          1.63509             0               19        
           33           899          1.55975          1.62399             0               20        
           34           921          1.53261          1.61449             0                0        
           35           950          1.52942          1.60556             0                0        
           36           969          1.52942          1.59973             0                1        
           37           995          1.52942          1.59316             0                2        
           38          1018          1.52942          1.58731             0                3        
           39          1048          1.52942          1.57902             0                4        
           40          1076          1.52942          1.57400             0                5        
           41          1094          1.52942          1.57112             0                6        
           42          1125          1.52942          1.56612             0                7        
           43          1150          1.52942          1.56169             0                8        
           44          1171          1.52942          1.55993             0                9        
           45          1190          1.52942          1.55752             0               10        
           46          1216          1.52942          1.55418             0               11        
           47          1236          1.52942          1.55029             0               12        
           48          1261          1.52942          1.54649             0               13        
           49          1281          1.52942          1.54483             0               14        
           50          1303          1.52942          1.54285             0               15        
           51          1325          1.52942          1.53992             0               16        
           52          1350          1.52942          1.53813             0               17        
           53          1373          1.52942          1.53634             0               18        
           54          1397          1.52938          1.53501             0                0        
           55          1422          1.52938          1.53375             0                1        
           56          1451          1.52938          1.53289             0                2        
           57          1472          1.52938          1.53226             0                3        
           58          1499          1.52938          1.53182             0                4        
           59          1517          1.52937          1.53152             0                5        
           60          1543          1.52937          1.53109             0                6        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1568          1.52937          1.53080             0                7        
           62          1594          1.52933          1.53051             0                0        
           63          1618          1.52883          1.53026             0                0        
           64          1640          1.52883          1.53016             0                1        
           65          1665          1.52883          1.52998             0                2        
           66          1700          1.52883          1.52983             0                3        
           67          1719          1.52883          1.52978             0                4        
           68          1738          1.52883          1.52971             0                5        
           69          1756          1.52883          1.52968             0                6        
           70          1776          1.52883          1.52964             0                7        
           71          1797          1.52883          1.52960             0                8        
           72          1815          1.52883          1.52957             0                9        
           73          1835          1.52883          1.52954             0               10        
           74          1855          1.52883          1.52952             0               11        
           75          1876          1.52883          1.52949             0               12        
           76          1897          1.52883          1.52947             0               13        
           77          1913          1.52883          1.52946             0               14        
           78          1939          1.52883          1.52943             0               15        
           79          1960          1.52883          1.52942             0               16        
           80          1981          1.52883          1.52938             0               17        
           81          1999          1.52883          1.52937             0               18        
           82          2020          1.52883          1.52935             0               19        
           83          2038          1.52883          1.52934             0               20        
           84          2055          1.52883          1.52932             0               21        
           85          2071          1.52883          1.52930             0               22        
           86          2094          1.52883          1.52927             0               23        
           87          2119          1.52883          1.52925             0               24        
           88          2139          1.52883          1.52923             0               25        
           89          2158          1.52883          1.52919             0               26        
           90          2175          1.52883          1.52918             0               27        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2191          1.52883          1.52916             0               28        
           92          2214          1.52883          1.52914             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.885346, 0.464857]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.528831                 (Exact: 1.527864)
      g0(x):     -7.038E-005  (<= 0)
      g1(x):     -4.684E-002  (<= 0)


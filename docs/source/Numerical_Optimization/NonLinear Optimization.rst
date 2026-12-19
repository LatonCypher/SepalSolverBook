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
            1           80           0.07754          438.463             0                0        
            2           120          0.07754          86.7769             0                1        
            3           160          0.07754          31.2526             0                2        
            4           200          0.07754          12.7611             0                3        
            5           240          0.07754          6.26646             0                4        
            6           280          0.07754          4.28874             0                5        
            7           320          0.07754          2.86393             0                6        
            8           360          0.07754          1.96160             0                7        
            9           400          0.07754          1.42157             0                8        
           10           440          0.07754          1.10887             0                9        
           11           480          0.07754          0.82383             0               10        
           12           520          0.07754          0.72165             0               11        
           13           560          0.07754          0.60164             0               12        
           14           600          0.07754          0.54060             0               13        
           15           640          0.07754          0.47754             0               14        
           16           680          0.07754          0.44117             0               15        
           17           720          0.07754          0.42126             0               16        
           18           760          0.07754          0.39500             0               17        
           19           800          0.07754          0.35630             0               18        
           20           840          0.07754          0.33076             0               19        
           21           880          0.07754          0.29910             0               20        
           22           920          0.07754          0.28629             0               21        
           23           960          0.07754          0.25747             0               22        
           24          1000          0.07754          0.24587             0               23        
           25          1040          0.07754          0.22664             0               24        
           26          1080          0.07754          0.21498             0               25        
           27          1120          0.07754          0.19102             0               26        
           28          1160          0.07754          0.17928             0               27        
           29          1200          0.07754          0.16652             0               28        
           30          1240          0.07754          0.15207             0               29        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.07754          0.13485             0               30        
           32          1320          0.07754          0.12227             0               31        
           33          1360          0.07754          0.10946             0               32        
           34          1400          0.07754          0.10342             0               33        
           35          1440          0.07754          0.09749             0               34        
           36          1480          0.07754          0.09138             0               35        
           37          1520          0.07754          0.08927             0               36        
           38          1560          0.07754          0.08817             0               37        
           39          1600          0.07427          0.08676             0                0        
           40          1640          0.07427          0.08601             0                1        
           41          1680          0.04588          0.08482             0                0        
           42          1720          0.00658          0.08219             0                0        
           43          1760          0.00658          0.08119             0                1        
           44          1800          0.00658          0.08023             0                2        
           45          1840          0.00658          0.07935             0                3        
           46          1880          0.00658          0.07895             0                4        
           47          1920          0.00658          0.07834             0                5        
           48          1960          0.00658          0.07608             0                6        
           49          2000          0.00658          0.07492             0                7        
           50          2040          0.00658          0.07451             0                8        
           51          2080          0.00658          0.07432             0                9        
           52          2120          0.00658          0.07357             0               10        
           53          2160          0.00658          0.07252             0               11        
           54          2200          0.00658          0.07058             0               12        
           55          2240          0.00658          0.06890             0               13        
           56          2280          0.00658          0.06625             0               14        
           57          2320          0.00658          0.06085             0               15        
           58          2360          0.00658          0.05807             0               16        
           59          2400          0.00658          0.05285             0               17        
           60          2440          0.00658          0.04379             0               18        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00658          0.03485             0               19        
           62          2520          0.00658          0.02824             0               20        
           63          2560          0.00658          0.02471             0               21        
           64          2600          0.00658          0.02313             0               22        
           65          2640          0.00658          0.02275             0               23        
           66          2680          0.00273          0.02224             0                0        
           67          2720          0.00273          0.02186             0                1        
           68          2760          0.00273          0.02152             0                2        
           69          2800          0.00273          0.02123             0                3        
           70          2840          0.00157          0.02088             0                0        
           71          2880          0.00157          0.02040             0                1        
           72          2920          0.00157          0.02018             0                2        
           73          2960          0.00157          0.01993             0                3        
           74          3000          0.00157          0.01950             0                4        
           75          3040          0.00157          0.01889             0                5        
           76          3080          0.00157          0.01803             0                6        
           77          3120          0.00157          0.01748             0                7        
           78          3160          0.00157          0.01666             0                8        
           79          3200          0.00157          0.01613             0                9        
           80          3240          0.00157          0.01541             0               10        
           81          3280          0.00157          0.01455             0               11        
           82          3320          0.00157          0.01343             0               12        
           83          3360        8.434e-004         0.01168             0                0        
           84          3400        8.434e-004         0.01051             0                1        
           85          3440        8.434e-004         0.00910             0                2        
           86          3480        1.162e-004         0.00749             0                0        
           87          3520        1.162e-004         0.00635             0                1        
           88          3560        1.162e-004         0.00585             0                2        
           89          3600        1.162e-004         0.00559             0                3        
           90          3640        1.162e-004         0.00524             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680        1.162e-004         0.00498             0                5        
           92          3720        6.683e-005         0.00468             0                0        
           93          3760        6.683e-005         0.00462             0                1        
           94          3800        6.683e-005         0.00445             0                2        
           95          3840        6.683e-005         0.00393             0                3        
           96          3880        3.049e-005         0.00367             0                0        
           97          3920        3.049e-005         0.00355             0                1        
           98          3960        3.049e-005         0.00308             0                2        
           99          4000        3.049e-005         0.00264             0                3        
           100         4040        3.020e-005         0.00224             0                4        
           101         4080        3.020e-005         0.00193             0                5        
           102         4120        3.020e-005         0.00148             0                6        
           103         4160        2.475e-005         0.00114             0                0        
           104         4200        2.475e-005       8.804e-004            0                1        
           105         4240        2.475e-005       6.280e-004            0                2        
           106         4280        2.475e-005       4.212e-004            0                3        
           107         4320        3.794e-006       2.844e-004            0                0        
           108         4360        3.794e-006       1.402e-004            0                1        
           109         4400        3.794e-006       9.228e-005            0                2        
           110         4440        3.794e-006       6.832e-005            0                3        
           111         4480        3.794e-006       5.246e-005            0                4        
           112         4520        3.794e-006       4.070e-005            0                5        
           113         4560        3.794e-006       3.421e-005            0                6        
           114         4600        3.794e-006       3.094e-005            0                7        
           115         4640        3.794e-006       2.961e-005            0                8        
           116         4680        3.794e-006       2.828e-005            0                9        
           117         4720        3.794e-006       2.733e-005            0               10        
           118         4760        3.794e-006       2.679e-005            0               11        
           119         4800        3.794e-006       2.630e-005            0               12        
           120         4840        3.794e-006       2.600e-005            0               13        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880        3.794e-006       2.551e-005            0               14        
           122         4920        3.794e-006       2.527e-005            0               15        
           123         4960        3.794e-006       2.481e-005            0               16        
           124         5000        3.794e-006       2.439e-005            0               17        
           125         5040        3.794e-006       2.410e-005            0               18        
           126         5080        3.794e-006       2.389e-005            0               19        
           127         5120        3.794e-006       2.377e-005            0               20        
           128         5160        3.794e-006       2.344e-005            0               21        
           129         5200        3.794e-006       2.300e-005            0               22        
           130         5240        3.794e-006       2.250e-005            0               23        
           131         5280        3.794e-006       2.220e-005            0               24        
           132         5320        3.794e-006       2.187e-005            0               25        
           133         5360        3.794e-006       2.149e-005            0               26        
           134         5400        3.794e-006       2.106e-005            0               27        
           135         5440        3.794e-006       2.037e-005            0               28        
           136         5480        3.794e-006       1.995e-005            0               29        
           137         5520        3.794e-006       1.963e-005            0               30        
           138         5560        3.794e-006       1.910e-005            0               31        
           139         5600        3.794e-006       1.867e-005            0               32        
           140         5640        3.794e-006       1.811e-005            0               33        
           141         5680        3.794e-006       1.784e-005            0               34        
           142         5720        3.794e-006       1.770e-005            0               35        
           143         5760        3.794e-006       1.745e-005            0               36        
           144         5800        3.794e-006       1.724e-005            0               37        
           145         5840        3.794e-006       1.719e-005            0               38        
           146         5880        3.794e-006       1.701e-005            0               39        
           147         5920        3.794e-006       1.664e-005            0               40        
           148         5960        3.794e-006       1.643e-005            0               41        
           149         6000        3.794e-006       1.636e-005            0               42        
           150         6040        3.794e-006       1.613e-005            0               43        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.998533, 0.996940]  (Exact: [1, 1])
      Best f(x): 0.000004                 (Exact: 0)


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
            1           11           2.74656          0.79100          271.269             0        
            2           21           2.45481          1.43078          14.0751             0        
            3           42           2.00197          2.83497          1.60420             0        
            4           67           1.81865          4.53332          0.10258             0        
            5           94           1.77232          4.88574             0                0        
            6           127          1.66189          4.08505             0                0        
            7           159          1.63698          3.51071             0                0        
            8           191          1.63698          3.10144             0                1        
            9           219          1.63698          2.71804             0                2        
           10           248          1.59651          2.38052             0                0        
           11           273          1.59651          2.17863             0                1        
           12           307          1.59651          1.99007             0                2        
           13           338          1.59651          1.88097             0                3        
           14           364          1.59651          1.81305             0                4        
           15           388          1.59651          1.77150             0                5        
           16           417          1.56404          1.72524             0                0        
           17           445          1.56404          1.68629             0                1        
           18           470          1.56404          1.66441             0                2        
           19           499          1.56404          1.63931             0                3        
           20           523          1.55950          1.62434             0                0        
           21           550          1.55603          1.60977             0                0        
           22           574          1.55365          1.60089             0                0        
           23           596          1.55365          1.59369             0                1        
           24           621          1.55363          1.58904             0                0        
           25           643          1.55363          1.58291             0                1        
           26           666          1.55363          1.57909             0                2        
           27           689          1.54785          1.57363             0                0        
           28           715          1.54785          1.56824             0                1        
           29           741          1.54785          1.56360             0                2        
           30           766          1.54573          1.56010             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           789          1.54573          1.55840             0                1        
           32           817          1.54573          1.55622             0                2        
           33           838          1.54573          1.55501             0                3        
           34           867          1.54569          1.55338             0                0        
           35           895          1.54515          1.55153             0                0        
           36           925          1.54337          1.54986             0                0        
           37           946          1.54337          1.54882             0                1        
           38           968          1.54337          1.54806             0                2        
           39           991          1.54337          1.54761             0                3        
           40          1018          1.54263          1.54699             0                0        
           41          1043          1.54263          1.54652             0                1        
           42          1071          1.54263          1.54604             0                2        
           43          1092          1.54263          1.54581             0                3        
           44          1118          1.54263          1.54549             0                4        
           45          1142          1.54263          1.54516             0                5        
           46          1168          1.54263          1.54481             0                6        
           47          1191          1.54263          1.54447             0                7        
           48          1216          1.54263          1.54413             0                8        
           49          1240          1.54239          1.54386             0                0        
           50          1271          1.54239          1.54352             0                1        
           51          1296          1.54239          1.54334             0                2        
           52          1324          1.54239          1.54312             0                3        
           53          1356          1.54239          1.54296             0                4        
           54          1381          1.54239          1.54289             0                5        
           55          1406          1.54239          1.54281             0                6        
           56          1430          1.54239          1.54278             0                7        
           57          1451          1.54239          1.54273             0                8        
           58          1477          1.54239          1.54269             0                9        
           59          1505          1.54239          1.54266             0               10        
           60          1529          1.54239          1.54265             0               11        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1553          1.54239          1.54262             0               12        
           62          1577          1.54233          1.54260             0                0        
           63          1596          1.54233          1.54257             0                1        
           64          1621          1.54227          1.54255             0                0        
           65          1644          1.54227          1.54253             0                1        
           66          1668          1.54227          1.54250             0                2        
           67          1691          1.54227          1.54247             0                3        
           68          1712          1.54227          1.54244             0                4        
           69          1735          1.54227          1.54242             0                5        
           70          1762          1.54227          1.54239             0                6        
           71          1782          1.54227          1.54238             0                7        
           72          1800          1.54227          1.54237             0                8        
           73          1822          1.54225          1.54236             0                0        
           74          1841          1.54225          1.54235             0                1        
           75          1862          1.54222          1.54233             0                0        
           76          1887          1.54222          1.54231             0                1        
           77          1914          1.54222          1.54231             0                2        
           78          1934          1.54222          1.54230             0                3        
           79          1960          1.54222          1.54229             0                4        
           80          1984          1.54222          1.54229             0                5        
           81          2005          1.53618          1.54220             0                0        
           82          2032          1.53618          1.54220             0                1        
           83          2050          1.53618          1.54220             0                2        
           84          2066          1.53618          1.54220             0                3        
           85          2087          1.53618          1.54219             0                4        
           86          2112          1.53618          1.54219             0                5        
           87          2139          1.53618          1.54219             0                6        
           88          2156          1.53618          1.54219             0                7        
           89          2180          1.53618          1.54218             0                8        
           90          2193          1.53618          1.54218             0                9        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2210          1.53618          1.54218             0               10        
           92          2230          1.53618          1.54218             0               11        
           93          2250          1.53618          1.54218             0               12        
           94          2275          1.53618          1.54217             0               13        
           95          2296          1.53618          1.54217             0               14        
           96          2315          1.53618          1.54211             0               15        
           97          2336          1.53618          1.54211             0               16        
           98          2361          1.52968          1.54195             0                0        
           99          2386          1.52968          1.54195             0                1        
           100         2414          1.52968          1.54195             0                2        
           101         2440          1.52968          1.54195             0                3        
           102         2464          1.52968          1.54195             0                4        
           103         2489          1.52968          1.54195             0                5        
           104         2510          1.52968          1.54195             0                6        
           105         2531          1.52968          1.54194             0                7        
           106         2553          1.52968          1.54194             0                8        
           107         2577          1.52968          1.54194             0                9        
           108         2602          1.52968          1.54171             0               10        
           109         2624          1.52968          1.54171             0               11        
           110         2650          1.52968          1.54167             0               12        
           111         2667          1.52968          1.54167             0               13        
           112         2688          1.52968          1.54166             0               14        
           113         2709          1.52968          1.54155             0               15        
           114         2731          1.52968          1.54155             0               16        
           115         2753          1.52968          1.54155             0               17        
           116         2776          1.52968          1.54140             0               18        
           117         2797          1.52968          1.54130             0               19        
           118         2819          1.52968          1.54130             0               20        
           119         2842          1.52968          1.54130             0               21        
           120         2861          1.52968          1.54126             0               22        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         2881          1.52968          1.54126             0               23        
           122         2904          1.52968          1.54114             0               24        
           123         2922          1.52968          1.54103             0               25        
           124         2940          1.52968          1.54103             0               26        
           125         2963          1.52968          1.54082             0               27        
           126         2982          1.52968          1.54074             0               28        
           127         3008          1.52968          1.54067             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.887956, 0.458663]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.529687                 (Exact: 1.527864)
      g0(x):     -1.162E-003  (<= 0)
      g1(x):     -3.279E-002  (<= 0)


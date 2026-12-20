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
            1           80           0.02026          397.392             0                0        
            2           120          0.02026          80.0755             0                1        
            3           160          0.02026          32.0857             0                2        
            4           200          0.02026          17.4592             0                3        
            5           240          0.02026          8.50784             0                4        
            6           280          0.02026          5.05997             0                5        
            7           320          0.02026          3.24226             0                6        
            8           360          0.02026          2.48241             0                7        
            9           400          0.02026          2.03625             0                8        
           10           440          0.02026          1.57374             0                9        
           11           480          0.02026          1.13879             0               10        
           12           520          0.02026          0.94223             0               11        
           13           560          0.02026          0.69315             0               12        
           14           600          0.02026          0.51887             0               13        
           15           640          0.02026          0.39204             0               14        
           16           680          0.02026          0.30404             0               15        
           17           720          0.02026          0.23388             0               16        
           18           760          0.01757          0.17051             0                0        
           19           800          0.01757          0.14363             0                1        
           20           840          0.01757          0.10444             0                2        
           21           880          0.01757          0.08170             0                3        
           22           920          0.01757          0.07021             0                4        
           23           960          0.01757          0.05799             0                5        
           24          1000          0.01754          0.04922             0                0        
           25          1040          0.01331          0.04244             0                0        
           26          1080          0.01331          0.03667             0                1        
           27          1120          0.01331          0.03213             0                2        
           28          1160          0.01331          0.02954             0                3        
           29          1200          0.01331          0.02684             0                4        
           30          1240          0.01331          0.02491             0                5        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.01331          0.02327             0                6        
           32          1320          0.01331          0.02157             0                7        
           33          1360          0.01331          0.02081             0                8        
           34          1400          0.01331          0.02043             0                9        
           35          1440          0.01331          0.02005             0               10        
           36          1480          0.01331          0.01970             0               11        
           37          1520          0.01331          0.01922             0               12        
           38          1560          0.01331          0.01891             0               13        
           39          1600          0.01214          0.01847             0                0        
           40          1640          0.01214          0.01803             0                1        
           41          1680          0.01214          0.01750             0                2        
           42          1720          0.01214          0.01722             0                3        
           43          1760          0.01214          0.01684             0                4        
           44          1800          0.01214          0.01620             0                5        
           45          1840          0.01214          0.01587             0                6        
           46          1880          0.01214          0.01548             0                7        
           47          1920          0.01214          0.01500             0                8        
           48          1960          0.01214          0.01468             0                9        
           49          2000          0.01214          0.01458             0               10        
           50          2040          0.01214          0.01428             0               11        
           51          2080          0.01195          0.01383             0                0        
           52          2120          0.01195          0.01344             0                1        
           53          2160          0.01195          0.01311             0                2        
           54          2200          0.01017          0.01276             0                0        
           55          2240          0.00529          0.01249             0                0        
           56          2280          0.00529          0.01235             0                1        
           57          2320          0.00529          0.01226             0                2        
           58          2360          0.00529          0.01218             0                3        
           59          2400          0.00529          0.01212             0                4        
           60          2440          0.00529          0.01206             0                5        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00529          0.01203             0                6        
           62          2520          0.00529          0.01199             0                7        
           63          2560          0.00529          0.01195             0                8        
           64          2600          0.00529          0.01192             0                9        
           65          2640          0.00529          0.01189             0               10        
           66          2680          0.00529          0.01188             0               11        
           67          2720          0.00529          0.01186             0               12        
           68          2760          0.00529          0.01184             0               13        
           69          2800          0.00529          0.01182             0               14        
           70          2840          0.00529          0.01181             0               15        
           71          2880          0.00529          0.01178             0               16        
           72          2920          0.00529          0.01174             0               17        
           73          2960          0.00529          0.01173             0               18        
           74          3000          0.00360          0.01162             0                0        
           75          3040          0.00360          0.01162             0                1        
           76          3080        3.307e-004         0.01146             0                0        
           77          3120        3.307e-004         0.01142             0                1        
           78          3160        3.307e-004         0.01139             0                2        
           79          3200        3.307e-004         0.01135             0                3        
           80          3240        3.307e-004         0.01130             0                4        
           81          3280        3.307e-004         0.01123             0                5        
           82          3320        3.307e-004         0.01117             0                6        
           83          3360        3.307e-004         0.01110             0                7        
           84          3400        3.307e-004         0.01095             0                8        
           85          3440        3.307e-004         0.01090             0                9        
           86          3480        3.307e-004         0.01077             0               10        
           87          3520        3.307e-004         0.01057             0               11        
           88          3560        3.307e-004         0.01042             0               12        
           89          3600        3.307e-004         0.01029             0               13        
           90          3640        3.307e-004         0.01023             0               14        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680        3.307e-004         0.01014             0               15        
           92          3720        3.307e-004         0.01005             0               16        
           93          3760        3.307e-004         0.00991             0               17        
           94          3800        3.307e-004         0.00983             0               18        
           95          3840        3.307e-004         0.00967             0               19        
           96          3880        3.307e-004         0.00963             0               20        
           97          3920        3.307e-004         0.00959             0               21        
           98          3960        3.307e-004         0.00946             0               22        
           99          4000        3.307e-004         0.00942             0               23        
           100         4040        3.307e-004         0.00938             0               24        
           101         4080        3.307e-004         0.00935             0               25        
           102         4120        3.307e-004         0.00932             0               26        
           103         4160        3.307e-004         0.00930             0               27        
           104         4200        3.307e-004         0.00927             0               28        
           105         4240        3.307e-004         0.00923             0               29        
           106         4280        3.307e-004         0.00922             0               30        
           107         4320        3.307e-004         0.00921             0               31        
           108         4360        3.307e-004         0.00919             0               32        
           109         4400        3.307e-004         0.00916             0               33        
           110         4440        3.307e-004         0.00914             0               34        
           111         4480        3.307e-004         0.00907             0               35        
           112         4520        2.682e-004         0.00895             0                0        
           113         4560        2.682e-004         0.00893             0                1        
           114         4600        2.682e-004         0.00873             0                2        
           115         4640        2.682e-004         0.00867             0                3        
           116         4680        2.682e-004         0.00861             0                4        
           117         4720        2.682e-004         0.00857             0                5        
           118         4760        2.682e-004         0.00847             0                6        
           119         4800        2.682e-004         0.00836             0                7        
           120         4840        2.682e-004         0.00817             0                8        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880        2.682e-004         0.00806             0                9        
           122         4920        2.682e-004         0.00776             0               10        
           123         4960        2.682e-004         0.00732             0               11        
           124         5000        2.682e-004         0.00690             0               12        
           125         5040        2.682e-004         0.00668             0               13        
           126         5080        6.441e-005         0.00612             0                0        
           127         5120        6.441e-005         0.00529             0                1        
           128         5160        6.441e-005         0.00487             0                2        
           129         5200        1.861e-005         0.00421             0                0        
           130         5240        1.861e-005         0.00322             0                1        
           131         5280        8.630e-006         0.00255             0                0        
           132         5320        8.630e-006         0.00189             0                1        
           133         5360        8.630e-006         0.00167             0                2        
           134         5400        3.487e-007         0.00127             0                0        
           135         5440        3.487e-007       9.357e-004            0                1        
           136         5480        3.487e-007       6.737e-004            0                2        
           137         5520        3.487e-007       5.823e-004            0                3        
           138         5560        1.614e-007       4.796e-004            0                4        
           139         5600        1.614e-007       3.910e-004            0                5        
           140         5640        1.614e-007       3.127e-004            0                6        
           141         5680        1.614e-007       2.499e-004            0                7        
           142         5720        1.614e-007       1.976e-004            0                8        
           143         5760        1.614e-007       1.647e-004            0                9        
           144         5800        1.614e-007       1.392e-004            0               10        
           145         5840        1.614e-007       1.090e-004            0               11        
           146         5880        1.614e-007       8.059e-005            0               12        
           147         5920        1.614e-007       5.839e-005            0               13        
           148         5960        1.614e-007       4.421e-005            0               14        
           149         6000        1.614e-007       3.217e-005            0               15        
           150         6040        1.614e-007       2.494e-005            0               16        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.999978, 0.999916]  (Exact: [1, 1])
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
            1            9           1.95143          0.57952          251.551             0        
            2           15           1.95143          0.93838          25.4545             1        
            3           26           1.95143          1.71729          5.66583             2        
            4           45           1.95143          3.02161          0.69920             3        
            5           75           1.95143          5.17863          0.00380             4        
            6           105          1.95143          4.46263             0                5        
            7           133          1.73066          3.90627             0                0        
            8           167          1.73066          3.42669             0                1        
            9           199          1.73066          3.13757             0                2        
           10           231          1.73066          2.93670             0                3        
           11           263          1.73066          2.70933             0                4        
           12           296          1.73066          2.51662             0                5        
           13           328          1.54409          2.34944             0                0        
           14           360          1.54409          2.19465             0                1        
           15           386          1.54409          2.08231             0                2        
           16           417          1.54409          1.98812             0                3        
           17           447          1.54409          1.92497             0                4        
           18           476          1.54409          1.86725             0                5        
           19           500          1.54409          1.81851             0                6        
           20           527          1.54409          1.78143             0                7        
           21           553          1.53309          1.73001             0                0        
           22           582          1.53309          1.68310             0                1        
           23           608          1.53309          1.65615             0                2        
           24           636          1.53036          1.62329             0                0        
           25           663          1.53036          1.60414             0                1        
           26           688          1.53036          1.58978             0                2        
           27           705          1.53036          1.58329             0                3        
           28           724          1.53036          1.57828             0                4        
           29           745          1.52878          1.57247             0                0        
           30           767          1.52878          1.56717             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           790          1.52878          1.56340             0                2        
           32           809          1.52878          1.55947             0                3        
           33           831          1.52878          1.55591             0                4        
           34           856          1.52878          1.55157             0                5        
           35           878          1.52878          1.54951             0                6        
           36           899          1.52878          1.54780             0                7        
           37           920          1.52878          1.54635             0                8        
           38           941          1.52878          1.54536             0                9        
           39           962          1.52878          1.54406             0               10        
           40           979          1.52878          1.54326             0               11        
           41          1005          1.52878          1.54158             0               12        
           42          1023          1.52878          1.54081             0               13        
           43          1043          1.52878          1.53982             0               14        
           44          1065          1.52878          1.53884             0               15        
           45          1089          1.52878          1.53779             0               16        
           46          1112          1.52828          1.53660             0                0        
           47          1128          1.52828          1.53587             0                1        
           48          1155          1.52828          1.53499             0                2        
           49          1173          1.52792          1.53431             0                0        
           50          1189          1.52792          1.53349             0                1        
           51          1205          1.52792          1.53307             0                2        
           52          1222          1.52792          1.53280             0                3        
           53          1236          1.52792          1.53248             0                4        
           54          1253          1.52792          1.53186             0                5        
           55          1269          1.52792          1.53153             0                6        
           56          1290          1.52792          1.53085             0                7        
           57          1313          1.52792          1.53025             0                8        
           58          1335          1.52792          1.52983             0                9        
           59          1358          1.52792          1.52948             0               10        
           60          1377          1.52792          1.52926             0               11        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1393          1.52792          1.52910             0               12        
           62          1416          1.52792          1.52892             0               13        
           63          1441          1.52792          1.52881             0               14        
           64          1459          1.52792          1.52875             0               15        
           65          1486          1.52792          1.52869             0               16        
           66          1505          1.52792          1.52865             0               17        
           67          1523          1.52792          1.52861             0               18        
           68          1539          1.52792          1.52857             0               19        
           69          1556          1.52792          1.52853             0               20        
           70          1575          1.52792          1.52847             0               21        
           71          1597          1.52792          1.52843             0               22        
           72          1617          1.52792          1.52839             0               23        
           73          1635          1.52792          1.52837             0               24        
           74          1651          1.52792          1.52835             0               25        
           75          1669          1.52792          1.52833             0               26        
           76          1691          1.52792          1.52828             0               27        
           77          1710          1.52792          1.52826             0               28        
           78          1730          1.52792          1.52825             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.893167, 0.449688]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.527923                 (Exact: 1.527864)
      g0(x):     -3.378E-005  (<= 0)
      g1(x):     -1.127E-002  (<= 0)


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
            1           80           1.92905          427.277             0                0        
            2           120          0.96302          119.032             0                0        
            3           160          0.96302          57.4436             0                1        
            4           200          0.08632          29.0762             0                0        
            5           240          0.08632          10.8808             0                1        
            6           280          0.08632          7.32508             0                2        
            7           320          0.08632          4.51722             0                3        
            8           360          0.08632          3.40018             0                4        
            9           400          0.03643          2.66741             0                0        
           10           440          0.03643          2.05469             0                1        
           11           480          0.03643          1.61237             0                2        
           12           520          0.03643          1.33012             0                3        
           13           560          0.03643          1.11255             0                4        
           14           600          0.03643          0.99881             0                5        
           15           640          0.03643          0.82436             0                6        
           16           680          0.03643          0.68916             0                7        
           17           720          0.01123          0.55581             0                0        
           18           760          0.01123          0.48043             0                1        
           19           800          0.01123          0.40314             0                2        
           20           840          0.01123          0.33285             0                3        
           21           880          0.01123          0.28491             0                4        
           22           920          0.01123          0.25296             0                5        
           23           960          0.01123          0.21333             0                6        
           24          1000          0.01123          0.17257             0                7        
           25          1040          0.01123          0.14679             0                8        
           26          1080          0.01123          0.12642             0                9        
           27          1120          0.01123          0.10574             0               10        
           28          1160          0.01123          0.09194             0               11        
           29          1200          0.01123          0.08194             0               12        
           30          1240          0.01123          0.07336             0               13        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.01123          0.06493             0               14        
           32          1320          0.01123          0.06180             0               15        
           33          1360          0.01123          0.05855             0               16        
           34          1400          0.01123          0.05528             0               17        
           35          1440          0.01123          0.05088             0               18        
           36          1480          0.01123          0.04922             0               19        
           37          1520          0.01123          0.04725             0               20        
           38          1560          0.01123          0.04486             0               21        
           39          1600          0.01123          0.04306             0               22        
           40          1640          0.01123          0.04095             0               23        
           41          1680          0.01123          0.03748             0               24        
           42          1720          0.01123          0.03544             0               25        
           43          1760          0.01123          0.03450             0               26        
           44          1800          0.01123          0.03221             0               27        
           45          1840          0.01123          0.03118             0               28        
           46          1880          0.01123          0.03032             0               29        
           47          1920          0.01123          0.02911             0               30        
           48          1960          0.01123          0.02842             0               31        
           49          2000          0.01123          0.02712             0               32        
           50          2040          0.01123          0.02649             0               33        
           51          2080          0.01123          0.02537             0               34        
           52          2120          0.00132          0.02445             0                0        
           53          2160          0.00132          0.02405             0                1        
           54          2200          0.00132          0.02289             0                2        
           55          2240          0.00132          0.02166             0                3        
           56          2280          0.00132          0.02048             0                4        
           57          2320          0.00132          0.01903             0                5        
           58          2360          0.00132          0.01814             0                6        
           59          2400          0.00132          0.01693             0                7        
           60          2440          0.00132          0.01607             0                8        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00132          0.01514             0                9        
           62          2520          0.00132          0.01451             0               10        
           63          2560          0.00132          0.01394             0               11        
           64          2600          0.00132          0.01347             0               12        
           65          2640          0.00132          0.01295             0               13        
           66          2680        1.722e-004         0.01254             0                0        
           67          2720        1.722e-004         0.01226             0                1        
           68          2760        1.722e-004         0.01194             0                2        
           69          2800        1.722e-004         0.01163             0                3        
           70          2840        1.722e-004         0.01153             0                4        
           71          2880        1.722e-004         0.01137             0                5        
           72          2920        1.722e-004         0.01119             0                6        
           73          2960        1.722e-004         0.01109             0                7        
           74          3000        1.722e-004         0.01093             0                8        
           75          3040        1.722e-004         0.01084             0                9        
           76          3080        1.722e-004         0.01072             0               10        
           77          3120        1.722e-004         0.01060             0               11        
           78          3160        1.722e-004         0.01035             0               12        
           79          3200        1.722e-004         0.01031             0               13        
           80          3240        1.722e-004         0.01011             0               14        
           81          3280        1.722e-004         0.00996             0               15        
           82          3320        1.722e-004         0.00971             0               16        
           83          3360        1.722e-004         0.00962             0               17        
           84          3400        1.722e-004         0.00957             0               18        
           85          3440        1.722e-004         0.00944             0               19        
           86          3480        1.722e-004         0.00925             0               20        
           87          3520        1.722e-004         0.00918             0               21        
           88          3560        1.722e-004         0.00907             0               22        
           89          3600        1.722e-004         0.00897             0               23        
           90          3640        1.722e-004         0.00863             0               24        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680        1.722e-004         0.00852             0               25        
           92          3720        1.722e-004         0.00836             0               26        
           93          3760        1.722e-004         0.00811             0               27        
           94          3800        1.722e-004         0.00760             0               28        
           95          3840        1.722e-004         0.00710             0               29        
           96          3880        1.722e-004         0.00675             0               30        
           97          3920        1.722e-004         0.00569             0               31        
           98          3960        1.722e-004         0.00509             0               32        
           99          4000        1.722e-004         0.00491             0               33        
           100         4040        1.722e-004         0.00459             0               34        
           101         4080        1.722e-004         0.00424             0               35        
           102         4120        1.522e-004         0.00362             0                0        
           103         4160        5.289e-005         0.00307             0                0        
           104         4200        5.289e-005         0.00269             0                1        
           105         4240        5.289e-005         0.00241             0                2        
           106         4280        5.289e-005         0.00214             0                3        
           107         4320        5.289e-005         0.00199             0                4        
           108         4360        5.289e-005         0.00170             0                5        
           109         4400        5.289e-005         0.00146             0                6        
           110         4440        5.289e-005         0.00133             0                7        
           111         4480        5.289e-005         0.00114             0                8        
           112         4520        5.289e-005         0.00104             0                9        
           113         4560        5.289e-005       9.750e-004            0               10        
           114         4600        5.289e-005       8.717e-004            0               11        
           115         4640        5.289e-005       7.694e-004            0               12        
           116         4680        5.289e-005       6.946e-004            0               13        
           117         4720        5.289e-005       6.185e-004            0               14        
           118         4760        5.289e-005       5.608e-004            0               15        
           119         4800        5.289e-005       5.000e-004            0               16        
           120         4840        5.289e-005       4.452e-004            0               17        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880        5.289e-005       4.015e-004            0               18        
           122         4920        2.907e-005       3.518e-004            0                0        
           123         4960        2.907e-005       3.290e-004            0                1        
           124         5000        2.907e-005       3.090e-004            0                2        
           125         5040        2.907e-005       2.868e-004            0                3        
           126         5080        2.907e-005       2.727e-004            0                4        
           127         5120        2.907e-005       2.455e-004            0                5        
           128         5160        2.907e-005       2.219e-004            0                6        
           129         5200        1.050e-005       1.901e-004            0                0        
           130         5240        1.050e-005       1.739e-004            0                1        
           131         5280        1.050e-005       1.637e-004            0                2        
           132         5320        1.050e-005       1.587e-004            0                3        
           133         5360        1.050e-005       1.560e-004            0                4        
           134         5400        5.137e-006       1.522e-004            0                0        
           135         5440        5.137e-006       1.517e-004            0                1        
           136         5480        5.137e-006       1.477e-004            0                2        
           137         5520        5.137e-006       1.441e-004            0                3        
           138         5560        5.137e-006       1.429e-004            0                4        
           139         5600        5.137e-006       1.414e-004            0                5        
           140         5640        5.137e-006       1.382e-004            0                6        
           141         5680        5.137e-006       1.339e-004            0                7        
           142         5720        2.158e-006       1.299e-004            0                0        
           143         5760        2.158e-006       1.255e-004            0                1        
           144         5800        2.158e-006       1.188e-004            0                2        
           145         5840        2.158e-006       1.142e-004            0                3        
           146         5880        2.158e-006       1.096e-004            0                4        
           147         5920        5.628e-007       1.044e-004            0                0        
           148         5960        5.628e-007       1.007e-004            0                1        
           149         6000        5.628e-007       8.825e-005            0                2        
           150         6040        5.628e-007       8.108e-005            0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.999298, 0.998571]  (Exact: [1, 1])
      Best f(x): 0.000001                 (Exact: 0)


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
            1            9           2.95562          0.53927          109.034             0        
            2           19           1.59135          1.11615          17.5624             0        
            3           39           1.59135          2.29746          2.31878             1        
            4           64           1.59135          3.81210          0.09449             2        
            5           93           1.59135          4.23123             0                3        
            6           128          1.58622          3.38830             0                0        
            7           161          1.58622          2.81328             0                1        
            8           190          1.58622          2.44669             0                2        
            9           217          1.54328          2.26467             0                0        
           10           246          1.54328          2.09484             0                1        
           11           279          1.54328          1.92426             0                2        
           12           311          1.54328          1.81976             0                3        
           13           341          1.54328          1.72670             0                4        
           14           368          1.54328          1.68214             0                5        
           15           399          1.54328          1.64428             0                6        
           16           425          1.54328          1.61777             0                7        
           17           452          1.54328          1.60073             0                8        
           18           485          1.54328          1.58549             0                9        
           19           512          1.53655          1.57825             0                0        
           20           534          1.53655          1.57178             0                1        
           21           560          1.53655          1.56653             0                2        
           22           584          1.53655          1.56399             0                3        
           23           609          1.53655          1.56056             0                4        
           24           639          1.53655          1.55650             0                5        
           25           663          1.53655          1.55323             0                6        
           26           686          1.53655          1.55116             0                7        
           27           710          1.53655          1.54904             0                8        
           28           729          1.53655          1.54761             0                9        
           29           752          1.53513          1.54559             0                0        
           30           774          1.53513          1.54374             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           800          1.53513          1.54223             0                2        
           32           827          1.53513          1.54094             0                3        
           33           855          1.53513          1.53984             0                4        
           34           876          1.53513          1.53925             0                5        
           35           900          1.53513          1.53888             0                6        
           36           921          1.53513          1.53857             0                7        
           37           944          1.53513          1.53826             0                8        
           38           965          1.53513          1.53797             0                9        
           39           985          1.53513          1.53769             0               10        
           40          1006          1.53513          1.53744             0               11        
           41          1030          1.53513          1.53718             0               12        
           42          1057          1.53513          1.53690             0               13        
           43          1075          1.53513          1.53677             0               14        
           44          1094          1.53513          1.53658             0               15        
           45          1115          1.53513          1.53649             0               16        
           46          1137          1.53513          1.53639             0               17        
           47          1158          1.53513          1.53632             0               18        
           48          1183          1.53513          1.53625             0               19        
           49          1203          1.53513          1.53616             0               20        
           50          1222          1.53513          1.53612             0               21        
           51          1245          1.53513          1.53604             0               22        
           52          1266          1.53513          1.53600             0               23        
           53          1287          1.53513          1.53596             0               24        
           54          1307          1.53513          1.53590             0               25        
           55          1329          1.53513          1.53584             0               26        
           56          1349          1.53513          1.53582             0               27        
           57          1372          1.53513          1.53577             0               28        
           58          1393          1.53513          1.53574             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.867652, 0.497080]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.535139                 (Exact: 1.527864)
      g0(x):     -9.049E-005  (<= 0)
      g1(x):     -1.265E-001  (<= 0)


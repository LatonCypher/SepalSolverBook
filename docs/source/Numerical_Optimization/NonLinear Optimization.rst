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
            1           80           1.91640          523.449             0                0        
            2           120          0.45797          82.3476             0                0        
            3           160          0.15286          24.7169             0                0        
            4           200          0.15286          11.9245             0                1        
            5           240          0.15286          6.41519             0                2        
            6           280          0.15286          3.90075             0                3        
            7           320          0.15286          2.63576             0                4        
            8           360          0.09222          1.87233             0                0        
            9           400          0.09222          1.35057             0                1        
           10           440          0.09222          1.02942             0                2        
           11           480          0.09222          0.81447             0                3        
           12           520          0.09222          0.66481             0                4        
           13           560          0.09222          0.58224             0                5        
           14           600          0.09222          0.52676             0                6        
           15           640          0.09222          0.48600             0                7        
           16           680          0.08669          0.43909             0                0        
           17           720          0.08669          0.38562             0                1        
           18           760          0.08669          0.32960             0                2        
           19           800          0.08669          0.27869             0                3        
           20           840          0.08669          0.25984             0                4        
           21           880          0.08669          0.23490             0                5        
           22           920          0.08669          0.20678             0                6        
           23           960          0.08669          0.18665             0                7        
           24          1000          0.08669          0.17346             0                8        
           25          1040          0.08669          0.16856             0                9        
           26          1080          0.08669          0.16392             0               10        
           27          1120          0.08669          0.15527             0               11        
           28          1160          0.08669          0.15006             0               12        
           29          1200          0.08669          0.14650             0               13        
           30          1240          0.08669          0.14076             0               14        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.08669          0.13492             0               15        
           32          1320          0.05215          0.12925             0                0        
           33          1360          0.05215          0.12497             0                1        
           34          1400          0.05215          0.12103             0                2        
           35          1440          0.05215          0.11623             0                3        
           36          1480          0.05215          0.11299             0                4        
           37          1520          0.05215          0.10945             0                5        
           38          1560          0.05215          0.10401             0                6        
           39          1600          0.05215          0.10088             0                7        
           40          1640          0.05215          0.09524             0                8        
           41          1680          0.05215          0.09203             0                9        
           42          1720          0.05215          0.08978             0               10        
           43          1760          0.05215          0.08882             0               11        
           44          1800          0.05215          0.08820             0               12        
           45          1840          0.05215          0.08708             0               13        
           46          1880          0.05215          0.08619             0               14        
           47          1920          0.05215          0.08485             0               15        
           48          1960          0.05215          0.08399             0               16        
           49          2000          0.05215          0.08326             0               17        
           50          2040          0.05215          0.08252             0               18        
           51          2080          0.05215          0.08200             0               19        
           52          2120          0.05215          0.08153             0               20        
           53          2160          0.05215          0.08132             0               21        
           54          2200          0.05215          0.08116             0               22        
           55          2240          0.05215          0.08067             0               23        
           56          2280          0.05215          0.08008             0               24        
           57          2320          0.05215          0.07938             0               25        
           58          2360          0.05215          0.07830             0               26        
           59          2400          0.05085          0.07681             0                0        
           60          2440          0.05085          0.07569             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.05085          0.07388             0                2        
           62          2520          0.05085          0.06996             0                3        
           63          2560          0.05033          0.06501             0                0        
           64          2600          0.05011          0.06125             0                0        
           65          2640          0.05011          0.05735             0                1        
           66          2680          0.05011          0.05556             0                2        
           67          2720          0.05011          0.05376             0                3        
           68          2760          0.05002          0.05264             0                0        
           69          2800          0.04977          0.05193             0                0        
           70          2840          0.04977          0.05147             0                1        
           71          2880          0.04963          0.05099             0                0        
           72          2920          0.04963          0.05072             0                1        
           73          2960          0.04963          0.05051             0                2        
           74          3000          0.04963          0.05032             0                3        
           75          3040          0.04963          0.05021             0                4        
           76          3080          0.04963          0.05010             0                5        
           77          3120          0.04963          0.05004             0                6        
           78          3160          0.04963          0.04996             0                7        
           79          3200          0.04963          0.04989             0                8        
           80          3240          0.04963          0.04983             0                9        
           81          3280          0.04963          0.04979             0               10        
           82          3320          0.04963          0.04975             0               11        
           83          3360          0.04952          0.04972             0                0        
           84          3400          0.04950          0.04970             0                0        
           85          3440          0.04950          0.04967             0                1        
           86          3480          0.04950          0.04965             0                2        
           87          3520          0.04947          0.04963             0                0        
           88          3560          0.04943          0.04961             0                0        
           89          3600          0.04943          0.04959             0                1        
           90          3640          0.04943          0.04956             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680          0.04943          0.04955             0                3        
           92          3720          0.04943          0.04954             0                4        
           93          3760          0.04943          0.04952             0                5        
           94          3800          0.04941          0.04950             0                0        
           95          3840          0.04940          0.04948             0                0        
           96          3880          0.04940          0.04947             0                1        
           97          3920          0.04940          0.04946             0                2        
           98          3960          0.04940          0.04945             0                3        
           99          4000          0.04939          0.04944             0                0        
           100         4040          0.04939          0.04944             0                1        
           101         4080          0.04936          0.04943             0                0        
           102         4120          0.04936          0.04943             0                1        
           103         4160          0.04936          0.04942             0                2        
           104         4200          0.04936          0.04941             0                3        
           105         4240          0.04936          0.04941             0                0        
           106         4280          0.04936          0.04940             0                1        
           107         4320          0.03559          0.04922             0                0        
           108         4360          0.03559          0.04921             0                1        
           109         4400          0.03559          0.04915             0                2        
           110         4440          0.03559          0.04910             0                3        
           111         4480          0.03559          0.04909             0                4        
           112         4520          0.03559          0.04909             0                5        
           113         4560          0.03559          0.04909             0                6        
           114         4600          0.03559          0.04904             0                7        
           115         4640          0.03559          0.04880             0                8        
           116         4680          0.03559          0.04874             0                9        
           117         4720          0.03559          0.04872             0               10        
           118         4760          0.03559          0.04872             0               11        
           119         4800          0.03559          0.04870             0               12        
           120         4840          0.03556          0.04844             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880          0.03556          0.04824             0                1        
           122         4920          0.03556          0.04816             0                2        
           123         4960          0.03556          0.04796             0                3        
           124         5000          0.03556          0.04750             0                4        
           125         5040          0.03556          0.04691             0                5        
           126         5080          0.03556          0.04641             0                6        
           127         5120          0.03556          0.04601             0                7        
           128         5160          0.03556          0.04502             0                8        
           129         5200          0.03556          0.04389             0                9        
           130         5240          0.03556          0.04258             0               10        
           131         5280          0.03556          0.04167             0               11        
           132         5320          0.03556          0.04074             0               12        
           133         5360          0.03360          0.03952             0                0        
           134         5400          0.03360          0.03872             0                1        
           135         5440          0.03360          0.03801             0                2        
           136         5480          0.03360          0.03741             0                3        
           137         5520          0.03360          0.03688             0                4        
           138         5560          0.03360          0.03662             0                5        
           139         5600          0.03360          0.03614             0                6        
           140         5640          0.03360          0.03572             0                7        
           141         5680          0.03360          0.03545             0                8        
           142         5720          0.03351          0.03509             0                0        
           143         5760          0.03351          0.03468             0                1        
           144         5800          0.03351          0.03427             0                2        
           145         5840          0.03351          0.03392             0                3        
           146         5880          0.03351          0.03373             0                4        
           147         5920          0.02852          0.03356             0                0        
           148         5960          0.02757          0.03345             0                0        
           149         6000          0.02757          0.03342             0                1        
           150         6040          0.02757          0.03339             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.838288, 0.698958]  (Exact: [1, 1])
      Best f(x): 0.027571                 (Exact: 0)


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
            1            6           3.01743          0.42187          198.297             0        
            2           17           3.01743          1.25174          14.7451             1        
            3           31           1.81230          2.00095          2.19324             0        
            4           51           1.81230          3.22417          0.32188             1        
            5           79           1.79648          5.04215        1.951e-004            0        
            6           107          1.79648          4.17221             0                1        
            7           138          1.79648          3.50959             0                2        
            8           167          1.79648          3.10108             0                3        
            9           198          1.56741          2.73706             0                0        
           10           224          1.56741          2.47467             0                1        
           11           249          1.56741          2.22215             0                2        
           12           276          1.56741          2.04073             0                3        
           13           311          1.53189          1.91440             0                0        
           14           342          1.53189          1.85034             0                1        
           15           369          1.53189          1.81024             0                2        
           16           398          1.53189          1.77784             0                3        
           17           430          1.53189          1.75342             0                4        
           18           454          1.53189          1.73332             0                5        
           19           483          1.53189          1.70682             0                6        
           20           510          1.53189          1.68762             0                7        
           21           534          1.53189          1.67104             0                8        
           22           556          1.53189          1.65967             0                9        
           23           585          1.53189          1.64315             0               10        
           24           612          1.53189          1.63116             0               11        
           25           639          1.53189          1.61961             0               12        
           26           661          1.53189          1.61025             0               13        
           27           687          1.53189          1.60108             0               14        
           28           703          1.53189          1.59702             0               15        
           29           728          1.53189          1.59220             0               16        
           30           752          1.53189          1.58641             0               17        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           774          1.53189          1.58237             0               18        
           32           796          1.53189          1.57946             0               19        
           33           816          1.53189          1.57624             0               20        
           34           838          1.53189          1.57288             0               21        
           35           861          1.53189          1.56905             0               22        
           36           881          1.53189          1.56668             0               23        
           37           905          1.53189          1.56482             0               24        
           38           928          1.53189          1.56198             0               25        
           39           950          1.53189          1.55847             0               26        
           40           969          1.53189          1.55637             0               27        
           41           988          1.53189          1.55433             0               28        
           42          1013          1.53189          1.55219             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.888257, 0.456014]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.531893                 (Exact: 1.527864)
      g0(x):     -3.051E-003  (<= 0)
      g1(x):     -2.764E-002  (<= 0)


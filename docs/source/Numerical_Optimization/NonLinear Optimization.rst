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
            1           80           0.38854          449.413             0                0        
            2           120          0.38854          93.2551             0                1        
            3           160          0.38854          33.7178             0                2        
            4           200          0.30448          10.9198             0                0        
            5           240          0.30448          5.15744             0                1        
            6           280          0.30448          3.14592             0                2        
            7           320          0.30448          2.09917             0                3        
            8           360          0.30448          1.47489             0                4        
            9           400          0.30448          1.12865             0                5        
           10           440          0.30448          0.94252             0                6        
           11           480          0.30448          0.80774             0                7        
           12           520          0.30184          0.67826             0                0        
           13           560          0.26436          0.58462             0                0        
           14           600          0.26436          0.51128             0                1        
           15           640          0.26436          0.45493             0                2        
           16           680          0.26436          0.41435             0                3        
           17           720          0.12692          0.36539             0                0        
           18           760          0.12692          0.34400             0                1        
           19           800          0.12692          0.32831             0                2        
           20           840          0.12692          0.31384             0                3        
           21           880          0.12692          0.29586             0                4        
           22           920          0.12692          0.28498             0                5        
           23           960          0.12692          0.27768             0                6        
           24          1000          0.12692          0.27316             0                7        
           25          1040          0.12692          0.26952             0                8        
           26          1080          0.12692          0.26726             0                9        
           27          1120          0.12692          0.26488             0               10        
           28          1160          0.12692          0.26342             0               11        
           29          1200          0.12692          0.26125             0               12        
           30          1240          0.12692          0.25820             0               13        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.12692          0.25632             0               14        
           32          1320          0.10978          0.25348             0                0        
           33          1360          0.10978          0.25129             0                1        
           34          1400          0.10978          0.24807             0                2        
           35          1440          0.10978          0.24518             0                3        
           36          1480          0.10978          0.24304             0                4        
           37          1520          0.10978          0.24113             0                5        
           38          1560          0.10978          0.23832             0                6        
           39          1600          0.10978          0.23708             0                7        
           40          1640          0.10978          0.23311             0                8        
           41          1680          0.10978          0.22902             0                9        
           42          1720          0.10978          0.22480             0               10        
           43          1760          0.10072          0.21959             0                0        
           44          1800          0.10072          0.21051             0                1        
           45          1840          0.10072          0.20095             0                2        
           46          1880          0.10072          0.18333             0                3        
           47          1920          0.10072          0.16909             0                4        
           48          1960          0.10072          0.14450             0                5        
           49          2000          0.09841          0.12277             0                0        
           50          2040          0.09841          0.11721             0                1        
           51          2080          0.09841          0.11415             0                2        
           52          2120          0.09841          0.11192             0                3        
           53          2160          0.09841          0.11014             0                4        
           54          2200          0.09841          0.10942             0                5        
           55          2240          0.09841          0.10812             0                6        
           56          2280          0.09809          0.10726             0                0        
           57          2320          0.05592          0.10525             0                0        
           58          2360          0.05592          0.10379             0                1        
           59          2400          0.05592          0.10273             0                2        
           60          2440          0.05592          0.10170             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.05592          0.10037             0                4        
           62          2520          0.05592          0.09950             0                5        
           63          2560          0.05592          0.09895             0                6        
           64          2600          0.05592          0.09813             0                7        
           65          2640          0.05592          0.09786             0                8        
           66          2680          0.05592          0.09766             0                9        
           67          2720          0.05592          0.09729             0               10        
           68          2760          0.05592          0.09701             0               11        
           69          2800          0.05592          0.09687             0               12        
           70          2840          0.05592          0.09628             0               13        
           71          2880          0.05592          0.09618             0               14        
           72          2920          0.05592          0.09611             0               15        
           73          2960          0.05592          0.09606             0               16        
           74          3000          0.05592          0.09600             0               17        
           75          3040          0.05592          0.09563             0               18        
           76          3080          0.05592          0.09544             0               19        
           77          3120          0.05592          0.09493             0               20        
           78          3160          0.04152          0.09367             0                0        
           79          3200          0.04152          0.09262             0                1        
           80          3240          0.03987          0.09132             0                0        
           81          3280          0.03448          0.09024             0                0        
           82          3320          0.03448          0.08944             0                1        
           83          3360          0.03448          0.08856             0                2        
           84          3400          0.03448          0.08719             0                3        
           85          3440          0.03448          0.08608             0                4        
           86          3480          0.03448          0.08540             0                5        
           87          3520          0.03448          0.08177             0                6        
           88          3560          0.03448          0.08037             0                7        
           89          3600          0.03448          0.07651             0                8        
           90          3640          0.03221          0.07407             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680          0.03221          0.06982             0                1        
           92          3720          0.03221          0.06526             0                2        
           93          3760          0.03221          0.06207             0                3        
           94          3800          0.02825          0.05711             0                0        
           95          3840          0.02825          0.05265             0                1        
           96          3880          0.02724          0.04885             0                0        
           97          3920          0.02454          0.04636             0                0        
           98          3960          0.02403          0.04199             0                0        
           99          4000          0.02403          0.03914             0                1        
           100         4040          0.02403          0.03689             0                2        
           101         4080          0.02403          0.03533             0                3        
           102         4120          0.02403          0.03399             0                4        
           103         4160          0.02251          0.03271             0                0        
           104         4200          0.02251          0.03110             0                1        
           105         4240          0.02251          0.03008             0                2        
           106         4280          0.02188          0.02900             0                0        
           107         4320          0.02063          0.02768             0                0        
           108         4360          0.02063          0.02662             0                1        
           109         4400          0.02063          0.02586             0                2        
           110         4440          0.02063          0.02525             0                3        
           111         4480          0.02063          0.02492             0                4        
           112         4520          0.01583          0.02460             0                0        
           113         4560          0.01583          0.02428             0                1        
           114         4600          0.01583          0.02384             0                2        
           115         4640          0.01583          0.02345             0                3        
           116         4680          0.01583          0.02315             0                4        
           117         4720          0.01583          0.02299             0                5        
           118         4760          0.01552          0.02266             0                0        
           119         4800          0.01552          0.02225             0                1        
           120         4840          0.01552          0.02202             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880          0.01552          0.02173             0                3        
           122         4920          0.01552          0.02158             0                4        
           123         4960          0.01552          0.02138             0                0        
           124         5000          0.01552          0.02122             0                1        
           125         5040          0.01552          0.02115             0                2        
           126         5080          0.01537          0.02097             0                0        
           127         5120          0.01537          0.02074             0                1        
           128         5160          0.01537          0.02039             0                2        
           129         5200          0.01464          0.02003             0                0        
           130         5240          0.01464          0.01967             0                1        
           131         5280          0.01464          0.01913             0                2        
           132         5320          0.01464          0.01831             0                3        
           133         5360          0.01464          0.01756             0                4        
           134         5400          0.01464          0.01676             0                5        
           135         5440          0.01464          0.01636             0                6        
           136         5480          0.01464          0.01603             0                7        
           137         5520          0.01360          0.01569             0                0        
           138         5560          0.01360          0.01550             0                1        
           139         5600          0.01360          0.01534             0                2        
           140         5640          0.01360          0.01522             0                3        
           141         5680          0.01360          0.01513             0                4        
           142         5720          0.01352          0.01505             0                0        
           143         5760          0.01352          0.01489             0                1        
           144         5800          0.01352          0.01480             0                2        
           145         5840          0.01352          0.01463             0                0        
           146         5880          0.01332          0.01446             0                0        
           147         5920          0.01332          0.01427             0                1        
           148         5960          0.01332          0.01412             0                2        
           149         6000          0.01010          0.01385             0                0        
           150         6040          0.01010          0.01372             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.899952, 0.808913]  (Exact: [1, 1])
      Best f(x): 0.010110                 (Exact: 0)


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
            1           10           2.74187          0.74151          136.477             0        
            2           22           2.74187          1.79382          17.5941             1        
            3           38           2.74187          3.01250          2.42995             2        
            4           71           2.74187          5.35197          0.03262             3        
            5           101          2.74187          5.09965             0                4        
            6           130          2.63848          4.50879             0                0        
            7           163          2.11061          4.08128             0                0        
            8           192          2.11061          3.78076             0                1        
            9           224          2.11061          3.45249             0                2        
           10           256          2.11061          3.19711             0                3        
           11           288          1.82870          2.93429             0                0        
           12           319          1.82870          2.73386             0                1        
           13           350          1.82870          2.61176             0                2        
           14           386          1.82604          2.46034             0                0        
           15           416          1.67313          2.35532             0                0        
           16           449          1.62805          2.22900             0                0        
           17           478          1.62805          2.14206             0                1        
           18           510          1.62805          2.03623             0                2        
           19           542          1.59562          1.91304             0                0        
           20           571          1.59562          1.84198             0                1        
           21           595          1.59562          1.80483             0                2        
           22           627          1.59562          1.76643             0                3        
           23           648          1.59562          1.74595             0                4        
           24           672          1.59562          1.71960             0                5        
           25           705          1.59562          1.69113             0                6        
           26           733          1.58625          1.67248             0                0        
           27           760          1.58625          1.66075             0                1        
           28           784          1.58625          1.64925             0                2        
           29           814          1.58086          1.64082             0                0        
           30           839          1.58086          1.63164             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           866          1.58086          1.62406             0                2        
           32           893          1.58086          1.61691             0                3        
           33           925          1.58086          1.60830             0                4        
           34           951          1.58086          1.60157             0                5        
           35           978          1.57497          1.59622             0                0        
           36          1002          1.57253          1.59313             0                0        
           37          1030          1.57253          1.59008             0                1        
           38          1052          1.57253          1.58793             0                2        
           39          1075          1.57253          1.58577             0                3        
           40          1099          1.57253          1.58312             0                4        
           41          1123          1.57253          1.58149             0                5        
           42          1154          1.57253          1.57962             0                6        
           43          1183          1.57253          1.57822             0                7        
           44          1203          1.57100          1.57749             0                0        
           45          1227          1.57100          1.57628             0                1        
           46          1258          1.57093          1.57534             0                0        
           47          1278          1.57093          1.57466             0                1        
           48          1301          1.57073          1.57414             0                0        
           49          1324          1.56918          1.57377             0                0        
           50          1347          1.56918          1.57342             0                1        
           51          1378          1.56918          1.57296             0                2        
           52          1400          1.56918          1.57250             0                3        
           53          1431          1.56918          1.57211             0                4        
           54          1458          1.56918          1.57174             0                5        
           55          1478          1.56918          1.57137             0                6        
           56          1507          1.56918          1.57100             0                7        
           57          1533          1.56895          1.57060             0                0        
           58          1564          1.56895          1.57031             0                1        
           59          1592          1.56895          1.57006             0                2        
           60          1620          1.56895          1.56991             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1643          1.56884          1.56975             0                0        
           62          1675          1.56884          1.56959             0                1        
           63          1700          1.56865          1.56945             0                0        
           64          1726          1.56865          1.56934             0                1        
           65          1751          1.56865          1.56925             0                2        
           66          1775          1.56865          1.56918             0                3        
           67          1798          1.56865          1.56914             0                4        
           68          1822          1.56865          1.56908             0                5        
           69          1842          1.56863          1.56903             0                0        
           70          1867          1.56863          1.56898             0                1        
           71          1890          1.56863          1.56895             0                2        
           72          1912          1.56863          1.56891             0                3        
           73          1938          1.56863          1.56887             0                4        
           74          1959          1.56862          1.56883             0                0        
           75          1983          1.56854          1.56881             0                0        
           76          2008          1.56846          1.56878             0                0        
           77          2021          1.56846          1.56877             0                1        
           78          2047          1.56846          1.56873             0                2        
           79          2070          1.56846          1.56871             0                3        
           80          2103          1.56845          1.56867             0                0        
           81          2130          1.56845          1.56865             0                1        
           82          2159          1.56845          1.56863             0                2        
           83          2185          1.56845          1.56862             0                3        
           84          2208          1.56845          1.56859             0                4        
           85          2236          1.56843          1.56857             0                0        
           86          2265          1.56836          1.56855             0                0        
           87          2297          1.56836          1.56853             0                1        
           88          2322          1.56836          1.56850             0                2        
           89          2351          1.56836          1.56848             0                3        
           90          2382          1.56836          1.56847             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2414          1.56836          1.56845             0                5        
           92          2443          1.56836          1.56843             0                6        
           93          2467          1.56836          1.56842             0                7        
           94          2492          1.56833          1.56841             0                0        
           95          2516          1.56833          1.56841             0                1        
           96          2541          1.56833          1.56840             0                2        
           97          2568          1.56832          1.56839             0                0        
           98          2594          1.56831          1.56839             0                0        
           99          2620          1.56827          1.56838             0                0        
           100         2641          1.56824          1.56837             0                0        
           101         2664          1.56824          1.56837             0                1        
           102         2692          1.56824          1.56836             0                2        
           103         2717          1.56824          1.56835             0                3        
           104         2749          1.56824          1.56833             0                4        
           105         2772          1.56823          1.56832             0                0        
           106         2806          1.56823          1.56831             0                1        
           107         2837          1.56823          1.56830             0                2        
           108         2868          1.56823          1.56829             0                3        
           109         2898          1.56823          1.56828             0                4        
           110         2924          1.56823          1.56826             0                5        
           111         2952          1.56823          1.56826             0                6        
           112         2986          1.56823          1.56825             0                7        
           113         3018          1.56823          1.56825             0                8        
           114         3047          1.56822          1.56824             0                0        
           115         3077          1.56822          1.56824             0                1        
           116         3107          1.56822          1.56823             0                2        
           117         3137          1.56822          1.56823             0                3        
           118         3170          1.56822          1.56823             0                4        
           119         3203          1.56822          1.56823             0                5        
           120         3240          1.56822          1.56823             0                6        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         3266          1.56822          1.56822             0                7        
           122         3295          1.56822          1.56822             0                8        
           123         3325          1.56822          1.56822             0                9        
           124         3352          1.56822          1.56822             0               10        
           125         3372          1.56822          1.56822             0               11        
           126         3399          1.55874          1.56810             0                0        
           127         3430          1.55874          1.56810             0                1        
           128         3461          1.55874          1.56810             0                2        
           129         3483          1.55874          1.56810             0                3        
           130         3507          1.55874          1.56810             0                4        
           131         3533          1.55874          1.56810             0                5        
           132         3563          1.55874          1.56810             0                6        
           133         3584          1.55874          1.56810             0                7        
           134         3613          1.55874          1.56810             0                8        
           135         3638          1.55874          1.56810             0                9        
           136         3666          1.55874          1.56810             0               10        
           137         3695          1.55874          1.56810             0               11        
           138         3724          1.55874          1.56810             0               12        
           139         3754          1.55874          1.56810             0               13        
           140         3785          1.55874          1.56805             0               14        
           141         3814          1.55874          1.56805             0               15        
           142         3842          1.55874          1.56805             0               16        
           143         3869          1.55874          1.56805             0               17        
           144         3899          1.55874          1.56805             0               18        
           145         3926          1.55874          1.56805             0               19        
           146         3954          1.55874          1.56805             0               20        
           147         3981          1.55874          1.56805             0               21        
           148         4008          1.55874          1.56805             0               22        
           149         4035          1.55874          1.56795             0               23        
           150         4064          1.55874          1.56795             0               24        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.843616, 0.529340]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.558745                 (Exact: 1.527864)
      g0(x):     -8.111E-003  (<= 0)
      g1(x):     -2.168E-001  (<= 0)


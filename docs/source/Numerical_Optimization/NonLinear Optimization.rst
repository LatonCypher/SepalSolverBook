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
            1           80           1.32279          551.413             0                0        
            2           120          0.56429          118.543             0                0        
            3           160          0.40462          55.8316             0                0        
            4           200          0.30408          26.2647             0                0        
            5           240          0.04740          12.9313             0                0        
            6           280          0.04740          7.48469             0                1        
            7           320          0.04740          4.30635             0                2        
            8           360          0.04740          2.31038             0                3        
            9           400          0.01845          1.50131             0                0        
           10           440          0.01845          0.92511             0                1        
           11           480          0.01845          0.81614             0                2        
           12           520          0.01845          0.59837             0                3        
           13           560          0.01377          0.45794             0                0        
           14           600          0.01377          0.31584             0                1        
           15           640          0.01377          0.23656             0                2        
           16           680          0.01377          0.18908             0                3        
           17           720          0.01377          0.15717             0                4        
           18           760          0.01377          0.13411             0                5        
           19           800          0.01377          0.11554             0                6        
           20           840          0.01377          0.10119             0                7        
           21           880          0.01377          0.09397             0                8        
           22           920          0.01377          0.08583             0                9        
           23           960          0.01377          0.07823             0               10        
           24          1000          0.01377          0.07196             0               11        
           25          1040          0.01377          0.06594             0               12        
           26          1080          0.01377          0.06033             0               13        
           27          1120          0.01377          0.05538             0               14        
           28          1160          0.01190          0.05227             0                0        
           29          1200          0.01190          0.04896             0                1        
           30          1240          0.01190          0.04754             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.01190          0.04600             0                3        
           32          1320          0.01190          0.04450             0                4        
           33          1360          0.01190          0.04263             0                5        
           34          1400          0.01190          0.04077             0                6        
           35          1440          0.01190          0.03843             0                7        
           36          1480          0.01190          0.03525             0                8        
           37          1520          0.01190          0.03366             0                9        
           38          1560          0.01190          0.03057             0               10        
           39          1600          0.01190          0.02776             0               11        
           40          1640          0.01190          0.02458             0               12        
           41          1680          0.01190          0.02228             0               13        
           42          1720          0.01190          0.02045             0               14        
           43          1760          0.01190          0.01893             0               15        
           44          1800          0.01190          0.01804             0               16        
           45          1840          0.01190          0.01715             0               17        
           46          1880          0.01190          0.01667             0               18        
           47          1920          0.01190          0.01634             0               19        
           48          1960          0.01190          0.01598             0               20        
           49          2000          0.01190          0.01563             0               21        
           50          2040          0.01190          0.01549             0               22        
           51          2080          0.01098          0.01525             0                0        
           52          2120          0.01098          0.01515             0                1        
           53          2160          0.01098          0.01496             0                2        
           54          2200          0.01098          0.01478             0                3        
           55          2240          0.01098          0.01464             0                4        
           56          2280          0.00696          0.01427             0                0        
           57          2320          0.00696          0.01407             0                1        
           58          2360          0.00696          0.01382             0                2        
           59          2400          0.00696          0.01366             0                3        
           60          2440          0.00696          0.01353             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00696          0.01339             0                5        
           62          2520          0.00696          0.01325             0                6        
           63          2560          0.00696          0.01315             0                7        
           64          2600          0.00696          0.01311             0                8        
           65          2640          0.00696          0.01300             0                9        
           66          2680          0.00696          0.01293             0               10        
           67          2720          0.00696          0.01284             0               11        
           68          2760          0.00696          0.01275             0               12        
           69          2800          0.00696          0.01264             0               13        
           70          2840          0.00696          0.01238             0               14        
           71          2880          0.00696          0.01218             0               15        
           72          2920          0.00696          0.01196             0               16        
           73          2960          0.00696          0.01175             0               17        
           74          3000          0.00696          0.01157             0               18        
           75          3040          0.00696          0.01140             0               19        
           76          3080          0.00696          0.01120             0               20        
           77          3120          0.00696          0.01102             0               21        
           78          3160          0.00696          0.01092             0               22        
           79          3200          0.00696          0.01082             0               23        
           80          3240          0.00696          0.01072             0               24        
           81          3280          0.00696          0.01062             0               25        
           82          3320          0.00696          0.01055             0               26        
           83          3360          0.00696          0.01044             0               27        
           84          3400          0.00696          0.01037             0               28        
           85          3440          0.00696          0.01028             0               29        
           86          3480          0.00696          0.01022             0               30        
           87          3520          0.00696          0.01006             0               31        
           88          3560          0.00696          0.00996             0               32        
           89          3600          0.00696          0.00983             0               33        
           90          3640          0.00696          0.00973             0               34        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680          0.00696          0.00964             0               35        
           92          3720          0.00696          0.00958             0               36        
           93          3760          0.00696          0.00952             0               37        
           94          3800          0.00696          0.00947             0               38        
           95          3840          0.00696          0.00940             0               39        
           96          3880          0.00696          0.00934             0               40        
           97          3920          0.00686          0.00922             0                0        
           98          3960          0.00686          0.00917             0                1        
           99          4000          0.00686          0.00907             0                2        
           100         4040          0.00686          0.00898             0                3        
           101         4080          0.00686          0.00888             0                4        
           102         4120          0.00686          0.00875             0                5        
           103         4160          0.00686          0.00868             0                6        
           104         4200          0.00686          0.00863             0                7        
           105         4240          0.00670          0.00854             0                0        
           106         4280          0.00670          0.00848             0                1        
           107         4320          0.00670          0.00844             0                2        
           108         4360          0.00667          0.00839             0                0        
           109         4400          0.00636          0.00831             0                0        
           110         4440          0.00636          0.00817             0                1        
           111         4480          0.00636          0.00807             0                2        
           112         4520          0.00636          0.00802             0                3        
           113         4560          0.00636          0.00783             0                4        
           114         4600          0.00636          0.00757             0                5        
           115         4640          0.00636          0.00733             0                6        
           116         4680          0.00636          0.00718             0                7        
           117         4720          0.00547          0.00697             0                0        
           118         4760          0.00547          0.00684             0                1        
           119         4800          0.00547          0.00676             0                2        
           120         4840          0.00547          0.00668             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880          0.00547          0.00660             0                4        
           122         4920          0.00547          0.00650             0                5        
           123         4960          0.00547          0.00646             0                6        
           124         5000          0.00547          0.00641             0                7        
           125         5040          0.00547          0.00638             0                8        
           126         5080          0.00547          0.00636             0                9        
           127         5120          0.00547          0.00633             0               10        
           128         5160          0.00547          0.00631             0               11        
           129         5200          0.00547          0.00630             0               12        
           130         5240          0.00547          0.00628             0               13        
           131         5280          0.00547          0.00627             0               14        
           132         5320          0.00500          0.00623             0                0        
           133         5360          0.00479          0.00618             0                0        
           134         5400          0.00479          0.00614             0                1        
           135         5440          0.00479          0.00611             0                2        
           136         5480          0.00388          0.00603             0                0        
           137         5520          0.00388          0.00598             0                1        
           138         5560          0.00388          0.00595             0                2        
           139         5600          0.00388          0.00592             0                3        
           140         5640          0.00388          0.00585             0                4        
           141         5680          0.00388          0.00580             0                5        
           142         5720          0.00388          0.00577             0                6        
           143         5760          0.00296          0.00562             0                0        
           144         5800          0.00296          0.00555             0                1        
           145         5840          0.00296          0.00547             0                2        
           146         5880          0.00296          0.00542             0                3        
           147         5920          0.00296          0.00532             0                4        
           148         5960          0.00296          0.00527             0                5        
           149         6000          0.00296          0.00522             0                6        
           150         6040          0.00296          0.00516             0                7        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.945583, 0.894219]  (Exact: [1, 1])
      Best f(x): 0.002962                 (Exact: 0)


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
            1           11           4.53564          0.95443          138.475             0        
            2           23           2.50979          1.79666          9.85652             0        
            3           43           2.35488          3.28170          1.64270             0        
            4           66           1.99221          4.83813          0.01609             0        
            5           98           1.99221          5.02683             0                1        
            6           132          1.99221          4.01249             0                2        
            7           160          1.98953          3.36710             0                0        
            8           192          1.96135          2.89408             0                0        
            9           219          1.96135          2.57708             0                1        
           10           245          1.85551          2.37759             0                0        
           11           276          1.85551          2.22683             0                1        
           12           308          1.85551          2.16692             0                2        
           13           340          1.82478          2.09366             0                0        
           14           373          1.75545          2.03284             0                0        
           15           401          1.74464          1.99504             0                0        
           16           435          1.73715          1.94691             0                0        
           17           468          1.66819          1.89655             0                0        
           18           495          1.66819          1.86971             0                1        
           19           521          1.66819          1.83396             0                2        
           20           551          1.66819          1.80355             0                3        
           21           582          1.65732          1.77344             0                0        
           22           612          1.65732          1.75623             0                1        
           23           643          1.65732          1.74396             0                2        
           24           672          1.65429          1.73223             0                0        
           25           702          1.63032          1.72079             0                0        
           26           731          1.63032          1.71046             0                1        
           27           763          1.63032          1.70215             0                2        
           28           791          1.63032          1.69094             0                3        
           29           814          1.63032          1.68233             0                4        
           30           839          1.63032          1.67447             0                5        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           866          1.63032          1.66648             0                6        
           32           899          1.62723          1.65721             0                0        
           33           925          1.62481          1.65167             0                0        
           34           948          1.62481          1.64738             0                1        
           35           976          1.62481          1.64329             0                2        
           36          1001          1.61409          1.63829             0                0        
           37          1025          1.61409          1.63425             0                1        
           38          1052          1.61409          1.63072             0                2        
           39          1079          1.61336          1.62850             0                0        
           40          1109          1.61002          1.62562             0                0        
           41          1140          1.61002          1.62305             0                1        
           42          1167          1.61002          1.62111             0                2        
           43          1199          1.60972          1.61818             0                0        
           44          1224          1.60972          1.61648             0                1        
           45          1250          1.60972          1.61527             0                2        
           46          1278          1.60972          1.61435             0                3        
           47          1305          1.60972          1.61365             0                4        
           48          1328          1.60972          1.61311             0                5        
           49          1354          1.60972          1.61243             0                6        
           50          1378          1.60972          1.61206             0                7        
           51          1404          1.60879          1.61171             0                0        
           52          1430          1.60879          1.61144             0                1        
           53          1456          1.60879          1.61119             0                2        
           54          1480          1.60879          1.61086             0                3        
           55          1506          1.60879          1.61052             0                4        
           56          1528          1.60879          1.61029             0                5        
           57          1547          1.60879          1.61017             0                6        
           58          1577          1.60879          1.60998             0                7        
           59          1603          1.60879          1.60987             0                8        
           60          1627          1.60879          1.60978             0                9        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1652          1.60879          1.60970             0               10        
           62          1676          1.60879          1.60963             0               11        
           63          1705          1.60879          1.60957             0               12        
           64          1731          1.60879          1.60948             0               13        
           65          1757          1.60879          1.60941             0               14        
           66          1782          1.60879          1.60935             0               15        
           67          1805          1.60879          1.60930             0               16        
           68          1827          1.60879          1.60925             0               17        
           69          1856          1.60879          1.60920             0               18        
           70          1880          1.60879          1.60917             0               19        
           71          1908          1.60879          1.60913             0               20        
           72          1932          1.60879          1.60911             0               21        
           73          1957          1.60879          1.60909             0               22        
           74          1981          1.60879          1.60907             0               23        
           75          2009          1.60879          1.60905             0               24        
           76          2034          1.60879          1.60903             0               25        
           77          2063          1.60879          1.60902             0               26        
           78          2088          1.60879          1.60900             0               27        
           79          2114          1.60879          1.60898             0               28        
           80          2145          1.60879          1.60896             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.793564, 0.608451]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.608798                 (Exact: 1.527864)
      g0(x):     -4.277E-005  (<= 0)
      g1(x):     -4.469E-001  (<= 0)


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
            1           80           0.04030          447.757             0                0        
            2           120          0.04030          91.3244             0                1        
            3           160          0.04030          33.3952             0                2        
            4           200          0.04030          14.6106             0                3        
            5           240          0.04030          6.23646             0                4        
            6           280          0.04030          3.02984             0                5        
            7           320          0.04030          1.90995             0                6        
            8           360          0.04030          1.22001             0                7        
            9           400          0.04030          0.77690             0                8        
           10           440          0.04030          0.58124             0                9        
           11           480          0.04030          0.37685             0               10        
           12           520          0.04030          0.26022             0               11        
           13           560          0.04030          0.20397             0               12        
           14           600          0.04030          0.18331             0               13        
           15           640          0.04030          0.15614             0               14        
           16           680          0.04030          0.13189             0               15        
           17           720          0.04030          0.11253             0               16        
           18           760          0.04030          0.09712             0               17        
           19           800          0.04030          0.09256             0               18        
           20           840          0.04030          0.08750             0               19        
           21           880          0.04030          0.08458             0               20        
           22           920          0.00959          0.08253             0                0        
           23           960          0.00959          0.08126             0                1        
           24          1000          0.00959          0.08044             0                2        
           25          1040          0.00959          0.07984             0                3        
           26          1080          0.00959          0.07961             0                4        
           27          1120          0.00959          0.07930             0                5        
           28          1160          0.00959          0.07882             0                6        
           29          1200          0.00959          0.07829             0                7        
           30          1240          0.00959          0.07798             0                8        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.00959          0.07689             0                9        
           32          1320          0.00959          0.07567             0               10        
           33          1360          0.00959          0.07422             0               11        
           34          1400          0.00959          0.07322             0               12        
           35          1440          0.00959          0.07282             0               13        
           36          1480          0.00959          0.07185             0               14        
           37          1520          0.00959          0.07054             0               15        
           38          1560          0.00959          0.06950             0               16        
           39          1600          0.00959          0.06835             0               17        
           40          1640          0.00959          0.06720             0               18        
           41          1680          0.00959          0.06531             0               19        
           42          1720          0.00959          0.06298             0               20        
           43          1760          0.00959          0.05973             0               21        
           44          1800          0.00959          0.05675             0               22        
           45          1840          0.00959          0.05414             0               23        
           46          1880          0.00959          0.05219             0               24        
           47          1920          0.00959          0.05103             0               25        
           48          1960          0.00959          0.04976             0               26        
           49          2000          0.00959          0.04876             0               27        
           50          2040          0.00959          0.04795             0               28        
           51          2080          0.00959          0.04758             0               29        
           52          2120          0.00959          0.04685             0               30        
           53          2160          0.00959          0.04567             0               31        
           54          2200          0.00959          0.04529             0               32        
           55          2240          0.00227          0.04435             0                0        
           56          2280          0.00227          0.04375             0                1        
           57          2320          0.00227          0.04358             0                2        
           58          2360          0.00227          0.04211             0                3        
           59          2400          0.00227          0.04139             0                4        
           60          2440          0.00227          0.04094             0                5        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00227          0.03966             0                6        
           62          2520        6.527e-004         0.03797             0                0        
           63          2560        6.527e-004         0.03615             0                1        
           64          2600        6.527e-004         0.03409             0                2        
           65          2640        6.527e-004         0.03219             0                3        
           66          2680        2.419e-004         0.03021             0                0        
           67          2720        2.419e-004         0.02762             0                1        
           68          2760        2.419e-004         0.02423             0                2        
           69          2800        2.419e-004         0.02043             0                3        
           70          2840        2.419e-004         0.01679             0                4        
           71          2880        2.419e-004         0.01482             0                5        
           72          2920        2.419e-004         0.01294             0                6        
           73          2960        2.419e-004         0.01103             0                7        
           74          3000        2.419e-004         0.00845             0                8        
           75          3040        2.419e-004         0.00704             0                9        
           76          3080        2.419e-004         0.00559             0               10        
           77          3120        2.419e-004         0.00449             0               11        
           78          3160        2.419e-004         0.00392             0               12        
           79          3200        2.385e-004         0.00329             0                0        
           80          3240        6.965e-005         0.00268             0                0        
           81          3280        6.965e-005         0.00236             0                1        
           82          3320        6.965e-005         0.00191             0                2        
           83          3360        6.965e-005         0.00152             0                3        
           84          3400        6.965e-005         0.00125             0                4        
           85          3440        6.965e-005         0.00106             0                5        
           86          3480        6.965e-005       9.214e-004            0                6        
           87          3520        6.965e-005       8.420e-004            0                7        
           88          3560        6.965e-005       7.650e-004            0                8        
           89          3600        6.965e-005       7.391e-004            0                9        
           90          3640        6.965e-005       7.247e-004            0               10        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680        6.965e-005       6.962e-004            0               11        
           92          3720        6.965e-005       6.853e-004            0               12        
           93          3760        6.965e-005       6.771e-004            0               13        
           94          3800        6.965e-005       6.686e-004            0               14        
           95          3840        6.965e-005       6.574e-004            0               15        
           96          3880        6.965e-005       6.437e-004            0               16        
           97          3920        6.965e-005       6.315e-004            0               17        
           98          3960        6.965e-005       6.216e-004            0               18        
           99          4000        6.965e-005       6.138e-004            0               19        
           100         4040        6.965e-005       5.856e-004            0               20        
           101         4080        6.965e-005       5.750e-004            0               21        
           102         4120        5.286e-005       5.518e-004            0                0        
           103         4160        5.286e-005       5.302e-004            0                1        
           104         4200        5.286e-005       5.195e-004            0                2        
           105         4240        5.286e-005       5.114e-004            0                3        
           106         4280        5.286e-005       4.941e-004            0                4        
           107         4320        5.286e-005       4.822e-004            0                5        
           108         4360        5.286e-005       4.650e-004            0                6        
           109         4400        5.286e-005       4.508e-004            0                7        
           110         4440        5.286e-005       4.403e-004            0                8        
           111         4480        5.286e-005       4.349e-004            0                9        
           112         4520        5.286e-005       4.245e-004            0               10        
           113         4560        5.286e-005       4.102e-004            0               11        
           114         4600        5.286e-005       3.987e-004            0               12        
           115         4640        5.286e-005       3.833e-004            0               13        
           116         4680        5.286e-005       3.627e-004            0               14        
           117         4720        5.286e-005       3.553e-004            0               15        
           118         4760        5.286e-005       3.338e-004            0               16        
           119         4800        4.366e-005       3.065e-004            0                0        
           120         4840        4.366e-005       2.946e-004            0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880        4.366e-005       2.818e-004            0                2        
           122         4920        4.366e-005       2.656e-004            0                3        
           123         4960        4.366e-005       2.492e-004            0                4        
           124         5000        4.366e-005       2.382e-004            0                5        
           125         5040        4.366e-005       2.289e-004            0                6        
           126         5080        4.366e-005       2.236e-004            0                7        
           127         5120        4.366e-005       2.182e-004            0                8        
           128         5160        4.366e-005       2.040e-004            0                9        
           129         5200        4.366e-005       2.000e-004            0               10        
           130         5240        4.366e-005       1.897e-004            0               11        
           131         5280        4.366e-005       1.764e-004            0               12        
           132         5320        4.366e-005       1.644e-004            0               13        
           133         5360        4.366e-005       1.593e-004            0               14        
           134         5400        3.940e-005       1.476e-004            0                0        
           135         5440        3.940e-005       1.279e-004            0                1        
           136         5480        3.940e-005       1.097e-004            0                2        
           137         5520        3.940e-005       9.305e-005            0                3        
           138         5560        3.940e-005       8.179e-005            0                4        
           139         5600        3.940e-005       7.713e-005            0                5        
           140         5640        3.940e-005       7.468e-005            0                6        
           141         5680        3.940e-005       7.274e-005            0                7        
           142         5720        3.940e-005       7.075e-005            0                8        
           143         5760        3.366e-005       6.872e-005            0                0        
           144         5800        3.366e-005       6.735e-005            0                1        
           145         5840        3.366e-005       6.580e-005            0                2        
           146         5880        3.366e-005       6.392e-005            0                3        
           147         5920        3.366e-005       6.088e-005            0                4        
           148         5960        3.366e-005       5.855e-005            0                5        
           149         6000        3.366e-005       5.423e-005            0                6        
           150         6040        3.366e-005       4.918e-005            0                7        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.994198, 0.988436]  (Exact: [1, 1])
      Best f(x): 0.000034                 (Exact: 0)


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
            1           11           2.16152          0.85617          160.205             0        
            2           19           2.16152          1.53182          18.5616             1        
            3           39           2.16152          2.80441          1.88413             2        
            4           64           2.03725          4.39929          0.04538             0        
            5           95           2.00195          4.72463             0                0        
            6           128          2.00195          3.76272             0                1        
            7           159          1.63540          3.24368             0                0        
            8           190          1.63540          2.86032             0                1        
            9           221          1.63540          2.60696             0                2        
           10           252          1.63540          2.43244             0                3        
           11           283          1.63540          2.26537             0                4        
           12           318          1.63540          2.08973             0                5        
           13           348          1.62983          1.99861             0                0        
           14           374          1.62983          1.94189             0                1        
           15           402          1.62983          1.90182             0                2        
           16           433          1.59426          1.85792             0                0        
           17           458          1.59426          1.82137             0                1        
           18           485          1.59426          1.79163             0                2        
           19           513          1.59426          1.76452             0                3        
           20           543          1.56292          1.72996             0                0        
           21           567          1.56292          1.70736             0                1        
           22           598          1.56292          1.67986             0                2        
           23           624          1.55685          1.65919             0                0        
           24           655          1.55685          1.64017             0                1        
           25           683          1.55685          1.62727             0                2        
           26           712          1.54695          1.61547             0                0        
           27           734          1.54659          1.60631             0                0        
           28           761          1.54659          1.59764             0                1        
           29           786          1.54659          1.59048             0                2        
           30           807          1.54659          1.58320             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           824          1.54659          1.57867             0                4        
           32           850          1.54659          1.57502             0                5        
           33           878          1.53296          1.57153             0                0        
           34           904          1.53296          1.56760             0                1        
           35           928          1.53296          1.56487             0                2        
           36           952          1.53296          1.56307             0                3        
           37           974          1.53296          1.56179             0                4        
           38           996          1.53296          1.56010             0                5        
           39          1015          1.53296          1.55853             0                6        
           40          1041          1.53296          1.55764             0                7        
           41          1069          1.53296          1.55609             0                8        
           42          1089          1.53296          1.55504             0                9        
           43          1104          1.53296          1.55413             0               10        
           44          1128          1.53296          1.55300             0               11        
           45          1143          1.53296          1.55204             0               12        
           46          1165          1.53296          1.55088             0               13        
           47          1186          1.53296          1.54933             0               14        
           48          1209          1.53296          1.54767             0               15        
           49          1230          1.53296          1.54645             0               16        
           50          1256          1.53296          1.54544             0               17        
           51          1283          1.53296          1.54436             0               18        
           52          1305          1.53296          1.54357             0               19        
           53          1326          1.53296          1.54291             0               20        
           54          1349          1.53296          1.54219             0               21        
           55          1374          1.53296          1.54146             0               22        
           56          1392          1.53296          1.54112             0               23        
           57          1419          1.53296          1.54074             0               24        
           58          1439          1.53296          1.54028             0               25        
           59          1464          1.53296          1.54001             0               26        
           60          1489          1.53296          1.53957             0               27        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1516          1.53296          1.53917             0               28        
           62          1538          1.53296          1.53872             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.874346, 0.484373]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.532968                 (Exact: 1.527864)
      g0(x):     -9.021E-004  (<= 0)
      g1(x):     -9.489E-002  (<= 0)


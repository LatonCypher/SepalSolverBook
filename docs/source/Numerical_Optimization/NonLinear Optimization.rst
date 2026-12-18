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
            1           80           2.40649          398.241             0                0        
            2           120          0.30285          72.3886             0                0        
            3           160          0.30285          29.3344             0                1        
            4           200          0.02194          14.0272             0                0        
            5           240          0.02194          6.75736             0                1        
            6           280          0.02194          4.07134             0                2        
            7           320          0.02194          2.54308             0                3        
            8           360          0.02194          1.69553             0                4        
            9           400          0.02194          1.19790             0                5        
           10           440          0.02194          0.83100             0                6        
           11           480          0.02194          0.60846             0                7        
           12           520          0.02194          0.49394             0                8        
           13           560          0.02194          0.39680             0                9        
           14           600          0.02194          0.31487             0               10        
           15           640          0.02194          0.25745             0               11        
           16           680          0.01709          0.22804             0                0        
           17           720          0.01709          0.17809             0                1        
           18           760          0.01602          0.14900             0                0        
           19           800          0.01109          0.12857             0                0        
           20           840          0.01109          0.09436             0                1        
           21           880          0.01109          0.07579             0                2        
           22           920          0.01109          0.05699             0                3        
           23           960          0.01109          0.04570             0                4        
           24          1000          0.01109          0.03866             0                5        
           25          1040          0.01109          0.03493             0                6        
           26          1080          0.01109          0.03054             0                7        
           27          1120          0.01109          0.02666             0                8        
           28          1160          0.00610          0.02382             0                0        
           29          1200          0.00610          0.02119             0                1        
           30          1240          0.00610          0.01973             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.00610          0.01880             0                3        
           32          1320          0.00610          0.01819             0                4        
           33          1360          0.00610          0.01687             0                5        
           34          1400          0.00610          0.01620             0                6        
           35          1440          0.00610          0.01540             0                7        
           36          1480          0.00610          0.01499             0                8        
           37          1520          0.00610          0.01466             0                9        
           38          1560          0.00610          0.01427             0               10        
           39          1600          0.00610          0.01405             0               11        
           40          1640          0.00610          0.01379             0               12        
           41          1680          0.00610          0.01353             0               13        
           42          1720          0.00610          0.01342             0               14        
           43          1760          0.00610          0.01330             0               15        
           44          1800          0.00610          0.01319             0               16        
           45          1840          0.00328          0.01302             0                0        
           46          1880          0.00328          0.01299             0                1        
           47          1920          0.00328          0.01296             0                2        
           48          1960          0.00328          0.01292             0                3        
           49          2000          0.00328          0.01291             0                4        
           50          2040          0.00328          0.01289             0                5        
           51          2080          0.00328          0.01288             0                6        
           52          2120          0.00328          0.01286             0                7        
           53          2160          0.00328          0.01282             0                8        
           54          2200          0.00328          0.01281             0                9        
           55          2240          0.00328          0.01279             0               10        
           56          2280          0.00328          0.01274             0               11        
           57          2320        7.563e-004         0.01249             0                0        
           58          2360        7.563e-004         0.01231             0                1        
           59          2400        7.563e-004         0.01227             0                2        
           60          2440        7.563e-004         0.01223             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480        7.563e-004         0.01209             0                4        
           62          2520        7.563e-004         0.01198             0                5        
           63          2560        7.563e-004         0.01192             0                6        
           64          2600        7.563e-004         0.01169             0                7        
           65          2640        3.937e-004         0.01136             0                0        
           66          2680        1.726e-004         0.01114             0                0        
           67          2720        1.726e-004         0.01093             0                1        
           68          2760        1.726e-004         0.01069             0                2        
           69          2800        1.726e-004         0.01052             0                3        
           70          2840        1.726e-004         0.01005             0                4        
           71          2880        1.726e-004         0.00982             0                5        
           72          2920        1.726e-004         0.00945             0                6        
           73          2960        1.726e-004         0.00905             0                7        
           74          3000        1.726e-004         0.00858             0                8        
           75          3040        1.726e-004         0.00813             0                9        
           76          3080        1.726e-004         0.00767             0               10        
           77          3120        1.726e-004         0.00743             0               11        
           78          3160        1.726e-004         0.00718             0               12        
           79          3200        1.726e-004         0.00693             0               13        
           80          3240        1.726e-004         0.00677             0               14        
           81          3280        1.726e-004         0.00636             0               15        
           82          3320        1.726e-004         0.00616             0               16        
           83          3360        1.726e-004         0.00599             0               17        
           84          3400        1.726e-004         0.00583             0               18        
           85          3440        1.726e-004         0.00565             0               19        
           86          3480        1.726e-004         0.00549             0               20        
           87          3520        1.726e-004         0.00541             0               21        
           88          3560        1.726e-004         0.00514             0               22        
           89          3600        1.726e-004         0.00511             0               23        
           90          3640        1.726e-004         0.00505             0               24        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680        1.726e-004         0.00490             0               25        
           92          3720        1.726e-004         0.00486             0               26        
           93          3760        1.593e-004         0.00470             0                0        
           94          3800        1.593e-004         0.00466             0                1        
           95          3840        1.593e-004         0.00450             0                2        
           96          3880        3.186e-005         0.00421             0                0        
           97          3920        3.186e-005         0.00384             0                1        
           98          3960        3.186e-005         0.00366             0                2        
           99          4000        3.186e-005         0.00351             0                3        
           100         4040        3.186e-005         0.00307             0                4        
           101         4080        3.186e-005         0.00273             0                5        
           102         4120        3.186e-005         0.00217             0                6        
           103         4160        3.186e-005         0.00180             0                7        
           104         4200        3.186e-005         0.00163             0                8        
           105         4240        3.186e-005         0.00107             0                9        
           106         4280        3.186e-005       7.007e-004            0               10        
           107         4320        3.186e-005       5.696e-004            0               11        
           108         4360        3.186e-005       4.632e-004            0               12        
           109         4400        3.186e-005       3.556e-004            0               13        
           110         4440        3.186e-005       3.113e-004            0               14        
           111         4480        3.186e-005       2.693e-004            0               15        
           112         4520        3.186e-005       2.231e-004            0               16        
           113         4560        3.186e-005       1.861e-004            0               17        
           114         4600        3.139e-005       1.553e-004            0               18        
           115         4640        3.139e-005       1.425e-004            0               19        
           116         4680        3.139e-005       1.233e-004            0               20        
           117         4720        3.139e-005       9.729e-005            0               21        
           118         4760        3.139e-005       9.063e-005            0               22        
           119         4800        3.139e-005       7.963e-005            0               23        
           120         4840        1.825e-005       7.298e-005            0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880        1.825e-005       6.744e-005            0                1        
           122         4920        1.825e-005       6.608e-005            0                2        
           123         4960        1.825e-005       6.106e-005            0                3        
           124         5000        7.205e-006       5.583e-005            0                0        
           125         5040        7.205e-006       4.999e-005            0                1        
           126         5080        7.205e-006       4.391e-005            0                2        
           127         5120        7.205e-006       3.915e-005            0                3        
           128         5160        7.205e-006       3.596e-005            0                4        
           129         5200        7.205e-006       3.277e-005            0                5        
           130         5240        7.205e-006       3.136e-005            0                6        
           131         5280        7.205e-006       3.033e-005            0                7        
           132         5320        7.205e-006       2.960e-005            0                8        
           133         5360        7.205e-006       2.931e-005            0                9        
           134         5400        7.205e-006       2.880e-005            0               10        
           135         5440        7.205e-006       2.862e-005            0               11        
           136         5480        7.205e-006       2.849e-005            0               12        
           137         5520        7.205e-006       2.830e-005            0               13        
           138         5560        7.205e-006       2.816e-005            0               14        
           139         5600        7.205e-006       2.791e-005            0               15        
           140         5640        7.205e-006       2.773e-005            0               16        
           141         5680        7.205e-006       2.740e-005            0               17        
           142         5720        7.205e-006       2.734e-005            0               18        
           143         5760        7.205e-006       2.714e-005            0               19        
           144         5800        7.205e-006       2.697e-005            0               20        
           145         5840        6.938e-006       2.627e-005            0               21        
           146         5880        6.938e-006       2.602e-005            0               22        
           147         5920        6.938e-006       2.532e-005            0               23        
           148         5960        6.938e-006       2.440e-005            0               24        
           149         6000        6.938e-006       2.395e-005            0               25        
           150         6040        6.938e-006       2.350e-005            0               26        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [1.002624, 1.005231]  (Exact: [1, 1])
      Best f(x): 0.000007                 (Exact: 0)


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
            1            8           1.86875          0.46564          108.871             0        
            2           15           1.86875          0.86134          15.0577             1        
            3           32           1.86875          1.99457          3.51322             2        
            4           53           1.78778          3.40462          0.41468             0        
            5           86           1.78778          4.69323             0                1        
            6           119          1.78778          3.64834             0                2        
            7           151          1.78778          3.08667             0                3        
            8           188          1.78778          2.57807             0                4        
            9           220          1.78778          2.27454             0                5        
           10           250          1.74788          2.14675             0                0        
           11           280          1.63239          2.03204             0                0        
           12           312          1.63239          1.94256             0                1        
           13           342          1.62230          1.88542             0                0        
           14           368          1.62230          1.84794             0                1        
           15           395          1.62230          1.81638             0                2        
           16           426          1.62230          1.79026             0                3        
           17           449          1.61502          1.77156             0                0        
           18           476          1.60474          1.75022             0                0        
           19           504          1.57624          1.72455             0                0        
           20           532          1.57624          1.70388             0                1        
           21           565          1.57624          1.67681             0                2        
           22           586          1.57624          1.66534             0                3        
           23           613          1.55632          1.64639             0                0        
           24           633          1.55632          1.63406             0                1        
           25           662          1.55120          1.61931             0                0        
           26           693          1.54334          1.60710             0                0        
           27           718          1.54334          1.59716             0                1        
           28           745          1.54334          1.58886             0                2        
           29           769          1.53623          1.58150             0                0        
           30           789          1.53623          1.57579             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           810          1.53623          1.57261             0                2        
           32           832          1.53623          1.56882             0                3        
           33           860          1.53623          1.56454             0                4        
           34           886          1.53552          1.55929             0                0        
           35           905          1.53552          1.55742             0                1        
           36           929          1.53552          1.55328             0                2        
           37           954          1.53552          1.55010             0                3        
           38           978          1.53552          1.54749             0                4        
           39          1002          1.53552          1.54561             0                5        
           40          1029          1.53552          1.54412             0                6        
           41          1055          1.53552          1.54311             0                7        
           42          1078          1.53552          1.54237             0                8        
           43          1104          1.53552          1.54154             0                9        
           44          1131          1.53552          1.54105             0               10        
           45          1152          1.53488          1.54042             0                0        
           46          1171          1.53488          1.53999             0                1        
           47          1193          1.53488          1.53953             0                2        
           48          1214          1.53488          1.53892             0                3        
           49          1235          1.53488          1.53829             0                4        
           50          1262          1.53488          1.53777             0                5        
           51          1287          1.53487          1.53724             0                0        
           52          1314          1.53479          1.53685             0                0        
           53          1334          1.53479          1.53659             0                1        
           54          1352          1.53479          1.53633             0                2        
           55          1371          1.53479          1.53606             0                3        
           56          1394          1.53479          1.53576             0                4        
           57          1422          1.53479          1.53559             0                5        
           58          1439          1.53479          1.53550             0                6        
           59          1459          1.53479          1.53540             0                7        
           60          1478          1.53479          1.53528             0                8        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1503          1.53479          1.53519             0                9        
           62          1521          1.53479          1.53512             0               10        
           63          1546          1.53479          1.53505             0               11        
           64          1571          1.53479          1.53500             0               12        
           65          1605          1.53479          1.53497             0               13        
           66          1625          1.53479          1.53496             0               14        
           67          1648          1.53479          1.53494             0               15        
           68          1665          1.53479          1.53493             0               16        
           69          1683          1.53479          1.53492             0               17        
           70          1708          1.53479          1.53491             0               18        
           71          1729          1.53479          1.53491             0               19        
           72          1749          1.53479          1.53490             0               20        
           73          1773          1.53479          1.53489             0               21        
           74          1791          1.53479          1.53489             0               22        
           75          1810          1.53479          1.53488             0               23        
           76          1835          1.53479          1.53487             0               24        
           77          1857          1.53477          1.53486             0                0        
           78          1878          1.53476          1.53485             0                0        
           79          1901          1.53476          1.53484             0                1        
           80          1919          1.53476          1.53483             0                2        
           81          1938          1.53476          1.53482             0                3        
           82          1953          1.53476          1.53481             0                4        
           83          1976          1.53476          1.53480             0                5        
           84          1996          1.53476          1.53480             0                6        
           85          2020          1.53476          1.53479             0                7        
           86          2049          1.53476          1.53479             0                8        
           87          2072          1.53476          1.53478             0                9        
           88          2095          1.53476          1.53478             0                0        
           89          2119          1.53476          1.53478             0                1        
           90          2148          1.53476          1.53477             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2167          1.53476          1.53477             0                3        
           92          2184          1.53476          1.53477             0                4        
           93          2204          1.53476          1.53477             0                5        
           94          2228          1.53476          1.53477             0                6        
           95          2255          1.53476          1.53477             0                7        
           96          2276          1.53476          1.53477             0                8        
           97          2303          1.53476          1.53476             0                9        
           98          2327          1.53476          1.53476             0               10        
           99          2346          1.53476          1.53476             0               11        
           100         2364          1.53476          1.53476             0               12        
           101         2390          1.53476          1.53476             0               13        
           102         2409          1.53476          1.53476             0               14        
           103         2434          1.53476          1.53476             0               15        
           104         2450          1.53476          1.53476             0               16        
           105         2474          1.53475          1.53476             0                0        
      Stopping: population converged.
      
      Converged: True
      Best x:    [0.868224, 0.496171]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.534760                 (Exact: 1.527864)
      g0(x):     -6.621E-007  (<= 0)
      g1(x):     -1.241E-001  (<= 0)


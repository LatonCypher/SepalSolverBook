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
            1           80           0.09899          516.084             0                0        
            2           120          0.09899          86.3533             0                1        
            3           160          0.09899          29.5873             0                2        
            4           200          0.09899          14.6024             0                3        
            5           240          0.07169          8.39103             0                0        
            6           280          0.07169          5.83280             0                1        
            7           320          0.07169          4.01409             0                2        
            8           360          0.07169          2.69567             0                3        
            9           400          0.07169          2.10183             0                4        
           10           440          0.07169          1.62965             0                5        
           11           480          0.07169          1.12136             0                6        
           12           520          0.07169          0.75683             0                7        
           13           560          0.07169          0.49747             0                8        
           14           600          0.07128          0.29728             0                0        
           15           640          0.07128          0.20816             0                1        
           16           680          0.07128          0.16431             0                2        
           17           720          0.04387          0.13268             0                0        
           18           760          0.02367          0.11287             0                0        
           19           800          0.02367          0.10345             0                1        
           20           840          0.02367          0.09467             0                2        
           21           880          0.02367          0.08807             0                3        
           22           920          0.02367          0.08500             0                4        
           23           960          0.02367          0.08278             0                5        
           24          1000          0.02367          0.07994             0                6        
           25          1040          0.02367          0.07804             0                7        
           26          1080          0.02367          0.07562             0                8        
           27          1120          0.02367          0.07424             0                9        
           28          1160          0.02367          0.07251             0               10        
           29          1200          0.02367          0.07089             0               11        
           30          1240          0.02367          0.06992             0               12        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.02367          0.06918             0               13        
           32          1320          0.02367          0.06823             0               14        
           33          1360          0.02367          0.06801             0               15        
           34          1400          0.02367          0.06787             0               16        
           35          1440          0.02367          0.06778             0               17        
           36          1480          0.02367          0.06768             0               18        
           37          1520          0.02367          0.06761             0               19        
           38          1560          0.02367          0.06756             0               20        
           39          1600          0.02367          0.06750             0               21        
           40          1640          0.02367          0.06745             0               22        
           41          1680          0.02367          0.06700             0               23        
           42          1720          0.02367          0.06696             0               24        
           43          1760          0.02367          0.06686             0               25        
           44          1800          0.02367          0.06681             0               26        
           45          1840          0.02367          0.06676             0               27        
           46          1880          0.02140          0.06566             0                0        
           47          1920          0.02140          0.06509             0                1        
           48          1960          0.02140          0.06472             0                2        
           49          2000          0.02140          0.06443             0                3        
           50          2040          0.01108          0.06365             0                0        
           51          2080          0.01108          0.06276             0                1        
           52          2120          0.01108          0.06236             0                2        
           53          2160          0.01108          0.06149             0                3        
           54          2200          0.01108          0.06076             0                4        
           55          2240          0.01108          0.06040             0                5        
           56          2280          0.01108          0.05878             0                6        
           57          2320          0.01108          0.05634             0                7        
           58          2360          0.01108          0.05372             0                8        
           59          2400          0.01108          0.05128             0                9        
           60          2440          0.01108          0.04855             0               10        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.01108          0.04309             0               11        
           62          2520          0.01108          0.03950             0               12        
           63          2560          0.01108          0.03508             0               13        
           64          2600          0.01108          0.03161             0               14        
           65          2640          0.01108          0.02942             0               15        
           66          2680          0.01108          0.02770             0               16        
           67          2720          0.01108          0.02625             0               17        
           68          2760          0.01108          0.02475             0               18        
           69          2800          0.01108          0.02401             0               19        
           70          2840          0.01108          0.02340             0               20        
           71          2880          0.01108          0.02258             0               21        
           72          2920          0.01108          0.02169             0               22        
           73          2960          0.01108          0.02106             0               23        
           74          3000          0.01108          0.02057             0               24        
           75          3040          0.01108          0.01979             0               25        
           76          3080          0.01108          0.01905             0               26        
           77          3120          0.01108          0.01854             0               27        
           78          3160          0.01108          0.01797             0               28        
           79          3200          0.01108          0.01710             0               29        
           80          3240          0.01108          0.01618             0               30        
           81          3280          0.01108          0.01532             0               31        
           82          3320          0.01108          0.01464             0               32        
           83          3360          0.01108          0.01435             0               33        
           84          3400          0.01108          0.01417             0               34        
           85          3440          0.01108          0.01402             0               35        
           86          3480          0.00380          0.01379             0                0        
           87          3520          0.00380          0.01367             0                1        
           88          3560          0.00380          0.01344             0                2        
           89          3600          0.00380          0.01331             0                3        
           90          3640          0.00380          0.01305             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680          0.00380          0.01269             0                5        
           92          3720          0.00380          0.01243             0                6        
           93          3760          0.00380          0.01221             0                7        
           94          3800          0.00380          0.01198             0                8        
           95          3840          0.00380          0.01177             0                9        
           96          3880          0.00380          0.01162             0               10        
           97          3920          0.00380          0.01156             0               11        
           98          3960          0.00380          0.01145             0               12        
           99          4000          0.00380          0.01139             0               13        
           100         4040          0.00380          0.01132             0               14        
           101         4080          0.00380          0.01127             0               15        
           102         4120          0.00380          0.01123             0               16        
           103         4160          0.00380          0.01118             0               17        
           104         4200          0.00380          0.01115             0               18        
           105         4240          0.00380          0.01110             0               19        
           106         4280          0.00380          0.01107             0               20        
           107         4320          0.00380          0.01105             0               21        
           108         4360          0.00380          0.01098             0               22        
           109         4400          0.00380          0.01091             0               23        
           110         4440          0.00380          0.01087             0               24        
           111         4480          0.00380          0.01081             0               25        
           112         4520          0.00380          0.01072             0               26        
           113         4560          0.00380          0.01063             0               27        
           114         4600          0.00380          0.01058             0               28        
           115         4640          0.00380          0.01050             0               29        
           116         4680          0.00380          0.01039             0               30        
           117         4720          0.00380          0.01033             0               31        
           118         4760          0.00380          0.01021             0               32        
           119         4800          0.00380          0.01015             0               33        
           120         4840          0.00380          0.01005             0               34        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880          0.00380          0.00994             0               35        
           122         4920          0.00380          0.00983             0               36        
           123         4960          0.00380          0.00973             0               37        
           124         5000          0.00380          0.00961             0               38        
           125         5040          0.00380          0.00949             0               39        
           126         5080          0.00380          0.00940             0               40        
           127         5120          0.00380          0.00934             0               41        
           128         5160          0.00380          0.00929             0               42        
           129         5200          0.00380          0.00919             0               43        
           130         5240          0.00380          0.00914             0               44        
           131         5280          0.00380          0.00912             0               45        
           132         5320          0.00380          0.00911             0               46        
           133         5360          0.00380          0.00910             0               47        
           134         5400          0.00380          0.00909             0               48        
           135         5440          0.00380          0.00900             0               49        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.938807, 0.882158]  (Exact: [1, 1])
      Best f(x): 0.003808                 (Exact: 0)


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
            1           10           2.25786          0.69531          163.159             0        
            2           18           2.25786          1.20609          17.5573             1        
            3           34           2.09308          2.37749          2.29629             0        
            4           61           2.08736          4.28867          0.26075             0        
            5           92           2.08736          4.95263             0                1        
            6           124          2.08736          4.06284             0                2        
            7           159          2.04538          3.39351             0                0        
            8           195          1.94993          2.96604             0                0        
            9           223          1.62975          2.77659             0                0        
           10           252          1.62975          2.58148             0                1        
           11           281          1.62975          2.36286             0                2        
           12           307          1.62975          2.19620             0                3        
           13           337          1.62975          2.08288             0                4        
           14           367          1.62975          2.01211             0                5        
           15           394          1.62975          1.95309             0                6        
           16           420          1.61384          1.89317             0                0        
           17           444          1.61384          1.85838             0                1        
           18           474          1.61384          1.81099             0                2        
           19           499          1.61384          1.77350             0                3        
           20           532          1.61384          1.74446             0                4        
           21           555          1.61282          1.72570             0                0        
           22           584          1.61282          1.70564             0                1        
           23           619          1.55681          1.68079             0                0        
           24           648          1.55681          1.66359             0                1        
           25           672          1.55681          1.65295             0                2        
           26           700          1.55681          1.64059             0                3        
           27           727          1.54217          1.62619             0                0        
           28           750          1.54217          1.61560             0                1        
           29           777          1.54217          1.60499             0                2        
           30           797          1.54217          1.59784             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           825          1.54217          1.59092             0                4        
           32           851          1.54217          1.58571             0                5        
           33           876          1.54217          1.58064             0                6        
           34           899          1.54217          1.57731             0                7        
           35           927          1.54217          1.57327             0                8        
           36           953          1.54217          1.56992             0                9        
           37           974          1.54217          1.56710             0               10        
           38           993          1.54217          1.56530             0               11        
           39          1016          1.54217          1.56403             0               12        
           40          1044          1.54217          1.56198             0               13        
           41          1064          1.54217          1.56098             0               14        
           42          1087          1.54217          1.55956             0               15        
           43          1115          1.54217          1.55826             0               16        
           44          1138          1.54217          1.55742             0               17        
           45          1162          1.53246          1.55533             0                0        
           46          1186          1.53246          1.55388             0                1        
           47          1210          1.53246          1.55315             0                2        
           48          1228          1.53246          1.55218             0                3        
           49          1257          1.53246          1.55083             0                4        
           50          1277          1.53246          1.54959             0                5        
           51          1300          1.53246          1.54806             0                6        
           52          1319          1.53246          1.54699             0                7        
           53          1342          1.53246          1.54598             0                8        
           54          1363          1.53246          1.54504             0                9        
           55          1389          1.53246          1.54413             0               10        
           56          1414          1.53246          1.54335             0               11        
           57          1436          1.53246          1.54291             0               12        
           58          1454          1.53246          1.54250             0               13        
           59          1475          1.53246          1.54208             0               14        
           60          1499          1.53246          1.54165             0               15        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1516          1.53246          1.54146             0               16        
           62          1539          1.53246          1.54091             0               17        
           63          1556          1.53246          1.54084             0               18        
           64          1571          1.53246          1.54068             0               19        
           65          1590          1.53246          1.54055             0               20        
           66          1607          1.53246          1.54039             0               21        
           67          1630          1.53246          1.54020             0               22        
           68          1647          1.53246          1.54007             0               23        
           69          1665          1.53246          1.53981             0               24        
           70          1683          1.53246          1.53972             0               25        
           71          1698          1.53246          1.53959             0               26        
           72          1717          1.53246          1.53947             0               27        
           73          1742          1.53246          1.53935             0               28        
           74          1767          1.53246          1.53913             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.885381, 0.461402]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.532463                 (Exact: 1.527864)
      g0(x):     -3.208E-003  (<= 0)
      g1(x):     -4.040E-002  (<= 0)


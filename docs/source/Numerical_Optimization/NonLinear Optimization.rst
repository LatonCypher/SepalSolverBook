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
            1           80           1.26663          383.201             0                0        
            2           120          1.26663          95.0803             0                1        
            3           160          0.84167          33.0526             0                0        
            4           200          0.68352          14.1833             0                0        
            5           240          0.55665          7.70112             0                0        
            6           280          0.41453          4.70821             0                0        
            7           320          0.06701          3.70404             0                0        
            8           360          0.06701          2.92380             0                1        
            9           400          0.06701          2.40518             0                2        
           10           440          0.06701          1.89562             0                3        
           11           480          0.06701          1.49669             0                4        
           12           520          0.06701          1.25218             0                5        
           13           560          0.04595          1.05902             0                0        
           14           600          0.04595          0.89351             0                1        
           15           640          0.04595          0.74343             0                2        
           16           680          0.04595          0.63348             0                3        
           17           720          0.04095          0.50346             0                0        
           18           760          0.04095          0.41543             0                1        
           19           800          0.04095          0.34673             0                2        
           20           840          0.04095          0.31024             0                3        
           21           880          0.04095          0.23528             0                4        
           22           920          0.04095          0.20022             0                5        
           23           960          0.03446          0.15562             0                0        
           24          1000          0.03446          0.12892             0                1        
           25          1040          0.03446          0.10711             0                2        
           26          1080          0.03446          0.08290             0                3        
           27          1120          0.03446          0.06536             0                4        
           28          1160          0.03446          0.05771             0                5        
           29          1200          0.03446          0.05069             0                6        
           30          1240          0.03373          0.04494             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.03373          0.04261             0                1        
           32          1320          0.03350          0.04114             0                0        
           33          1360          0.03238          0.04052             0                0        
           34          1400          0.02976          0.04013             0                0        
           35          1440          0.02976          0.03977             0                1        
           36          1480          0.02976          0.03905             0                2        
           37          1520          0.02976          0.03847             0                3        
           38          1560          0.02976          0.03788             0                4        
           39          1600          0.02976          0.03728             0                5        
           40          1640          0.02976          0.03663             0                6        
           41          1680          0.02976          0.03565             0                7        
           42          1720          0.02976          0.03464             0                8        
           43          1760          0.02973          0.03342             0                0        
           44          1800          0.02973          0.03293             0                1        
           45          1840          0.02973          0.03219             0                2        
           46          1880          0.02973          0.03189             0                3        
           47          1920          0.02951          0.03154             0                0        
           48          1960          0.02951          0.03132             0                1        
           49          2000          0.02951          0.03106             0                2        
           50          2040          0.02943          0.03082             0                0        
           51          2080          0.02943          0.03065             0                1        
           52          2120          0.02943          0.03040             0                2        
           53          2160          0.02919          0.03025             0                0        
           54          2200          0.02919          0.02999             0                1        
           55          2240          0.02919          0.02978             0                2        
           56          2280          0.02919          0.02970             0                3        
           57          2320          0.02904          0.02963             0                0        
           58          2360          0.02904          0.02958             0                1        
           59          2400          0.02904          0.02954             0                2        
           60          2440          0.02904          0.02950             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.02904          0.02947             0                4        
           62          2520          0.02904          0.02945             0                5        
           63          2560          0.02904          0.02942             0                6        
           64          2600          0.02904          0.02939             0                7        
           65          2640          0.02901          0.02936             0                0        
           66          2680          0.01404          0.02913             0                0        
           67          2720          0.01404          0.02904             0                1        
           68          2760          0.01404          0.02901             0                2        
           69          2800          0.01404          0.02896             0                3        
           70          2840          0.01404          0.02889             0                4        
           71          2880          0.01404          0.02885             0                5        
           72          2920          0.01404          0.02874             0                6        
           73          2960          0.01404          0.02872             0                7        
           74          3000          0.01404          0.02871             0                8        
           75          3040          0.01404          0.02867             0                9        
           76          3080          0.01404          0.02865             0               10        
           77          3120          0.01404          0.02865             0               11        
           78          3160          0.01404          0.02857             0               12        
           79          3200          0.01012          0.02823             0                0        
           80          3240          0.01012          0.02810             0                1        
           81          3280          0.01012          0.02782             0                2        
           82          3320          0.01012          0.02769             0                3        
           83          3360          0.01012          0.02762             0                4        
           84          3400          0.01012          0.02726             0                5        
           85          3440          0.01012          0.02667             0                6        
           86          3480          0.01012          0.02617             0                7        
           87          3520          0.01012          0.02556             0                8        
           88          3560          0.01012          0.02445             0                9        
           89          3600          0.01012          0.02350             0               10        
           90          3640          0.01012          0.02268             0               11        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680          0.01012          0.02237             0               12        
           92          3720          0.01012          0.02226             0               13        
           93          3760          0.01012          0.02222             0               14        
           94          3800          0.00885          0.02178             0                0        
           95          3840          0.00885          0.02175             0                1        
           96          3880          0.00885          0.02159             0                2        
           97          3920          0.00885          0.02146             0                3        
           98          3960          0.00885          0.02138             0                4        
           99          4000          0.00885          0.02138             0                5        
           100         4040          0.00885          0.02126             0                6        
           101         4080          0.00885          0.02126             0                7        
           102         4120          0.00885          0.02125             0                8        
           103         4160          0.00885          0.02112             0                9        
           104         4200          0.00885          0.02098             0               10        
           105         4240          0.00885          0.02093             0               11        
           106         4280          0.00829          0.02060             0                0        
           107         4320          0.00829          0.02037             0                1        
           108         4360          0.00701          0.01967             0                0        
           109         4400          0.00701          0.01899             0                1        
           110         4440          0.00701          0.01834             0                2        
           111         4480          0.00701          0.01804             0                3        
           112         4520          0.00701          0.01693             0                4        
           113         4560          0.00701          0.01566             0                5        
           114         4600          0.00286          0.01310             0                0        
           115         4640          0.00286          0.01150             0                1        
           116         4680          0.00214          0.01028             0                0        
           117         4720          0.00214          0.00965             0                1        
           118         4760          0.00214          0.00896             0                2        
           119         4800          0.00214          0.00841             0                3        
           120         4840          0.00214          0.00807             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880          0.00214          0.00779             0                5        
           122         4920          0.00214          0.00762             0                6        
           123         4960          0.00214          0.00740             0                7        
           124         5000          0.00214          0.00727             0                8        
           125         5040          0.00214          0.00712             0                9        
           126         5080          0.00214          0.00702             0               10        
           127         5120          0.00214          0.00699             0               11        
           128         5160          0.00214          0.00692             0               12        
           129         5200          0.00189          0.00675             0                0        
           130         5240          0.00189          0.00667             0                1        
           131         5280          0.00189          0.00659             0                2        
           132         5320          0.00189          0.00657             0                3        
           133         5360          0.00189          0.00656             0                4        
           134         5400          0.00189          0.00651             0                5        
           135         5440          0.00189          0.00645             0                6        
           136         5480          0.00189          0.00644             0                7        
           137         5520          0.00189          0.00633             0                8        
           138         5560          0.00189          0.00623             0                9        
           139         5600          0.00189          0.00612             0               10        
           140         5640          0.00189          0.00596             0               11        
           141         5680          0.00189          0.00589             0               12        
           142         5720          0.00189          0.00577             0               13        
           143         5760          0.00189          0.00550             0               14        
           144         5800          0.00166          0.00519             0                0        
           145         5840          0.00166          0.00492             0                1        
           146         5880          0.00155          0.00408             0                0        
           147         5920          0.00155          0.00359             0                1        
           148         5960          0.00144          0.00310             0                0        
           149         6000          0.00144          0.00272             0                1        
           150         6040          0.00144          0.00239             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.961975, 0.925207]  (Exact: [1, 1])
      Best f(x): 0.001449                 (Exact: 0)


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
            1            7           4.56555          0.59452          162.207             0        
            2           17           2.59651          1.50422          13.1991             0        
            3           42           2.07839          3.06321          1.10200             0        
            4           72           2.07839          4.97295          0.01658             1        
            5           101          2.07839          4.64299             0                2        
            6           134          2.07839          3.81823             0                3        
            7           165          1.91941          3.23590             0                0        
            8           194          1.59517          2.84156             0                0        
            9           225          1.59517          2.50625             0                1        
           10           255          1.59517          2.31446             0                2        
           11           288          1.59517          2.20041             0                3        
           12           318          1.59517          2.13518             0                4        
           13           349          1.59517          2.07778             0                5        
           14           377          1.59517          2.03693             0                6        
           15           402          1.59517          2.00390             0                7        
           16           430          1.59517          1.96692             0                8        
           17           460          1.59517          1.92946             0                9        
           18           490          1.59517          1.89318             0               10        
           19           519          1.59517          1.86344             0               11        
           20           547          1.59517          1.82291             0               12        
           21           577          1.58797          1.78363             0                0        
           22           606          1.58797          1.74173             0                1        
           23           634          1.58797          1.71073             0                2        
           24           660          1.57648          1.68563             0                0        
           25           686          1.57648          1.65346             0                1        
           26           715          1.57648          1.63215             0                2        
           27           745          1.57648          1.61728             0                3        
           28           775          1.57648          1.60903             0                4        
           29           796          1.57648          1.60562             0                5        
           30           821          1.57648          1.60109             0                6        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           844          1.57648          1.59785             0                7        
           32           869          1.57648          1.59617             0                8        
           33           888          1.57648          1.59493             0                9        
           34           908          1.57648          1.59405             0               10        
           35           936          1.57648          1.59292             0               11        
           36           954          1.57648          1.59185             0               12        
           37           981          1.57553          1.59070             0                0        
           38          1002          1.57553          1.58959             0                1        
           39          1027          1.57553          1.58856             0                2        
           40          1056          1.57553          1.58724             0                3        
           41          1083          1.57553          1.58585             0                4        
           42          1107          1.57553          1.58439             0                5        
           43          1135          1.57553          1.58355             0                6        
           44          1159          1.57553          1.58281             0                7        
           45          1185          1.57553          1.58213             0                8        
           46          1214          1.57553          1.58133             0                9        
           47          1241          1.57553          1.58055             0               10        
           48          1263          1.57553          1.57998             0               11        
           49          1288          1.57553          1.57942             0               12        
           50          1313          1.57553          1.57881             0               13        
           51          1340          1.57553          1.57821             0               14        
           52          1365          1.57540          1.57772             0                0        
           53          1390          1.57540          1.57733             0                1        
           54          1416          1.57540          1.57699             0                2        
           55          1444          1.57540          1.57666             0                3        
           56          1474          1.57536          1.57637             0                0        
           57          1502          1.57536          1.57609             0                1        
           58          1528          1.57536          1.57596             0                2        
           59          1559          1.57536          1.57582             0                3        
           60          1583          1.57536          1.57575             0                4        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1605          1.57536          1.57569             0                5        
           62          1631          1.57536          1.57565             0                6        
           63          1655          1.57536          1.57560             0                7        
           64          1683          1.57536          1.57556             0                8        
           65          1706          1.57533          1.57554             0                0        
           66          1728          1.57533          1.57551             0                1        
           67          1758          1.57533          1.57549             0                2        
           68          1785          1.57533          1.57547             0                3        
           69          1811          1.57533          1.57545             0                4        
           70          1837          1.57533          1.57543             0                5        
           71          1864          1.57532          1.57542             0                0        
           72          1888          1.57532          1.57541             0                1        
           73          1913          1.57532          1.57540             0                0        
           74          1938          1.57532          1.57539             0                1        
           75          1967          1.57532          1.57538             0                2        
           76          1996          1.57532          1.57536             0                3        
           77          2028          1.57532          1.57535             0                4        
           78          2054          1.57532          1.57534             0                5        
           79          2084          1.57532          1.57534             0                6        
           80          2109          1.57531          1.57534             0                0        
           81          2137          1.57531          1.57533             0                1        
           82          2166          1.57531          1.57533             0                2        
           83          2192          1.54428          1.57494             0                0        
           84          2218          1.54428          1.57494             0                1        
           85          2239          1.54428          1.57494             0                2        
           86          2265          1.54428          1.57493             0                3        
           87          2289          1.54428          1.57493             0                4        
           88          2313          1.54428          1.57493             0                5        
           89          2343          1.54428          1.57493             0                6        
           90          2371          1.54428          1.57493             0                7        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2400          1.54428          1.57493             0                8        
           92          2429          1.54428          1.57492             0                9        
           93          2456          1.54428          1.57492             0               10        
           94          2487          1.54428          1.57492             0               11        
           95          2511          1.54428          1.57492             0               12        
           96          2538          1.54428          1.57492             0               13        
           97          2567          1.54428          1.57492             0               14        
           98          2595          1.54428          1.57492             0               15        
           99          2618          1.54428          1.57492             0               16        
           100         2648          1.54428          1.57492             0               17        
           101         2674          1.54428          1.57456             0               18        
           102         2698          1.54428          1.57456             0               19        
           103         2726          1.54428          1.57456             0               20        
           104         2755          1.54428          1.57429             0               21        
           105         2781          1.54428          1.57410             0               22        
           106         2807          1.54428          1.57407             0               23        
           107         2832          1.54428          1.57395             0               24        
           108         2863          1.54428          1.57383             0               25        
           109         2889          1.53634          1.57248             0                0        
           110         2917          1.53634          1.57177             0                1        
           111         2937          1.53389          1.57044             0                0        
           112         2962          1.53389          1.56884             0                1        
           113         2988          1.53194          1.56736             0                0        
           114         3009          1.53194          1.56616             0                1        
           115         3032          1.53194          1.56455             0                2        
           116         3062          1.53194          1.56201             0                3        
           117         3085          1.52858          1.55911             0                0        
           118         3109          1.52858          1.55584             0                1        
           119         3128          1.52858          1.55259             0                2        
           120         3154          1.52858          1.54937             0                3        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         3179          1.52858          1.54568             0                4        
           122         3203          1.52858          1.54340             0                5        
           123         3227          1.52858          1.54076             0                6        
           124         3255          1.52858          1.53881             0                7        
           125         3284          1.52858          1.53672             0                8        
           126         3308          1.52858          1.53561             0                9        
           127         3332          1.52858          1.53466             0               10        
           128         3358          1.52858          1.53354             0               11        
           129         3385          1.52858          1.53299             0               12        
           130         3412          1.52858          1.53234             0               13        
           131         3433          1.52858          1.53199             0               14        
           132         3452          1.52858          1.53174             0               15        
           133         3474          1.52858          1.53158             0               16        
           134         3496          1.52858          1.53142             0               17        
           135         3520          1.52858          1.53111             0               18        
           136         3548          1.52858          1.53089             0               19        
           137         3570          1.52858          1.53074             0               20        
           138         3596          1.52858          1.53065             0               21        
           139         3619          1.52858          1.53052             0               22        
           140         3642          1.52858          1.53043             0               23        
           141         3663          1.52858          1.53035             0               24        
           142         3688          1.52858          1.53030             0               25        
           143         3715          1.52858          1.53021             0               26        
           144         3736          1.52858          1.53017             0               27        
           145         3758          1.52858          1.53010             0               28        
           146         3777          1.52858          1.53005             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.887581, 0.460459]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.528582                 (Exact: 1.527864)
      g0(x):     -1.787E-004  (<= 0)
      g1(x):     -3.646E-002  (<= 0)


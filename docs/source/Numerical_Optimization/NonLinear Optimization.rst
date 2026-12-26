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
            1           80           0.08521          431.667             0                0        
            2           120          0.08521          80.9519             0                1        
            3           160          0.08521          34.1070             0                2        
            4           200          0.08521          19.4183             0                3        
            5           240          0.08521          10.2071             0                4        
            6           280          0.06380          5.31006             0                0        
            7           320          0.06380          2.90429             0                1        
            8           360          0.06380          2.09268             0                2        
            9           400          0.06380          1.77178             0                3        
           10           440          0.06380          1.36688             0                4        
           11           480          0.06380          1.08570             0                5        
           12           520          0.06380          0.83264             0                6        
           13           560          0.06380          0.64385             0                7        
           14           600          0.06380          0.47811             0                8        
           15           640          0.02059          0.42334             0                0        
           16           680          0.02059          0.40181             0                1        
           17           720          0.02059          0.35123             0                2        
           18           760          0.02059          0.29820             0                3        
           19           800          0.02059          0.25700             0                4        
           20           840          0.02059          0.21677             0                5        
           21           880          0.02059          0.20326             0                6        
           22           920          0.02059          0.18073             0                7        
           23           960          0.02059          0.15893             0                8        
           24          1000          0.02059          0.14062             0                9        
           25          1040          0.02059          0.12316             0               10        
           26          1080          0.02059          0.10674             0               11        
           27          1120          0.02059          0.09272             0               12        
           28          1160          0.02059          0.08350             0               13        
           29          1200          0.02059          0.07575             0               14        
           30          1240          0.02059          0.06951             0               15        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.02059          0.06536             0               16        
           32          1320          0.02059          0.06153             0               17        
           33          1360          0.02059          0.05971             0               18        
           34          1400          0.02059          0.05601             0               19        
           35          1440          0.02059          0.05031             0               20        
           36          1480          0.02059          0.04686             0               21        
           37          1520          0.02012          0.04459             0                0        
           38          1560          0.02012          0.04321             0                1        
           39          1600          0.02012          0.04199             0                2        
           40          1640          0.02012          0.04096             0                3        
           41          1680          0.02012          0.04038             0                4        
           42          1720          0.02012          0.03977             0                5        
           43          1760          0.02012          0.03905             0                6        
           44          1800          0.02012          0.03828             0                7        
           45          1840          0.02012          0.03716             0                8        
           46          1880          0.02012          0.03669             0                9        
           47          1920          0.02012          0.03512             0               10        
           48          1960          0.02012          0.03384             0               11        
           49          2000          0.02005          0.03170             0                0        
           50          2040          0.01758          0.02812             0                0        
           51          2080          0.01758          0.02542             0                1        
           52          2120          0.01621          0.02213             0                0        
           53          2160          0.01621          0.02070             0                1        
           54          2200          0.01621          0.02039             0                2        
           55          2240          0.00275          0.02005             0                0        
           56          2280          0.00275          0.01995             0                1        
           57          2320          0.00275          0.01988             0                2        
           58          2360          0.00275          0.01984             0                3        
           59          2400          0.00152          0.01956             0                0        
           60          2440          0.00152          0.01953             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00152          0.01947             0                2        
           62          2520          0.00152          0.01944             0                3        
           63          2560          0.00152          0.01936             0                4        
           64          2600          0.00152          0.01932             0                5        
           65          2640          0.00152          0.01931             0                6        
           66          2680          0.00152          0.01931             0                7        
           67          2720          0.00152          0.01924             0                8        
           68          2760          0.00152          0.01919             0                9        
           69          2800          0.00152          0.01906             0               10        
           70          2840          0.00152          0.01891             0               11        
           71          2880          0.00152          0.01860             0               12        
           72          2920          0.00152          0.01833             0               13        
           73          2960          0.00152          0.01802             0               14        
           74          3000          0.00152          0.01778             0               15        
           75          3040          0.00152          0.01752             0               16        
           76          3080          0.00152          0.01720             0               17        
           77          3120          0.00152          0.01694             0               18        
           78          3160          0.00152          0.01655             0               19        
           79          3200          0.00152          0.01603             0               20        
           80          3240          0.00152          0.01595             0               21        
           81          3280          0.00152          0.01574             0               22        
           82          3320          0.00152          0.01550             0               23        
           83          3360          0.00152          0.01533             0               24        
           84          3400          0.00152          0.01498             0               25        
           85          3440          0.00152          0.01498             0               26        
           86          3480          0.00152          0.01489             0               27        
           87          3520          0.00152          0.01450             0               28        
           88          3560          0.00152          0.01399             0               29        
           89          3600          0.00152          0.01344             0               30        
           90          3640          0.00152          0.01313             0               31        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680          0.00152          0.01277             0               32        
           92          3720          0.00152          0.01233             0               33        
           93          3760          0.00152          0.01161             0               34        
           94          3800          0.00152          0.01099             0               35        
           95          3840          0.00152          0.01054             0               36        
           96          3880          0.00152          0.01026             0               37        
           97          3920          0.00152          0.01011             0               38        
           98          3960          0.00152          0.00972             0               39        
           99          4000          0.00152          0.00932             0               40        
           100         4040          0.00152          0.00875             0               41        
           101         4080          0.00152          0.00822             0               42        
           102         4120          0.00152          0.00791             0               43        
           103         4160          0.00152          0.00774             0               44        
           104         4200          0.00152          0.00699             0               45        
           105         4240          0.00152          0.00625             0               46        
           106         4280          0.00152          0.00574             0               47        
           107         4320          0.00152          0.00535             0               48        
           108         4360          0.00144          0.00492             0                0        
           109         4400          0.00144          0.00467             0                1        
           110         4440          0.00144          0.00447             0                2        
           111         4480          0.00144          0.00408             0                3        
           112         4520          0.00144          0.00363             0                4        
           113         4560        9.565e-004         0.00328             0                0        
           114         4600        9.565e-004         0.00305             0                1        
           115         4640        9.565e-004         0.00274             0                2        
           116         4680        9.565e-004         0.00257             0                3        
           117         4720        9.565e-004         0.00238             0                4        
           118         4760        9.565e-004         0.00221             0                5        
           119         4800        9.565e-004         0.00209             0                6        
           120         4840        9.565e-004         0.00194             0                7        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           121         4880        9.565e-004         0.00189             0                8        
           122         4920        9.565e-004         0.00174             0                9        
           123         4960        9.565e-004         0.00162             0               10        
           124         5000        9.266e-004         0.00147             0                0        
           125         5040        9.266e-004         0.00133             0                1        
           126         5080        9.266e-004         0.00123             0                2        
           127         5120        9.266e-004         0.00117             0                3        
           128         5160        9.266e-004         0.00112             0                4        
           129         5200        9.266e-004         0.00109             0                5        
           130         5240        9.266e-004         0.00107             0                6        
           131         5280        9.266e-004         0.00106             0                7        
           132         5320        9.205e-004         0.00103             0                0        
           133         5360        9.098e-004         0.00101             0                0        
           134         5400        9.098e-004       9.920e-004            0                1        
           135         5440        9.098e-004       9.790e-004            0                2        
           136         5480        6.687e-004       9.660e-004            0                0        
           137         5520        6.687e-004       9.553e-004            0                1        
           138         5560        6.687e-004       9.490e-004            0                2        
           139         5600        6.687e-004       9.431e-004            0                3        
           140         5640        6.687e-004       9.381e-004            0                4        
           141         5680        6.687e-004       9.319e-004            0                5        
           142         5720        6.687e-004       9.267e-004            0                6        
           143         5760        6.687e-004       9.215e-004            0                7        
           144         5800        6.687e-004       9.155e-004            0                8        
           145         5840        6.687e-004       9.116e-004            0                9        
           146         5880        6.687e-004       9.091e-004            0               10        
           147         5920        6.687e-004       9.071e-004            0               11        
           148         5960        6.687e-004       9.055e-004            0               12        
           149         6000        6.687e-004       9.027e-004            0               13        
           150         6040        6.687e-004       9.016e-004            0               14        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
      Maximum number of generations exceeded
      
      Converged: False
      Best x:    [0.975417, 0.950636]  (Exact: [1, 1])
      Best f(x): 0.000669                 (Exact: 0)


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
            1            4           1.98722          0.28580          250.434             0        
            2           15           1.98722          0.98103          17.1938             1        
            3           33           1.98722          2.20681          4.17049             2        
            4           56           1.98722          3.76466          0.43232             3        
            5           89           1.98722          4.70780             0                4        
            6           122          1.98722          3.74769             0                5        
            7           159          1.70201          3.14929             0                0        
            8           190          1.70201          2.83395             0                1        
            9           224          1.70201          2.52201             0                2        
           10           253          1.70201          2.32614             0                3        
           11           285          1.70201          2.20573             0                4        
           12           308          1.70201          2.13988             0                5        
           13           340          1.61822          2.05112             0                0        
           14           376          1.59230          1.97875             0                0        
           15           403          1.59230          1.93464             0                1        
           16           431          1.58752          1.88748             0                0        
           17           460          1.57469          1.82634             0                0        
           18           486          1.56552          1.77456             0                0        
           19           515          1.55033          1.72316             0                0        
           20           543          1.55033          1.67829             0                1        
           21           569          1.54707          1.64938             0                0        
           22           594          1.54552          1.62651             0                0        
           23           624          1.54279          1.60692             0                0        
           24           650          1.54279          1.59773             0                1        
           25           673          1.54279          1.59038             0                2        
           26           699          1.54279          1.57998             0                3        
           27           720          1.54279          1.57389             0                4        
           28           751          1.54279          1.56714             0                5        
           29           773          1.53536          1.56226             0                0        
           30           797          1.53536          1.55719             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           818          1.53492          1.55305             0                0        
           32           842          1.53492          1.55060             0                1        
           33           869          1.53428          1.54777             0                0        
           34           890          1.53428          1.54563             0                1        
           35           915          1.53326          1.54368             0                0        
           36           940          1.53193          1.54144             0                0        
           37           959          1.53120          1.54062             0                0        
           38           977          1.53120          1.53957             0                1        
           39           999          1.53120          1.53853             0                2        
           40          1023          1.53120          1.53783             0                3        
           41          1047          1.53120          1.53677             0                4        
           42          1067          1.53120          1.53598             0                5        
           43          1088          1.53120          1.53529             0                6        
           44          1106          1.53120          1.53477             0                0        
           45          1125          1.53120          1.53417             0                1        
           46          1144          1.53120          1.53385             0                2        
           47          1166          1.53120          1.53344             0                3        
           48          1183          1.53120          1.53318             0                4        
           49          1204          1.53120          1.53301             0                5        
           50          1222          1.53119          1.53286             0                0        
           51          1242          1.53119          1.53267             0                1        
           52          1266          1.53119          1.53244             0                2        
           53          1286          1.53109          1.53220             0                0        
           54          1310          1.53109          1.53199             0                1        
           55          1334          1.53109          1.53181             0                2        
           56          1353          1.53109          1.53172             0                3        
           57          1376          1.53107          1.53165             0                0        
           58          1399          1.53107          1.53155             0                1        
           59          1421          1.53105          1.53147             0                0        
           60          1438          1.53105          1.53143             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1462          1.53103          1.53137             0                0        
           62          1484          1.53103          1.53134             0                1        
           63          1508          1.53102          1.53130             0                0        
           64          1532          1.53102          1.53127             0                1        
           65          1550          1.53101          1.53124             0                0        
           66          1570          1.53095          1.53122             0                0        
           67          1591          1.53095          1.53120             0                1        
           68          1611          1.53095          1.53118             0                2        
           69          1635          1.53095          1.53116             0                3        
           70          1661          1.53095          1.53114             0                4        
           71          1677          1.53095          1.53113             0                5        
           72          1703          1.53095          1.53111             0                6        
           73          1720          1.53095          1.53109             0                7        
           74          1745          1.53091          1.53107             0                0        
           75          1766          1.53091          1.53106             0                1        
           76          1785          1.53091          1.53105             0                2        
           77          1809          1.53091          1.53103             0                3        
           78          1829          1.53091          1.53102             0                4        
           79          1853          1.53091          1.53102             0                5        
           80          1877          1.53091          1.53101             0                6        
           81          1899          1.53091          1.53101             0                7        
           82          1918          1.53091          1.53100             0                8        
           83          1938          1.53091          1.53100             0                9        
           84          1957          1.53091          1.53100             0               10        
           85          1965          1.53091          1.53100             0               11        
           86          1985          1.53091          1.53099             0               12        
           87          2008          1.53091          1.53099             0               13        
           88          2032          1.53091          1.53099             0               14        
           89          2053          1.53091          1.53098             0               15        
           90          2071          1.53091          1.53098             0               16        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2089          1.53091          1.53098             0               17        
           92          2114          1.53091          1.53098             0               18        
           93          2136          1.53091          1.53098             0               19        
           94          2153          1.53091          1.53097             0               20        
           95          2173          1.53091          1.53097             0               21        
           96          2197          1.53091          1.53097             0               22        
           97          2218          1.53091          1.53097             0               23        
           98          2239          1.53091          1.53097             0               24        
           99          2256          1.53091          1.53097             0               25        
           100         2278          1.53091          1.53097             0               26        
           101         2294          1.53091          1.53097             0               27        
           102         2315          1.53091          1.53096             0               28        
           103         2336          1.53091          1.53096             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.877400, 0.479726]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.530915                 (Exact: 1.527864)
      g0(x):     -3.202E-005  (<= 0)
      g1(x):     -8.287E-002  (<= 0)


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
            1           80           2.04852          595.289             0                0        
            2           120          2.04852          148.585             0                1        
            3           160          0.85105          63.5190             0                0        
            4           200          0.57161          34.3175             0                0        
            5           240          0.04350          19.2297             0                0        
            6           280          0.04350          12.2398             0                1        
            7           320          0.04350          6.32789             0                2        
            8           360          0.04350          5.05890             0                3        
            9           400          0.04350          3.78147             0                4        
           10           440          0.04350          2.89534             0                5        
           11           480          0.04350          2.10498             0                6        
           12           520          0.04350          1.69896             0                7        
           13           560          0.04350          1.38317             0                8        
           14           600          0.04350          1.24169             0                9        
           15           640          0.04350          1.14294             0               10        
           16           680          0.04350          0.99352             0               11        
           17           720          0.04350          0.90991             0               12        
           18           760          0.04350          0.84330             0               13        
           19           800          0.04350          0.79236             0               14        
           20           840          0.04350          0.73496             0               15        
           21           880          0.04350          0.69802             0               16        
           22           920          0.04350          0.65183             0               17        
           23           960          0.04350          0.59681             0               18        
           24          1000          0.04350          0.56457             0               19        
           25          1040          0.04350          0.51674             0               20        
           26          1080          0.04350          0.49086             0               21        
           27          1120          0.04350          0.45866             0               22        
           28          1160          0.04350          0.43254             0               23        
           29          1200          0.04350          0.41148             0               24        
           30          1240          0.04350          0.39782             0               25        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31          1280          0.04350          0.38296             0               26        
           32          1320          0.04350          0.36745             0               27        
           33          1360          0.04350          0.36031             0               28        
           34          1400          0.04350          0.34443             0               29        
           35          1440          0.04350          0.33394             0               30        
           36          1480          0.04350          0.31936             0               31        
           37          1520          0.04350          0.31236             0               32        
           38          1560          0.02223          0.30339             0                0        
           39          1600          0.02223          0.28835             0                1        
           40          1640          0.02223          0.27808             0                2        
           41          1680          0.02223          0.26707             0                3        
           42          1720          0.02223          0.24932             0                4        
           43          1760          0.02223          0.23328             0                5        
           44          1800          0.02223          0.21924             0                6        
           45          1840          0.02223          0.21030             0                7        
           46          1880          0.02223          0.19434             0                8        
           47          1920          0.02021          0.17191             0                0        
           48          1960          0.02021          0.14020             0                1        
           49          2000          0.02021          0.12347             0                2        
           50          2040          0.02021          0.10386             0                3        
           51          2080          0.02021          0.09084             0                4        
           52          2120          0.02021          0.08263             0                5        
           53          2160          0.02021          0.07605             0                6        
           54          2200          0.02021          0.06800             0                7        
           55          2240          0.01976          0.05990             0                0        
           56          2280          0.01864          0.05312             0                0        
           57          2320          0.01671          0.04662             0                0        
           58          2360          0.00209          0.03993             0                0        
           59          2400          0.00209          0.03447             0                1        
           60          2440          0.00209          0.02814             0                2        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          2480          0.00209          0.02555             0                3        
           62          2520          0.00209          0.02378             0                4        
           63          2560          0.00209          0.02157             0                5        
           64          2600          0.00209          0.02108             0                6        
           65          2640          0.00209          0.02040             0                7        
           66          2680          0.00209          0.01987             0                8        
           67          2720          0.00209          0.01945             0                9        
           68          2760          0.00209          0.01911             0               10        
           69          2800          0.00209          0.01873             0               11        
           70          2840          0.00209          0.01839             0               12        
           71          2880          0.00209          0.01822             0               13        
           72          2920          0.00209          0.01804             0               14        
           73          2960          0.00209          0.01791             0               15        
           74          3000          0.00209          0.01771             0               16        
           75          3040          0.00209          0.01754             0               17        
           76          3080          0.00209          0.01744             0               18        
           77          3120          0.00209          0.01730             0               19        
           78          3160          0.00209          0.01725             0               20        
           79          3200          0.00209          0.01710             0               21        
           80          3240          0.00209          0.01704             0               22        
           81          3280          0.00209          0.01697             0               23        
           82          3320          0.00209          0.01684             0               24        
           83          3360          0.00209          0.01677             0               25        
           84          3400          0.00209          0.01673             0               26        
           85          3440          0.00209          0.01662             0               27        
           86          3480          0.00209          0.01650             0               28        
           87          3520          0.00209          0.01637             0               29        
           88          3560          0.00209          0.01619             0               30        
           89          3600          0.00209          0.01605             0               31        
           90          3640          0.00209          0.01586             0               32        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          3680          0.00209          0.01569             0               33        
           92          3720          0.00209          0.01545             0               34        
           93          3760          0.00209          0.01527             0               35        
           94          3800          0.00209          0.01511             0               36        
           95          3840          0.00209          0.01500             0               37        
           96          3880          0.00209          0.01487             0               38        
           97          3920          0.00209          0.01475             0               39        
           98          3960          0.00209          0.01467             0               40        
           99          4000          0.00209          0.01449             0               41        
           100         4040          0.00209          0.01438             0               42        
           101         4080          0.00209          0.01411             0               43        
           102         4120          0.00209          0.01400             0               44        
           103         4160          0.00209          0.01383             0               45        
           104         4200          0.00209          0.01358             0               46        
           105         4240          0.00209          0.01334             0               47        
           106         4280          0.00209          0.01309             0               48        
           107         4320          0.00209          0.01294             0               49        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.966202, 0.930458]  (Exact: [1, 1])
      Best f(x): 0.002096                 (Exact: 0)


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
            1            8           2.04998          0.47224          232.878             0        
            2           16           2.04998          0.99176          18.8562             1        
            3           27           2.04998          1.63581          2.70259             2        
            4           47           2.04998          2.84369          0.60980             3        
            5           71           1.88544          4.04080          0.02822             0        
            6           99           1.86097          3.85667             0                0        
            7           130          1.63475          3.26979             0                0        
            8           163          1.63475          2.99758             0                1        
            9           195          1.63475          2.84089             0                2        
           10           227          1.63475          2.60128             0                3        
           11           259          1.57029          2.43002             0                0        
           12           287          1.57029          2.29573             0                1        
           13           318          1.57029          2.11393             0                2        
           14           349          1.57029          1.94937             0                3        
           15           372          1.57029          1.86372             0                4        
           16           403          1.57029          1.78919             0                5        
           17           426          1.57029          1.74388             0                6        
           18           450          1.56117          1.70033             0                0        
           19           477          1.56117          1.67533             0                1        
           20           504          1.56117          1.64818             0                2        
           21           525          1.56117          1.63770             0                3        
           22           553          1.55586          1.62364             0                0        
           23           576          1.55586          1.61543             0                1        
           24           598          1.55586          1.60694             0                2        
           25           618          1.53639          1.59767             0                0        
           26           640          1.53639          1.59024             0                1        
           27           661          1.53639          1.58634             0                2        
           28           687          1.53639          1.58173             0                3        
           29           707          1.53639          1.57875             0                4        
           30           731          1.53485          1.57439             0                0        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           31           757          1.53485          1.57191             0                1        
           32           775          1.53485          1.56895             0                2        
           33           802          1.53485          1.56600             0                3        
           34           831          1.53485          1.56278             0                4        
           35           856          1.53485          1.56008             0                5        
           36           877          1.53485          1.55794             0                6        
           37           900          1.53485          1.55606             0                7        
           38           923          1.53485          1.55411             0                8        
           39           943          1.53485          1.55313             0                9        
           40           970          1.53485          1.55203             0               10        
           41           987          1.53485          1.55123             0               11        
           42          1013          1.53485          1.55046             0               12        
           43          1040          1.53485          1.54942             0               13        
           44          1061          1.53386          1.54810             0                0        
           45          1084          1.53386          1.54722             0                1        
           46          1104          1.53386          1.54658             0                2        
           47          1128          1.53386          1.54552             0                3        
           48          1157          1.53386          1.54459             0                4        
           49          1176          1.53386          1.54373             0                5        
           50          1197          1.53386          1.54330             0                6        
           51          1216          1.53386          1.54287             0                7        
           52          1236          1.53386          1.54244             0                8        
           53          1261          1.53386          1.54189             0                9        
           54          1286          1.53386          1.54140             0               10        
           55          1304          1.53386          1.54107             0               11        
           56          1315          1.53386          1.54078             0               12        
           57          1336          1.53292          1.54027             0                0        
           58          1354          1.53292          1.53999             0                1        
           59          1380          1.52986          1.53936             0                0        
           60          1396          1.52986          1.53927             0                1        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           61          1415          1.52986          1.53872             0                2        
           62          1437          1.52845          1.53828             0                0        
           63          1457          1.52845          1.53781             0                1        
           64          1481          1.52845          1.53719             0                2        
           65          1501          1.52845          1.53678             0                3        
           66          1523          1.52845          1.53603             0                4        
           67          1541          1.52845          1.53569             0                5        
           68          1562          1.52845          1.53528             0                6        
           69          1591          1.52845          1.53469             0                7        
           70          1611          1.52845          1.53426             0                8        
           71          1634          1.52845          1.53361             0                9        
           72          1659          1.52845          1.53310             0               10        
           73          1684          1.52845          1.53249             0               11        
           74          1701          1.52845          1.53193             0               12        
           75          1726          1.52845          1.53144             0               13        
           76          1750          1.52845          1.53105             0               14        
           77          1774          1.52845          1.53050             0               15        
           78          1794          1.52845          1.53021             0               16        
           79          1812          1.52845          1.52999             0               17        
           80          1828          1.52845          1.52981             0               18        
           81          1850          1.52845          1.52964             0               19        
           82          1872          1.52845          1.52953             0               20        
           83          1895          1.52845          1.52943             0               21        
           84          1918          1.52845          1.52932             0               22        
           85          1943          1.52845          1.52920             0               23        
           86          1964          1.52845          1.52912             0               24        
           87          1988          1.52845          1.52906             0               25        
           88          2009          1.52845          1.52903             0               26        
           89          2025          1.52845          1.52898             0               27        
           90          2046          1.52845          1.52891             0               28        
      
                                      Best             Mean             Max             Stall
       Generation   Func-count        f(x)             f(x)         Constraints      Generations
           91          2066          1.52845          1.52890             0               29        
      Stopping: no improvement for too long.
      
      Converged: True
      Best x:    [0.890634, 0.454320]  (Exact: [0.894427, 0.447214])
      Best f(x): 1.528459                 (Exact: 1.527864)
      g0(x):     -3.642E-004  (<= 0)
      g1(x):     -2.218E-002  (<= 0)


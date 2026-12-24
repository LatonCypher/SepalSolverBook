Mixed Integer Linear Programming
********************************

Mixed Integer Programming
-------------------------
The Mixed-Integer Linear Programming (MILP) method extends linear programming by requiring a subset (or all) of the decision variables to take integer values.

While pure Linear Programming problems can be solved efficiently in polynomial time, forcing variables to be integers introduces discrete combinations, making MILP NP-hard. Solvers utilize Branch-and-Bound, Branch-and-Cut, or Cutting-Plane algorithms to navigate the solution tree while leveraging LP relaxations at each node.

Fundamental Components of Mixed-Integer Linear Programming:
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^

The 3-Step Formulation Process
Consider an optimization problem solved via the Intlinprog interface with integer constraints:


.. math::

   \min_{\mathbf{x}} \quad \mathbf{f}^T \mathbf{x} \quad \text{s.t.} \quad \mathbf{A}\mathbf{x} \le \mathbf{b}, \quad x_j \in \mathbb{Z} \ \forall j \in I


1. Decision Variable Definition: Define continuous variables :math:`x_j \in \mathbb{R}` and discrete/integer variables :math:`x_j \in \mathbb{Z}`.

2. Integer Constraint Mask/Indices: Pass an integer variable specification array (intCon) identifying the 0-based indices of variables restricted to integer values.

3. Convex Relaxation & Branching: The solver first solves the continuous LP relaxation (ignoring integer restrictions), then iteratively branches on non-integer variable values to construct a search tree bounded by optimal dual bounds.

## Variable Types in Mixed-Integer Solvers

Mixed-integer models accommodate distinct operational variable types:
- Continuous Variables (:math:`x_j \in \mathbb{R}`): Represents divisible quantities such as flow rates, fluid volumes, or financial capital allocations.
- General Integer Variables (:math:`x_j \in \mathbb{Z}`): Represents discrete counts such as the number of active wells, pumps, or batches.
- Binary Variables (:math:`x_j \in \{0, 1\}`): Used for logical decision-making, equipment ON/OFF states, or discrete selection constraints.

Comparison: LP vs. MILP Formulation Parameters
Feature | Pure Linear Programming (LP) | Mixed-Integer Linear Programming (MILP)
Solution Domain | Continuous Polyhedron | Discrete Grid over Polyhedron
Complexity | Polynomial Time | NP-Hard (Combinatorial Search)
Solver Method | Simplex / Interior-Point | Branch-and-Bound / Cutting Planes
Converted Function | Linprog(f, A, b, ...) | Intlinprog(f, intCon, A, b, ...)

Example 1: Basic Mixed-Integer Linear Program (MILP)
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
Enforcing integer restrictions on selected decision variables by providing an integer variable index array intCon:

.. math::

   \min \quad -x_1 - 0.3333 x_2 \quad \text{s.t.} \quad \mathbf{A}\mathbf{x} \le \mathbf{b}, \quad x_1 \in \mathbb{Z}



.. code-block:: csharp

   // SOLVE_MILP Solves Mixed-Integer LP where specific variables are constrained to integers
   Matrix A = new double[,]{
       { 1.00,  1.00 },
       { 1.00,  0.25 },
       { 1.00, -1.00 },
       {-0.25, -1.00 },
       {-1.00, -1.00 },
       {-1.00,  1.00 }
   };

   ColVec b = [2, 1, 2, 1, -1, 2];
   RowVec f = [-1, -1.0 / 3];

   var result = Intlinprog(f, [0], A, b);
   Console.WriteLine(result);




Ouput


.. terminal::

   (
    1 
    0 
   , -1, 7)

Example 2: MILP with Equality Constraints
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
Combining integer variable restrictions with linear equality systems :math:`\mathbf{A}_{eq}\mathbf{x} = \mathbf{b}_{eq}` to model fixed discrete relationship balance equations:

.. math::

   \min \quad \mathbf{f}^T \mathbf{x} \quad \text{s.t.} \quad \mathbf{A}\mathbf{x} \le \mathbf{b}, \quad \mathbf{A}_{eq}\mathbf{x} = \mathbf{b}_{eq}, \quad x_1, x_2 \in \mathbb{Z}



.. code-block:: csharp

   Matrix A = new double[,]{
       { 1.00,  1.00 },
       { 1.00,  0.25 },
       { 1.00, -1.00 },
       {-0.25, -1.00 },
       {-1.00, -1.00 },
       {-1.00,  1.00 }
   };

   ColVec b = [2, 1, 2, 1, -1, 2];
   RowVec f = [-1, -1.0 / 3];

   Matrix Aeq = new double[,] { { 1, 1.0 / 4 } };
   ColVec beq = [1.0 / 2];

   var result = Intlinprog(f, [0, 1], A, b, Aeq, beq);
   Console.WriteLine(result);




Ouput


.. terminal::

   ⚠️ Runtime Error: Array dimensions exceeded supported range.

Example 3: Fully Constrained MILP with Binary/Integer Variable Bounds
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
Solving a fully constrained MILP with explicit lower (:math:`\mathbf{Lb}`) and upper (:math:`\mathbf{Ub}`) variable bounds, commonly used to model binary 0-1 decision variables (:math:`\mathbf{Lb} = 0, \mathbf{Ub} = 1`):


.. math::

   \min \quad \mathbf{f}^T \mathbf{x} \quad \text{s.t.} \quad \mathbf{A}\mathbf{x} \le \mathbf{b}, \quad \mathbf{A}_{eq}\mathbf{x} = \mathbf{b}_{eq}, \quad \mathbf{Lb} \le \mathbf{x} \le \mathbf{Ub}, \quad x_j \in \mathbb{Z} \ \forall j \in intCon



.. code-block:: csharp

   Matrix A = new double[,]{
       { 1.00,  1.00 },
       { 1.00,  0.25 },
       { 1.00, -1.00 },
       {-0.25, -1.00 },
       {-1.00, -1.00 },
       {-1.00,  1.00 }
   };

   ColVec b = [2, 1, 2, 1, -1, 2];
   RowVec f = [-1, -1.0 / 3];

   Matrix Aeq = new double[,] { { 1, 1.0 / 4 } };
   ColVec beq = [1.0 / 2];
   ColVec Lb = [-1, -0.5], Ub = [1.5, 1.25];

   var result = Intlinprog(f, [0, 1], A, b, Aeq, beq, Lb, Ub);
   Console.WriteLine(result);




Ouput


.. terminal::

   ⚠️ Runtime Error: Array dimensions exceeded supported range.

Example 4: MILP with Linear Inequalities
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
Convert all inequalities into standard form :math:`\mathbf{A}\mathbf{x} \le \mathbf{b}` by multiplying "greater than" constraints by -1, and enforce integrality on :math:`x_2`:


.. math::

   \min_{\mathbf{x}} \quad (8x_1 + x_2) \quad \text{s.t.} \quad \begin{cases} x_2 \in \mathbb{Z} \\ x_1 + 2x_2 \ge -14 \\ -4x_1 - x_2 \le -33 \\ 2x_1 + x_2 \le 20 \end{cases}



.. code-block:: csharp

   RowVec f = [8, 1];

   Matrix A = new double[,]
   {
       { -1, -2 },
       { -4, -1 },
       {  2,  1 }
   };
   ColVec b = [14, -33, 20];

   var result = Intlinprog(f, [1], A, b);
   Console.WriteLine(result);




Ouput


.. terminal::

   (
      6.5000
      7.0000
   , 59, 7)

Example 5: MILP with All Types of Constraints
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
Solve a mixed-integer program combining linear inequality constraints, linear equality constraints, variable bounds, and a binary decision variable (:math:`x_3 \in \{0, 1\}`):


.. math::

   \min_{\mathbf{x}} \quad (-3x_1 - 2x_2 - x_3) \quad \text{s.t.} \quad \begin{cases} x_3 \in \{0, 1\} \\ x_1, x_2 \ge 0 \\ x_1 + x_2 + x_3 \le 7 \\ 4x_1 + 2x_2 + x_3 = 12 \end{cases}



.. code-block:: csharp

   RowVec f = [-3, -2, -1];

   Matrix A = new double[,] { { 1, 1, 1 } };
   ColVec b = [7];

   Matrix Aeq = new double[,] { { 4, 2, 1 } };
   ColVec beq = [12];

   ColVec Lb = Zeros(3);
   ColVec Ub = [inf, inf, 1]; // Enforces x3 is binary

   var result = Intlinprog(f, [2], A, b, Aeq, beq, Lb, Ub);
   Console.WriteLine(result);




Ouput


.. terminal::

   ⚠️ Runtime Error: Array dimensions exceeded supported range.

Example 6: Using an Initial Feasible Point (Warm Start)
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
Compare solving an 8-variable equality-constrained integer program both without and with an initial feasible point :math:`\mathbf{x}_0` supplied through :math:`\text{OptimSet}`:


.. math::

   \min_{\mathbf{x}} \quad \mathbf{f}^T \mathbf{x} \quad \text{s.t.} \quad \mathbf{A}_{eq}\mathbf{x} = \mathbf{b}_{eq}, \quad \mathbf{x} \ge \mathbf{0}, \quad x_j \in \mathbb{Z} \ \forall j



.. code-block:: csharp

   RowVec f = [2, 10, 13, 17, 7, 5, 7, 3];
   Indexer idx = 0..8;

   Matrix Aeq = new double[,]
   {
       { 22, 13, 26, 33, 21,  3, 14, 26 },
       { 39, 16, 22, 28, 26, 30, 23, 24 },
       { 18, 14, 29, 27, 30, 38, 26, 26 },
       { 41, 26, 28, 36, 18, 38, 16, 26 }
   };
   ColVec beq = [7872, 10466, 11322, 12058];

   ColVec Lb = Zeros(8);
   ColVec Ub = Repmat(inf, 8);

   // Solve without an initial feasible point
   var opts = OptimSet(Display: true);
   var resultWithoutX0 = Intlinprog(f, [.. idx], null, null, Aeq, beq, Lb, Ub, opts);
   Console.WriteLine(resultWithoutX0);




Ouput


.. terminal::

   MIP has 4 rows; 8 cols; 32 nonzeros; 8 integer variables (0 binary)
   Coefficient ranges:
     Matrix  [3e+00, 4e+01]
     Cost    [2e+00, 2e+01]
     Bound   [0e+00, 0e+00]
     RHS     [8e+03, 1e+04]
   Presolving model
   4 rows, 8 cols, 32 nonzeros 0s
   4 rows, 8 cols, 27 nonzeros 0s
   Presolve reductions: rows 4(-0); columns 8(-0); nonzeros 27(-5) 
   Objective function is integral with scale 1
   
   Solving MIP model with:
      4 rows
      8 cols (0 binary, 8 integer, 0 implied int., 0 continuous, 0 domain fixed)
      27 nonzeros
      Thread count: 16 available cores, 16 logical processors, using up to 16 workers across 16 threads.
   
   Src: B => Branching; C => Central rounding; F => Feasibility pump; H => Heuristic;
        I => Shifting; J => Feasibility jump; L => Sub-MIP; P => Empty MIP; R => Randomized rounding;
        S => Solve LP; T => Evaluate node; U => Unbounded; X => User solution; Y => HiGHS solution;
        Z => ZI Round; l => Trivial lower; p => Trivial point; u => Trivial upper; z => Trivial zero
   
           Nodes      |    B&B Tree     |            Objective Bounds              |  Dynamic Constraints |       Work      
   Src  Proc. InQueue |  Leaves   Expl. | BestBound       BestSol              Gap |   Cuts   InLp Confl. | LpIters     Time
   
            0       0         0   0.00%   0               inf                  inf        0      0      0         0     0.0s
            0       0         0   0.00%   1554.047531     inf                  inf        0      0      4         4     0.0s
    T    8968     169      3390  80.43%   1676.395637     1854               9.58%      363     12  19506     10662     0.6s
         9885       0      3803 100.00%   1854            1854               0.00%      257     13   9882     11597     0.8s
   
   Solving report
     Status            Optimal
     Primal bound      1854
     Dual bound        1854
     Gap               0% (tolerance: 0.01%)
     P-D integral      0.62
     Solution status   feasible
                       1854 (objective)
                       2.84217094304e-14 (integrality violation)
     Timing            0.82
                       0.00 (Presolve)
                           MIP    time [calls] = 0.00 [1]
                           subMIP time [calls] = 0.00 [4]
                       0.82 (Solve)
                           MIP    time [calls] = 0.80 [1]
                           subMIP time [calls] = 0.02 [3]
                       0.00 (Postsolve)
                           MIP    time [calls] = 0.00 [1]
                           subMIP time [calls] = 0.00 [4]
     Max sub-MIP depth 4
     Nodes             9885
     Repair LPs        0
     LP iterations     11597
                       353 (strong br.)
                       147 (separation)
                       1242 (heuristics)
   (
     24.0000
     15.0000
     19.0000
     11.0000
      3.0000
     99.0000
      4.0000
    226.0000
   , 1853.9999999999998, 7)
Here is the diagnostics when we supply an initial guess via the Optimset


.. code-block:: csharp

   RowVec f = [2, 10, 13, 17, 7, 5, 7, 3];
   Indexer idx = 0..8;

   Matrix Aeq = new double[,]
   {
       { 22, 13, 26, 33, 21,  3, 14, 26 },
       { 39, 16, 22, 28, 26, 30, 23, 24 },
       { 18, 14, 29, 27, 30, 38, 26, 26 },
       { 41, 26, 28, 36, 18, 38, 16, 26 }
   };
   ColVec beq = [7872, 10466, 11322, 12058];

   ColVec Lb = Zeros(8);
   ColVec Ub = Repmat(inf, 8);

   // Solve with an initial feasible point (warm start)
   var opts = OptimSet(Display: true);
   opts.x0 = [16, 60, 12, 0, 0, 86, 34, 219];
   var resultWithX0 = Intlinprog(f, [.. idx], null, null, Aeq, beq, Lb, Ub, opts);
   Console.WriteLine(resultWithX0);




Ouput


.. terminal::

   MIP has 4 rows; 8 cols; 32 nonzeros; 8 integer variables (0 binary)
   Coefficient ranges:
     Matrix  [3e+00, 4e+01]
     Cost    [2e+00, 2e+01]
     Bound   [0e+00, 0e+00]
     RHS     [8e+03, 1e+04]
   Assessing feasibility of MIP solution using primal feasibility and integrality tolerances of 1e-06: feasible
   Presolving model
   4 rows, 8 cols, 32 nonzeros 0s
   4 rows, 8 cols, 27 nonzeros 0s
   Presolve reductions: rows 4(-0); columns 8(-0); nonzeros 27(-5) 
   Objective function is integral with scale 1
   
   Solving MIP model with:
      4 rows
      8 cols (0 binary, 8 integer, 0 implied int., 0 continuous, 0 domain fixed)
      27 nonzeros
      Thread count: 16 available cores, 16 logical processors, using up to 16 workers across 16 threads.
   
   Src: B => Branching; C => Central rounding; F => Feasibility pump; H => Heuristic;
        I => Shifting; J => Feasibility jump; L => Sub-MIP; P => Empty MIP; R => Randomized rounding;
        S => Solve LP; T => Evaluate node; U => Unbounded; X => User solution; Y => HiGHS solution;
        Z => ZI Round; l => Trivial lower; p => Trivial point; u => Trivial upper; z => Trivial zero
   
           Nodes      |    B&B Tree     |            Objective Bounds              |  Dynamic Constraints |       Work      
   Src  Proc. InQueue |  Leaves   Expl. | BestBound       BestSol              Gap |   Cuts   InLp Confl. | LpIters     Time
   
            0       0         0   0.00%   0               2113             100.00%        0      0      0         0     0.0s
            0       0         0   0.00%   1554.047531     2113              26.45%        0      0      4         4     0.0s
    T    2401      75       912  92.84%   1610.379328     1854              13.14%      382     16   6666      6530     0.3s
         2785       0      1096 100.00%   1854            1854               0.00%      413     16  13624      8531     0.4s
   
   Solving report
     Status            Optimal
     Primal bound      1854
     Dual bound        1854
     Gap               0% (tolerance: 0.01%)
     P-D integral      0.08
     Solution status   feasible
                       1854 (objective)
                       5.99520433298e-14 (integrality violation)
     Timing            0.40
                       0.00 (Presolve)
                           MIP    time [calls] = 0.00 [1]
                           subMIP time [calls] = 0.00 [13]
                       0.39 (Solve)
                           MIP    time [calls] = 0.27 [1]
                           subMIP time [calls] = 0.13 [12]
                       0.00 (Postsolve)
                           MIP    time [calls] = 0.00 [1]
                           subMIP time [calls] = 0.00 [13]
     Max sub-MIP depth 6
     Nodes             2785
     Repair LPs        0
     LP iterations     8531
                       377 (strong br.)
                       133 (separation)
                       1474 (heuristics)
   (
     24.0000
     15.0000
     19.0000
     11.0000
      3.0000
     99.0000
      4.0000
    226.0000
   , 1854, 7)

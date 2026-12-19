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

   // 0-based index of variables that must be integers (x1 is integer)
   int[] intCon = [0];

   var result = Intlinprog(f, intCon, A, b);
   Console.WriteLine(result);




Ouput


.. terminal::

   
    1 
    0 
   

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
   int[] intCon = [0, 1]; // Both x1 and x2 must be integer values

   Matrix Aeq = new double[,] { { 1, 1.0 / 4 } };
   ColVec beq = [1.0 / 2];

   var result = Intlinprog(f, intCon, A, b, Aeq, beq);
   Console.WriteLine(result);




Ouput


.. terminal::

   
    0 
    2 
   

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
   int[] intCon = [0, 1];

   Matrix Aeq = new double[,] { { 1, 1.0 / 4 } };
   ColVec beq = [1.0 / 2];
   ColVec Lb = [-1, -0.5], Ub = [1.5, 1.25];

   var result = Intlinprog(f, intCon, A, b, Aeq, beq, Lb, Ub);
   Console.WriteLine(result);




Ouput


.. terminal::

   
    0 
    0 
   

Example 4: MILP with Linear Inequalities
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
Convert all inequalities into standard form :math:`\mathbf{A}\mathbf{x} \le \mathbf{b}` by multiplying "greater than" constraints by -1, and enforce integrality on :math:`x_2`:


.. math::

   \min_{\mathbf{x}} \quad (8x_1 + x_2) \quad \text{s.t.} \quad \begin{cases} x_2 \in \mathbb{Z} \\ x_1 + 2x_2 \ge -14 \\ -4x_1 - x_2 \le -33 \\ 2x_1 + x_2 \le 20 \end{cases}



.. code-block:: csharp

   RowVec f = [8, 1];
   int[] intCon = [1]; // 0-based index for x2

   Matrix A = new double[,]
   {
       { -1, -2 },
       { -4, -1 },
       {  2,  1 }
   };
   ColVec b = [14, -33, 20];

   var result = Intlinprog(f, intCon, A, b);
   Console.WriteLine(result);




Ouput


.. terminal::

   
      6.5000
      7.0000
   

Example 5: MILP with All Types of Constraints
^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
Solve a mixed-integer program combining linear inequality constraints, linear equality constraints, variable bounds, and a binary decision variable (:math:`x_3 \in \{0, 1\}`):


.. math::

   \min_{\mathbf{x}} \quad (-3x_1 - 2x_2 - x_3) \quad \text{s.t.} \quad \begin{cases} x_3 \in \{0, 1\} \\ x_1, x_2 \ge 0 \\ x_1 + x_2 + x_3 \le 7 \\ 4x_1 + 2x_2 + x_3 = 12 \end{cases}



.. code-block:: csharp

   RowVec f = [-3, -2, -1];
   int[] intCon = [2]; // 0-based index for x3

   Matrix A = new double[,] { { 1, 1, 1 } };
   ColVec b = [7];

   Matrix Aeq = new double[,] { { 4, 2, 1 } };
   ColVec beq = [12];

   ColVec Lb = Zeros(3);
   ColVec Ub = [inf, inf, 1]; // Enforces x3 is binary

   var result = Intlinprog(f, intCon, A, b, Aeq, beq, Lb, Ub);
   Console.WriteLine(result);




Ouput


.. terminal::

   
    0 
    6 
    0 
   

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

   // Solve with an initial feasible point (warm start)
   opts.x0 = [16, 60, 12, 0, 0, 86, 34, 219];
   var resultWithX0 = Intlinprog(f, [.. idx], null, null, Aeq, beq, Lb, Ub, opts);
   Console.WriteLine(resultWithX0);




Ouput


.. terminal::

   
     24.0000
     15.0000
     19.0000
     11.0000
      3.0000
     99.0000
      4.0000
    226.0000
   
   
     24.0000
     15.0000
     19.0000
     11.0000
      3.0000
     99.0000
      4.0000
    226.0000
   


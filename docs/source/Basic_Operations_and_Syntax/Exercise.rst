Exercise
========


Exercises: Basic Operations and Syntax
======================================

These exercises test your understanding of C# primitive and derived types,
value versus reference semantics, operators and expressions, collections
and LINQ, and algorithm flow control covered in Chapter 2.

Exercise 1: Primitive Numeric Types and Precision Limits (Guided)
-----------------------------------------------------------------

Scientific computing relies on choosing appropriate numeric representations
to balance memory footprint against floating-point precision. Compare
``float``, ``double``, and ``decimal`` when accumulating small increments.


.. math::

   S = \sum_{k=1}^{10\,000} 0.0001 = 1.0



.. code-block:: csharp

   // Step 1: Declare three accumulator variables initialized to zero:
   //         float sumFloat = 0f, double sumDouble = 0.0, decimal sumDecimal = 0m.

   // Step 2: Loop 10,000 times, adding 0.0001f to sumFloat, 0.0001 to sumDouble,
   //         and 0.0001m to sumDecimal on each iteration.

   // Step 3: Compute the absolute error |S - 1| for each type and print all
   //         three results using Console.WriteLine to compare rounding drift.


Exercise 2: Integer Overflow and Checked Arithmetic
---------------------------------------------------

Declare a 32-bit signed integer ``int n = 2_000_000_000`` and compute
``n * 2`` first in an unchecked context and then inside a ``checked { ... }``
block. Explain why silent wrap-around occurs in unchecked integer arithmetic
and demonstrate how switching to ``long`` avoids the overflow.

Exercise 3: Inbuilt Derived Types — Strings, Tuples, and Arrays (Guided)
------------------------------------------------------------------------

Practice working with C# derived types commonly used to package solver
metadata, multi-value outputs, and tabular grid coordinates.


.. code-block:: csharp

   // Step 1: Create a 1D double array 'nodes' of length 5 representing spatial
   //         grid points on [0.0, 1.0].

   // Step 2: Define a named tuple (double Min, double Max, double Step) that
   //         stores the minimum node, maximum node, and uniform grid spacing.

   // Step 3: Format a summary string using string interpolation ($"...") that
   //         reports the grid bounds and spacing to four decimal places.

   // Step 4: Print the formatted summary string to the console.


Exercise 4: Nullable Value Types and Safe Defaults
--------------------------------------------------

In numerical parameter configurations, optional tolerances or iteration caps
may be left unspecified (``null``). Declare ``double? customTol = null`` and
``int? maxIter = 500``, then use the null-coalescing operator (``??``) to
resolve effective solver settings defaulting to ``1e-8`` and ``1000``.

Exercise 5: Value Types vs. Reference Types in Method Calls (Guided)
--------------------------------------------------------------------

Verify how C# passes value types (``double``, ``struct``) versus reference
types (``double[]``) into helper functions, and observe when mutations persist
back to the caller.


.. code-block:: csharp

   // Step 1: Initialize a scalar double 'alpha = 5.0' and a 3-element array
   //         'double[] vec = { 1.0, 2.0, 3.0 }'.

   // Step 2: Write a local helper function ModifyData(double x, double[] arr)
   //         that sets x = 99.0 and arr[0] = 99.0 inside its body.

   // Step 3: Invoke ModifyData(alpha, vec) and print both 'alpha' and 'vec[0]'
   //         after the call to verify which variable changed.

   // Step 4: Add a second overload using the 'ref' keyword on the double parameter
   //         and verify that 'alpha' is now updated in the caller scope.


Exercise 6: Custom Struct vs. Class for 3D Coordinate Points
------------------------------------------------------------

Define a lightweight ``struct Point3D`` and a ``class Node3D``, each storing
``X``, ``Y``, and ``Z`` double fields. Create two instances of each, assign
``p2 = p1`` and ``n2 = n1``, modify ``X`` on ``p2`` and ``n2``, and print
``p1.X`` and ``n1.X`` to demonstrate stack-copy versus heap-reference aliasing.

Exercise 7: Variable Declaration, Type Inference (``var``), and Constants
-------------------------------------------------------------------------

Write a short routine calculating the Reynolds number
:math:`Re = \frac{\rho v D}{\mu}` for fluid flow in a pipe. Use ``const double``
for physical constants, explicit types for uninitialized variables, and ``var``
where the right-hand side type is unambiguous.

Exercise 8: Array Cloning vs. Reference Assignment (Guided)
-----------------------------------------------------------

Avoid accidental state corruption when saving a baseline state vector prior
to an iterative solver update.


.. code-block:: csharp

   // Step 1: Create 'double[] u0 = { 10.0, 20.0, 30.0, 40.0 }'.

   // Step 2: Assign 'double[] alias = u0' and create an independent copy
   //         'double[] backup = (double[])u0.Clone()'.

   // Step 3: Scale every element of 'u0' by 0.5 in place.

   // Step 4: Print elements of 'u0', 'alias', and 'backup' to confirm that
   //         'backup' preserved the original values while 'alias' changed.


Exercise 9: Integer Division Trap vs. Floating-Point Promotion
--------------------------------------------------------------

Evaluate the mathematical expression :math:`f(n) = \frac{1}{2} + \frac{3}{4}n`
for :math:`n = 5` in C#. First write it using integer literals ``1 / 2 + 3 / 4 * n``
and observe the erroneous output, then fix it using floating-point promotion
and verify the exact result :math:`4.25`.

Exercise 10: Compound Assignment, Increment, and Ternary Expressions (Guided)
-----------------------------------------------------------------------------

Use concise C# expressions to implement step-size clamping and adaptive
damping updates inside a numerical iteration.


.. code-block:: csharp

   // Step 1: Initialize step size 'double h = 0.05', minimum bound 'hMin = 1e-4',
   //         and maximum bound 'hMax = 0.1'.

   // Step 2: Use compound multiplication (*=) to double 'h', then use nested ternary
   //         operators (? :) to clamp 'h' strictly within [hMin, hMax].

   // Step 3: Compare the pre-increment (++iter) and post-increment (iter++)
   //         values when logging an iteration counter starting at 0.


Exercise 11: Bitwise Flags and Boolean Short-Circuit Evaluation
---------------------------------------------------------------

Write a safe array-bounds check ``if (index >= 0 && index < data.Length && data[index] > tol)``
and explain why short-circuit evaluation (``&&``) prevents an
``IndexOutOfRangeException`` when ``index = -1``, whereas non-short-circuiting
``&`` would fail.

Exercise 12: Evaluating Polynomials via Horner's Expression
-----------------------------------------------------------

Evaluate :math:`P(x) = 3x^4 - 5x^3 + 2x^2 - 7x + 9` at :math:`x = 1.75` using
nested parenthesized expressions (Horner's scheme) rather than repeated calls
to ``Math.Pow``, and verify that both forms agree to machine precision while
counting how many multiplications are saved.

Exercise 13: Collections — ``List<T>`` vs. ``Dictionary<TKey, TValue>`` (Guided)
--------------------------------------------------------------------------------

Store sparse residual histories and named physical material properties using
appropriate generic collections from ``System.Collections.Generic``.


.. code-block:: csharp

   // Step 1: Create a List<double> named 'residuals' and append five decreasing
   //         error values: 1.0, 2.5e-1, 4.1e-3, 8.9e-6, 1.2e-9.

   // Step 2: Create a Dictionary<string, double> named 'fluidProps' mapping
   //         "Density" -> 998.2, "Viscosity" -> 1.002e-3, and "SpecificHeat" -> 4184.0.

   // Step 3: Safely look up "ThermalConductivity" using TryGetValue with a fallback
   //         default of 0.606, and print the final residual from 'residuals'.


Exercise 14: LINQ Query Pipeline for Filtering and Transforming Data
--------------------------------------------------------------------

Given an array of 20 experimental temperature readings in Celsius, write a
fluent LINQ chain (``Where``, ``Select``, ``OrderByDescending``, ``Average``)
that filters out sensor outliers outside :math:`[15^\circ\text{C}, 45^\circ\text{C}]`,
converts valid readings to Kelvin (:math:`T_K = T_C + 273.15`), and computes
the mean Kelvin temperature.

Exercise 15: Demonstrating LINQ Deferred Execution (Guided)
-----------------------------------------------------------

Observe how a LINQ query stores execution logic rather than materialized data
until enumerated, and compare it against eager materialization via ``ToList()``.


.. code-block:: csharp

   // Step 1: Initialize a List<double> 'values = new List<double> { 1.0, 2.0, 3.0, 4.0 }'.

   // Step 2: Define a LINQ query 'var squares = values.Select(x => x * x);' without
   //         calling ToList() or ToArray().

   // Step 3: Append 5.0 to 'values', then iterate over 'squares' with a foreach loop
   //         and observe whether 25.0 appears in the output.

   // Step 4: Repeat the test after calling .ToList() immediately on the query and
   //         explain the difference in behavior.


Exercise 16: Performance Benchmark — LINQ vs. Raw Loops
-------------------------------------------------------

Generate a ``double[]`` of :math:`1\,000\,000` elements and compute the Euclidean
norm :math:`\|x\|_2 = \sqrt{\sum_{i=0}^{N-1} x_i^2}` using (a) LINQ
``Math.Sqrt(x.Select(v => v * v).Sum())`` and (b) a standard ``for`` loop.
Measure elapsed milliseconds using ``System.Diagnostics.Stopwatch`` over 20
runs and explain why tight loops outperform LINQ in hot numerical kernels.

Exercise 17: Conditional Branching and Switch Expressions (Guided)
------------------------------------------------------------------

Classify flow regimes in a circular pipe based on the dimensionless Reynolds
number :math:`Re` using both ``if-else if-else`` blocks and a modern C#
``switch`` expression with relational patterns.


.. math::

   \text{Regime}(Re) = \begin{cases}
   \text{Laminar}, & Re < 2300 \\
   \text{Transitional}, & 2300 \le Re \le 4000 \\
   \text{Turbulent}, & Re > 4000
   \end{cases}



.. code-block:: csharp

   // Step 1: Define an array of test Reynolds numbers: { 850.0, 2300.0, 3100.0, 12500.0 }.

   // Step 2: Write a helper function ClassifyFlow(double re) using a C# switch
   //         expression with relational patterns (< 2300, <= 4000, _).

   // Step 3: Loop through the test array and print each Reynolds number alongside
   //         its classified flow regime.


Exercise 18: Iterative Root Approximation with ``while`` and Convergence Guards
-------------------------------------------------------------------------------

Implement Newton's iteration :math:`x_{k+1} = \frac{1}{2}\left(x_k + \frac{S}{x_k}\right)`
to compute :math:`\sqrt{S}` for :math:`S = 53.0` starting from :math:`x_0 = 7.0`.
Use a ``while`` loop guarded by both a relative error tolerance
:math:`|x_{k+1} - x_k| / |x_{k+1}| < 10^{-12}` and a hard cap of ``maxIter = 50``,
printing the iteration count and final residual :math:`|x^2 - S|`.

Exercise 19: Nested Loops for Matrix Multiplication and Trace (Guided)
----------------------------------------------------------------------

Implement dense matrix-matrix multiplication :math:`C = AB` for two
:math:`4 \times 4` 2D arrays using triple-nested ``for`` loops, and compute
the trace :math:`\text{tr}(C) = \sum_{i=0}^{3} C_{ii}`.


.. code-block:: csharp

   // Step 1: Initialize two 4x4 double[,] matrices A and B with known entries.

   // Step 2: Allocate a 4x4 result array double[,] C = new double[4, 4].

   // Step 3: Write three nested for-loops (i, k, j) to accumulate C[i, j] += A[i, k] * B[k, j],
   //         ordering the loops (i, k, j) for cache-friendly row access.

   // Step 4: Loop over the diagonal indices to sum C[i, i] and print both matrix C
   //         and its trace.


Exercise 20: Combined Flow Control — Prime Sieve and Twin Prime Search
----------------------------------------------------------------------

Using boolean arrays, ``for`` loops, and conditional branching, implement the
Sieve of Eratosthenes to find all prime numbers up to :math:`N = 10\,000`.
Count the total number of primes found, identify all twin prime pairs
:math:`(p, p + 2)` below :math:`10\,000`, and print the largest twin prime pair.


Exercises: Basic Operations and Syntax
======================================

These exercises test your understanding of C# primitive and derived types,
value versus reference semantics, operators and expressions, collections
and LINQ, and algorithm flow control covered in Chapter 2.

Exercise 1: Primitive Numeric Types and Precision Limits (Guided)
-----------------------------------------------------------------

Scientific computing relies on choosing appropriate numeric representations
to balance memory footprint against floating-point precision. Compare
``float``, ``double``, and ``decimal`` when accumulating small increments.


.. math::

   S = \sum_{k=1}^{10\,000} 0.0001 = 1.0



.. code-block:: csharp

   // Step 1: Declare three accumulator variables initialized to zero:
   //         float sumFloat = 0f, double sumDouble = 0.0, decimal sumDecimal = 0m.

   // Step 2: Loop 10,000 times, adding 0.0001f to sumFloat, 0.0001 to sumDouble,
   //         and 0.0001m to sumDecimal on each iteration.

   // Step 3: Compute the absolute error |S - 1| for each type and print all
   //         three results using Console.WriteLine to compare rounding drift.


Exercise 2: Integer Overflow and Checked Arithmetic
---------------------------------------------------

Declare a 32-bit signed integer ``int n = 2_000_000_000`` and compute
``n * 2`` first in an unchecked context and then inside a ``checked { ... }``
block. Explain why silent wrap-around occurs in unchecked integer arithmetic
and demonstrate how switching to ``long`` avoids the overflow.

Exercise 3: Inbuilt Derived Types — Strings, Tuples, and Arrays (Guided)
------------------------------------------------------------------------

Practice working with C# derived types commonly used to package solver
metadata, multi-value outputs, and tabular grid coordinates.


.. code-block:: csharp

   // Step 1: Create a 1D double array 'nodes' of length 5 representing spatial
   //         grid points on [0.0, 1.0].

   // Step 2: Define a named tuple (double Min, double Max, double Step) that
   //         stores the minimum node, maximum node, and uniform grid spacing.

   // Step 3: Format a summary string using string interpolation ($"...") that
   //         reports the grid bounds and spacing to four decimal places.

   // Step 4: Print the formatted summary string to the console.


Exercise 4: Nullable Value Types and Safe Defaults
--------------------------------------------------

In numerical parameter configurations, optional tolerances or iteration caps
may be left unspecified (``null``). Declare ``double? customTol = null`` and
``int? maxIter = 500``, then use the null-coalescing operator (``??``) to
resolve effective solver settings defaulting to ``1e-8`` and ``1000``.

Exercise 5: Value Types vs. Reference Types in Method Calls (Guided)
--------------------------------------------------------------------

Verify how C# passes value types (``double``, ``struct``) versus reference
types (``double[]``) into helper functions, and observe when mutations persist
back to the caller.


.. code-block:: csharp

   // Step 1: Initialize a scalar double 'alpha = 5.0' and a 3-element array
   //         'double[] vec = { 1.0, 2.0, 3.0 }'.

   // Step 2: Write a local helper function ModifyData(double x, double[] arr)
   //         that sets x = 99.0 and arr[0] = 99.0 inside its body.

   // Step 3: Invoke ModifyData(alpha, vec) and print both 'alpha' and 'vec[0]'
   //         after the call to verify which variable changed.

   // Step 4: Add a second overload using the 'ref' keyword on the double parameter
   //         and verify that 'alpha' is now updated in the caller scope.


Exercise 6: Custom Struct vs. Class for 3D Coordinate Points
------------------------------------------------------------

Define a lightweight ``struct Point3D`` and a ``class Node3D``, each storing
``X``, ``Y``, and ``Z`` double fields. Create two instances of each, assign
``p2 = p1`` and ``n2 = n1``, modify ``X`` on ``p2`` and ``n2``, and print
``p1.X`` and ``n1.X`` to demonstrate stack-copy versus heap-reference aliasing.

Exercise 7: Variable Declaration, Type Inference (``var``), and Constants
-------------------------------------------------------------------------

Write a short routine calculating the Reynolds number
:math:`Re = \frac{\rho v D}{\mu}` for fluid flow in a pipe. Use ``const double``
for physical constants, explicit types for uninitialized variables, and ``var``
where the right-hand side type is unambiguous.

Exercise 8: Array Cloning vs. Reference Assignment (Guided)
-----------------------------------------------------------

Avoid accidental state corruption when saving a baseline state vector prior
to an iterative solver update.


.. code-block:: csharp

   // Step 1: Create 'double[] u0 = { 10.0, 20.0, 30.0, 40.0 }'.

   // Step 2: Assign 'double[] alias = u0' and create an independent copy
   //         'double[] backup = (double[])u0.Clone()'.

   // Step 3: Scale every element of 'u0' by 0.5 in place.

   // Step 4: Print elements of 'u0', 'alias', and 'backup' to confirm that
   //         'backup' preserved the original values while 'alias' changed.


Exercise 9: Integer Division Trap vs. Floating-Point Promotion
--------------------------------------------------------------

Evaluate the mathematical expression :math:`f(n) = \frac{1}{2} + \frac{3}{4}n`
for :math:`n = 5` in C#. First write it using integer literals ``1 / 2 + 3 / 4 * n``
and observe the erroneous output, then fix it using floating-point promotion
and verify the exact result :math:`4.25`.

Exercise 10: Compound Assignment, Increment, and Ternary Expressions (Guided)
-----------------------------------------------------------------------------

Use concise C# expressions to implement step-size clamping and adaptive
damping updates inside a numerical iteration.


.. code-block:: csharp

   // Step 1: Initialize step size 'double h = 0.05', minimum bound 'hMin = 1e-4',
   //         and maximum bound 'hMax = 0.1'.

   // Step 2: Use compound multiplication (*=) to double 'h', then use nested ternary
   //         operators (? :) to clamp 'h' strictly within [hMin, hMax].

   // Step 3: Compare the pre-increment (++iter) and post-increment (iter++)
   //         values when logging an iteration counter starting at 0.


Exercise 11: Bitwise Flags and Boolean Short-Circuit Evaluation
---------------------------------------------------------------

Write a safe array-bounds check ``if (index >= 0 && index < data.Length && data[index] > tol)``
and explain why short-circuit evaluation (``&&``) prevents an
``IndexOutOfRangeException`` when ``index = -1``, whereas non-short-circuiting
``&`` would fail.

Exercise 12: Evaluating Polynomials via Horner's Expression
-----------------------------------------------------------

Evaluate :math:`P(x) = 3x^4 - 5x^3 + 2x^2 - 7x + 9` at :math:`x = 1.75` using
nested parenthesized expressions (Horner's scheme) rather than repeated calls
to ``Math.Pow``, and verify that both forms agree to machine precision while
counting how many multiplications are saved.

Exercise 13: Collections — ``List<T>`` vs. ``Dictionary<TKey, TValue>`` (Guided)
--------------------------------------------------------------------------------

Store sparse residual histories and named physical material properties using
appropriate generic collections from ``System.Collections.Generic``.


.. code-block:: csharp

   // Step 1: Create a List<double> named 'residuals' and append five decreasing
   //         error values: 1.0, 2.5e-1, 4.1e-3, 8.9e-6, 1.2e-9.

   // Step 2: Create a Dictionary<string, double> named 'fluidProps' mapping
   //         "Density" -> 998.2, "Viscosity" -> 1.002e-3, and "SpecificHeat" -> 4184.0.

   // Step 3: Safely look up "ThermalConductivity" using TryGetValue with a fallback
   //         default of 0.606, and print the final residual from 'residuals'.


Exercise 14: LINQ Query Pipeline for Filtering and Transforming Data
--------------------------------------------------------------------

Given an array of 20 experimental temperature readings in Celsius, write a
fluent LINQ chain (``Where``, ``Select``, ``OrderByDescending``, ``Average``)
that filters out sensor outliers outside :math:`[15^\circ\text{C}, 45^\circ\text{C}]`,
converts valid readings to Kelvin (:math:`T_K = T_C + 273.15`), and computes
the mean Kelvin temperature.

Exercise 15: Demonstrating LINQ Deferred Execution (Guided)
-----------------------------------------------------------

Observe how a LINQ query stores execution logic rather than materialized data
until enumerated, and compare it against eager materialization via ``ToList()``.


.. code-block:: csharp

   // Step 1: Initialize a List<double> 'values = new List<double> { 1.0, 2.0, 3.0, 4.0 }'.

   // Step 2: Define a LINQ query 'var squares = values.Select(x => x * x);' without
   //         calling ToList() or ToArray().

   // Step 3: Append 5.0 to 'values', then iterate over 'squares' with a foreach loop
   //         and observe whether 25.0 appears in the output.

   // Step 4: Repeat the test after calling .ToList() immediately on the query and
   //         explain the difference in behavior.


Exercise 16: Performance Benchmark — LINQ vs. Raw Loops
-------------------------------------------------------

Generate a ``double[]`` of :math:`1\,000\,000` elements and compute the Euclidean
norm :math:`\|x\|_2 = \sqrt{\sum_{i=0}^{N-1} x_i^2}` using (a) LINQ
``Math.Sqrt(x.Select(v => v * v).Sum())`` and (b) a standard ``for`` loop.
Measure elapsed milliseconds using ``System.Diagnostics.Stopwatch`` over 20
runs and explain why tight loops outperform LINQ in hot numerical kernels.

Exercise 17: Conditional Branching and Switch Expressions (Guided)
------------------------------------------------------------------

Classify flow regimes in a circular pipe based on the dimensionless Reynolds
number :math:`Re` using both ``if-else if-else`` blocks and a modern C#
``switch`` expression with relational patterns.


.. math::

   \text{Regime}(Re) = \begin{cases}
   \text{Laminar}, & Re < 2300 \\
   \text{Transitional}, & 2300 \le Re \le 4000 \\
   \text{Turbulent}, & Re > 4000
   \end{cases}



.. code-block:: csharp

   // Step 1: Define an array of test Reynolds numbers: { 850.0, 2300.0, 3100.0, 12500.0 }.

   // Step 2: Write a helper function ClassifyFlow(double re) using a C# switch
   //         expression with relational patterns (< 2300, <= 4000, _).

   // Step 3: Loop through the test array and print each Reynolds number alongside
   //         its classified flow regime.


Exercise 18: Iterative Root Approximation with ``while`` and Convergence Guards
-------------------------------------------------------------------------------

Implement Newton's iteration :math:`x_{k+1} = \frac{1}{2}\left(x_k + \frac{S}{x_k}\right)`
to compute :math:`\sqrt{S}` for :math:`S = 53.0` starting from :math:`x_0 = 7.0`.
Use a ``while`` loop guarded by both a relative error tolerance
:math:`|x_{k+1} - x_k| / |x_{k+1}| < 10^{-12}` and a hard cap of ``maxIter = 50``,
printing the iteration count and final residual :math:`|x^2 - S|`.

Exercise 19: Nested Loops for Matrix Multiplication and Trace (Guided)
----------------------------------------------------------------------

Implement dense matrix-matrix multiplication :math:`C = AB` for two
:math:`4 \times 4` 2D arrays using triple-nested ``for`` loops, and compute
the trace :math:`\text{tr}(C) = \sum_{i=0}^{3} C_{ii}`.


.. code-block:: csharp

   // Step 1: Initialize two 4x4 double[,] matrices A and B with known entries.

   // Step 2: Allocate a 4x4 result array double[,] C = new double[4, 4].

   // Step 3: Write three nested for-loops (i, k, j) to accumulate C[i, j] += A[i, k] * B[k, j],
   //         ordering the loops (i, k, j) for cache-friendly row access.

   // Step 4: Loop over the diagonal indices to sum C[i, i] and print both matrix C
   //         and its trace.


Exercise 20: Combined Flow Control — Prime Sieve and Twin Prime Search
----------------------------------------------------------------------

Using boolean arrays, ``for`` loops, and conditional branching, implement the
Sieve of Eratosthenes to find all prime numbers up to :math:`N = 10\,000`.
Count the total number of primes found, identify all twin prime pairs
:math:`(p, p + 2)` below :math:`10\,000`, and print the largest twin prime pair.


Exercises: Basic Operations and Syntax
======================================

These exercises test your understanding of C# primitive and derived types,
value versus reference semantics, operators and expressions, collections
and LINQ, and algorithm flow control covered in Chapter 2.

Exercise 1: Primitive Numeric Types and Precision Limits (Guided)
-----------------------------------------------------------------

Scientific computing relies on choosing appropriate numeric representations
to balance memory footprint against floating-point precision. Compare
``float``, ``double``, and ``decimal`` when accumulating small increments.


.. math::

   S = \sum_{k=1}^{10\,000} 0.0001 = 1.0



.. code-block:: csharp

   // Step 1: Declare three accumulator variables initialized to zero:
   //         float sumFloat = 0f, double sumDouble = 0.0, decimal sumDecimal = 0m.

   // Step 2: Loop 10,000 times, adding 0.0001f to sumFloat, 0.0001 to sumDouble,
   //         and 0.0001m to sumDecimal on each iteration.

   // Step 3: Compute the absolute error |S - 1| for each type and print all
   //         three results using Console.WriteLine to compare rounding drift.


Exercise 2: Integer Overflow and Checked Arithmetic
---------------------------------------------------

Declare a 32-bit signed integer ``int n = 2_000_000_000`` and compute
``n * 2`` first in an unchecked context and then inside a ``checked { ... }``
block. Explain why silent wrap-around occurs in unchecked integer arithmetic
and demonstrate how switching to ``long`` avoids the overflow.

Exercise 3: Inbuilt Derived Types — Strings, Tuples, and Arrays (Guided)
------------------------------------------------------------------------

Practice working with C# derived types commonly used to package solver
metadata, multi-value outputs, and tabular grid coordinates.


.. code-block:: csharp

   // Step 1: Create a 1D double array 'nodes' of length 5 representing spatial
   //         grid points on [0.0, 1.0].

   // Step 2: Define a named tuple (double Min, double Max, double Step) that
   //         stores the minimum node, maximum node, and uniform grid spacing.

   // Step 3: Format a summary string using string interpolation ($"...") that
   //         reports the grid bounds and spacing to four decimal places.

   // Step 4: Print the formatted summary string to the console.


Exercise 4: Nullable Value Types and Safe Defaults
--------------------------------------------------

In numerical parameter configurations, optional tolerances or iteration caps
may be left unspecified (``null``). Declare ``double? customTol = null`` and
``int? maxIter = 500``, then use the null-coalescing operator (``??``) to
resolve effective solver settings defaulting to ``1e-8`` and ``1000``.

Exercise 5: Value Types vs. Reference Types in Method Calls (Guided)
--------------------------------------------------------------------

Verify how C# passes value types (``double``, ``struct``) versus reference
types (``double[]``) into helper functions, and observe when mutations persist
back to the caller.


.. code-block:: csharp

   // Step 1: Initialize a scalar double 'alpha = 5.0' and a 3-element array
   //         'double[] vec = { 1.0, 2.0, 3.0 }'.

   // Step 2: Write a local helper function ModifyData(double x, double[] arr)
   //         that sets x = 99.0 and arr[0] = 99.0 inside its body.

   // Step 3: Invoke ModifyData(alpha, vec) and print both 'alpha' and 'vec[0]'
   //         after the call to verify which variable changed.

   // Step 4: Add a second overload using the 'ref' keyword on the double parameter
   //         and verify that 'alpha' is now updated in the caller scope.


Exercise 6: Custom Struct vs. Class for 3D Coordinate Points
------------------------------------------------------------

Define a lightweight ``struct Point3D`` and a ``class Node3D``, each storing
``X``, ``Y``, and ``Z`` double fields. Create two instances of each, assign
``p2 = p1`` and ``n2 = n1``, modify ``X`` on ``p2`` and ``n2``, and print
``p1.X`` and ``n1.X`` to demonstrate stack-copy versus heap-reference aliasing.

Exercise 7: Variable Declaration, Type Inference (``var``), and Constants
-------------------------------------------------------------------------

Write a short routine calculating the Reynolds number
:math:`Re = \frac{\rho v D}{\mu}` for fluid flow in a pipe. Use ``const double``
for physical constants, explicit types for uninitialized variables, and ``var``
where the right-hand side type is unambiguous.

Exercise 8: Array Cloning vs. Reference Assignment (Guided)
-----------------------------------------------------------

Avoid accidental state corruption when saving a baseline state vector prior
to an iterative solver update.


.. code-block:: csharp

   // Step 1: Create 'double[] u0 = { 10.0, 20.0, 30.0, 40.0 }'.

   // Step 2: Assign 'double[] alias = u0' and create an independent copy
   //         'double[] backup = (double[])u0.Clone()'.

   // Step 3: Scale every element of 'u0' by 0.5 in place.

   // Step 4: Print elements of 'u0', 'alias', and 'backup' to confirm that
   //         'backup' preserved the original values while 'alias' changed.


Exercise 9: Integer Division Trap vs. Floating-Point Promotion
--------------------------------------------------------------

Evaluate the mathematical expression :math:`f(n) = \frac{1}{2} + \frac{3}{4}n`
for :math:`n = 5` in C#. First write it using integer literals ``1 / 2 + 3 / 4 * n``
and observe the erroneous output, then fix it using floating-point promotion
and verify the exact result :math:`4.25`.

Exercise 10: Compound Assignment, Increment, and Ternary Expressions (Guided)
-----------------------------------------------------------------------------

Use concise C# expressions to implement step-size clamping and adaptive
damping updates inside a numerical iteration.


.. code-block:: csharp

   // Step 1: Initialize step size 'double h = 0.05', minimum bound 'hMin = 1e-4',
   //         and maximum bound 'hMax = 0.1'.

   // Step 2: Use compound multiplication (*=) to double 'h', then use nested ternary
   //         operators (? :) to clamp 'h' strictly within [hMin, hMax].

   // Step 3: Compare the pre-increment (++iter) and post-increment (iter++)
   //         values when logging an iteration counter starting at 0.


Exercise 11: Bitwise Flags and Boolean Short-Circuit Evaluation
---------------------------------------------------------------

Write a safe array-bounds check ``if (index >= 0 && index < data.Length && data[index] > tol)``
and explain why short-circuit evaluation (``&&``) prevents an
``IndexOutOfRangeException`` when ``index = -1``, whereas non-short-circuiting
``&`` would fail.

Exercise 12: Evaluating Polynomials via Horner's Expression
-----------------------------------------------------------

Evaluate :math:`P(x) = 3x^4 - 5x^3 + 2x^2 - 7x + 9` at :math:`x = 1.75` using
nested parenthesized expressions (Horner's scheme) rather than repeated calls
to ``Math.Pow``, and verify that both forms agree to machine precision while
counting how many multiplications are saved.

Exercise 13: Collections — ``List<T>`` vs. ``Dictionary<TKey, TValue>`` (Guided)
--------------------------------------------------------------------------------

Store sparse residual histories and named physical material properties using
appropriate generic collections from ``System.Collections.Generic``.


.. code-block:: csharp

   // Step 1: Create a List<double> named 'residuals' and append five decreasing
   //         error values: 1.0, 2.5e-1, 4.1e-3, 8.9e-6, 1.2e-9.

   // Step 2: Create a Dictionary<string, double> named 'fluidProps' mapping
   //         "Density" -> 998.2, "Viscosity" -> 1.002e-3, and "SpecificHeat" -> 4184.0.

   // Step 3: Safely look up "ThermalConductivity" using TryGetValue with a fallback
   //         default of 0.606, and print the final residual from 'residuals'.


Exercise 14: LINQ Query Pipeline for Filtering and Transforming Data
--------------------------------------------------------------------

Given an array of 20 experimental temperature readings in Celsius, write a
fluent LINQ chain (``Where``, ``Select``, ``OrderByDescending``, ``Average``)
that filters out sensor outliers outside :math:`[15^\circ\text{C}, 45^\circ\text{C}]`,
converts valid readings to Kelvin (:math:`T_K = T_C + 273.15`), and computes
the mean Kelvin temperature.

Exercise 15: Demonstrating LINQ Deferred Execution (Guided)
-----------------------------------------------------------

Observe how a LINQ query stores execution logic rather than materialized data
until enumerated, and compare it against eager materialization via ``ToList()``.


.. code-block:: csharp

   // Step 1: Initialize a List<double> 'values = new List<double> { 1.0, 2.0, 3.0, 4.0 }'.

   // Step 2: Define a LINQ query 'var squares = values.Select(x => x * x);' without
   //         calling ToList() or ToArray().

   // Step 3: Append 5.0 to 'values', then iterate over 'squares' with a foreach loop
   //         and observe whether 25.0 appears in the output.

   // Step 4: Repeat the test after calling .ToList() immediately on the query and
   //         explain the difference in behavior.


Exercise 16: Performance Benchmark — LINQ vs. Raw Loops
-------------------------------------------------------

Generate a ``double[]`` of :math:`1\,000\,000` elements and compute the Euclidean
norm :math:`\|x\|_2 = \sqrt{\sum_{i=0}^{N-1} x_i^2}` using (a) LINQ
``Math.Sqrt(x.Select(v => v * v).Sum())`` and (b) a standard ``for`` loop.
Measure elapsed milliseconds using ``System.Diagnostics.Stopwatch`` over 20
runs and explain why tight loops outperform LINQ in hot numerical kernels.

Exercise 17: Conditional Branching and Switch Expressions (Guided)
------------------------------------------------------------------

Classify flow regimes in a circular pipe based on the dimensionless Reynolds
number :math:`Re` using both ``if-else if-else`` blocks and a modern C#
``switch`` expression with relational patterns.


.. math::

   \text{Regime}(Re) = \begin{cases}
   \text{Laminar}, & Re < 2300 \\
   \text{Transitional}, & 2300 \le Re \le 4000 \\
   \text{Turbulent}, & Re > 4000
   \end{cases}



.. code-block:: csharp

   // Step 1: Define an array of test Reynolds numbers: { 850.0, 2300.0, 3100.0, 12500.0 }.

   // Step 2: Write a helper function ClassifyFlow(double re) using a C# switch
   //         expression with relational patterns (< 2300, <= 4000, _).

   // Step 3: Loop through the test array and print each Reynolds number alongside
   //         its classified flow regime.


Exercise 18: Iterative Root Approximation with ``while`` and Convergence Guards
-------------------------------------------------------------------------------

Implement Newton's iteration :math:`x_{k+1} = \frac{1}{2}\left(x_k + \frac{S}{x_k}\right)`
to compute :math:`\sqrt{S}` for :math:`S = 53.0` starting from :math:`x_0 = 7.0`.
Use a ``while`` loop guarded by both a relative error tolerance
:math:`|x_{k+1} - x_k| / |x_{k+1}| < 10^{-12}` and a hard cap of ``maxIter = 50``,
printing the iteration count and final residual :math:`|x^2 - S|`.

Exercise 19: Nested Loops for Matrix Multiplication and Trace (Guided)
----------------------------------------------------------------------

Implement dense matrix-matrix multiplication :math:`C = AB` for two
:math:`4 \times 4` 2D arrays using triple-nested ``for`` loops, and compute
the trace :math:`\text{tr}(C) = \sum_{i=0}^{3} C_{ii}`.


.. code-block:: csharp

   // Step 1: Initialize two 4x4 double[,] matrices A and B with known entries.

   // Step 2: Allocate a 4x4 result array double[,] C = new double[4, 4].

   // Step 3: Write three nested for-loops (i, k, j) to accumulate C[i, j] += A[i, k] * B[k, j],
   //         ordering the loops (i, k, j) for cache-friendly row access.

   // Step 4: Loop over the diagonal indices to sum C[i, i] and print both matrix C
   //         and its trace.


Exercise 20: Combined Flow Control — Prime Sieve and Twin Prime Search
----------------------------------------------------------------------

Using boolean arrays, ``for`` loops, and conditional branching, implement the
Sieve of Eratosthenes to find all prime numbers up to :math:`N = 10\,000`.
Count the total number of primes found, identify all twin prime pairs
:math:`(p, p + 2)` below :math:`10\,000`, and print the largest twin prime pair.


Exercises: Basic Operations and Syntax
======================================

These exercises test your understanding of C# primitive and derived types,
value versus reference semantics, operators and expressions, collections
and LINQ, and algorithm flow control covered in Chapter 2.

Exercise 1: Primitive Numeric Types and Precision Limits (Guided)
-----------------------------------------------------------------

Scientific computing relies on choosing appropriate numeric representations
to balance memory footprint against floating-point precision. Compare
``float``, ``double``, and ``decimal`` when accumulating small increments.


.. math::

   S = \sum_{k=1}^{10\,000} 0.0001 = 1.0



.. code-block:: csharp

   // Step 1: Declare three accumulator variables initialized to zero:
   //         float sumFloat = 0f, double sumDouble = 0.0, decimal sumDecimal = 0m.

   // Step 2: Loop 10,000 times, adding 0.0001f to sumFloat, 0.0001 to sumDouble,
   //         and 0.0001m to sumDecimal on each iteration.

   // Step 3: Compute the absolute error |S - 1| for each type and print all
   //         three results using Console.WriteLine to compare rounding drift.


Exercise 2: Integer Overflow and Checked Arithmetic
---------------------------------------------------

Declare a 32-bit signed integer ``int n = 2_000_000_000`` and compute
``n * 2`` first in an unchecked context and then inside a ``checked { ... }``
block. Explain why silent wrap-around occurs in unchecked integer arithmetic
and demonstrate how switching to ``long`` avoids the overflow.

Exercise 3: Inbuilt Derived Types — Strings, Tuples, and Arrays (Guided)
------------------------------------------------------------------------

Practice working with C# derived types commonly used to package solver
metadata, multi-value outputs, and tabular grid coordinates.


.. code-block:: csharp

   // Step 1: Create a 1D double array 'nodes' of length 5 representing spatial
   //         grid points on [0.0, 1.0].

   // Step 2: Define a named tuple (double Min, double Max, double Step) that
   //         stores the minimum node, maximum node, and uniform grid spacing.

   // Step 3: Format a summary string using string interpolation ($"...") that
   //         reports the grid bounds and spacing to four decimal places.

   // Step 4: Print the formatted summary string to the console.


Exercise 4: Nullable Value Types and Safe Defaults
--------------------------------------------------

In numerical parameter configurations, optional tolerances or iteration caps
may be left unspecified (``null``). Declare ``double? customTol = null`` and
``int? maxIter = 500``, then use the null-coalescing operator (``??``) to
resolve effective solver settings defaulting to ``1e-8`` and ``1000``.

Exercise 5: Value Types vs. Reference Types in Method Calls (Guided)
--------------------------------------------------------------------

Verify how C# passes value types (``double``, ``struct``) versus reference
types (``double[]``) into helper functions, and observe when mutations persist
back to the caller.


.. code-block:: csharp

   // Step 1: Initialize a scalar double 'alpha = 5.0' and a 3-element array
   //         'double[] vec = { 1.0, 2.0, 3.0 }'.

   // Step 2: Write a local helper function ModifyData(double x, double[] arr)
   //         that sets x = 99.0 and arr[0] = 99.0 inside its body.

   // Step 3: Invoke ModifyData(alpha, vec) and print both 'alpha' and 'vec[0]'
   //         after the call to verify which variable changed.

   // Step 4: Add a second overload using the 'ref' keyword on the double parameter
   //         and verify that 'alpha' is now updated in the caller scope.


Exercise 6: Custom Struct vs. Class for 3D Coordinate Points
------------------------------------------------------------

Define a lightweight ``struct Point3D`` and a ``class Node3D``, each storing
``X``, ``Y``, and ``Z`` double fields. Create two instances of each, assign
``p2 = p1`` and ``n2 = n1``, modify ``X`` on ``p2`` and ``n2``, and print
``p1.X`` and ``n1.X`` to demonstrate stack-copy versus heap-reference aliasing.

Exercise 7: Variable Declaration, Type Inference (``var``), and Constants
-------------------------------------------------------------------------

Write a short routine calculating the Reynolds number
:math:`Re = \frac{\rho v D}{\mu}` for fluid flow in a pipe. Use ``const double``
for physical constants, explicit types for uninitialized variables, and ``var``
where the right-hand side type is unambiguous.

Exercise 8: Array Cloning vs. Reference Assignment (Guided)
-----------------------------------------------------------

Avoid accidental state corruption when saving a baseline state vector prior
to an iterative solver update.


.. code-block:: csharp

   // Step 1: Create 'double[] u0 = { 10.0, 20.0, 30.0, 40.0 }'.

   // Step 2: Assign 'double[] alias = u0' and create an independent copy
   //         'double[] backup = (double[])u0.Clone()'.

   // Step 3: Scale every element of 'u0' by 0.5 in place.

   // Step 4: Print elements of 'u0', 'alias', and 'backup' to confirm that
   //         'backup' preserved the original values while 'alias' changed.


Exercise 9: Integer Division Trap vs. Floating-Point Promotion
--------------------------------------------------------------

Evaluate the mathematical expression :math:`f(n) = \frac{1}{2} + \frac{3}{4}n`
for :math:`n = 5` in C#. First write it using integer literals ``1 / 2 + 3 / 4 * n``
and observe the erroneous output, then fix it using floating-point promotion
and verify the exact result :math:`4.25`.

Exercise 10: Compound Assignment, Increment, and Ternary Expressions (Guided)
-----------------------------------------------------------------------------

Use concise C# expressions to implement step-size clamping and adaptive
damping updates inside a numerical iteration.


.. code-block:: csharp

   // Step 1: Initialize step size 'double h = 0.05', minimum bound 'hMin = 1e-4',
   //         and maximum bound 'hMax = 0.1'.

   // Step 2: Use compound multiplication (*=) to double 'h', then use nested ternary
   //         operators (? :) to clamp 'h' strictly within [hMin, hMax].

   // Step 3: Compare the pre-increment (++iter) and post-increment (iter++)
   //         values when logging an iteration counter starting at 0.


Exercise 11: Bitwise Flags and Boolean Short-Circuit Evaluation
---------------------------------------------------------------

Write a safe array-bounds check ``if (index >= 0 && index < data.Length && data[index] > tol)``
and explain why short-circuit evaluation (``&&``) prevents an
``IndexOutOfRangeException`` when ``index = -1``, whereas non-short-circuiting
``&`` would fail.

Exercise 12: Evaluating Polynomials via Horner's Expression
-----------------------------------------------------------

Evaluate :math:`P(x) = 3x^4 - 5x^3 + 2x^2 - 7x + 9` at :math:`x = 1.75` using
nested parenthesized expressions (Horner's scheme) rather than repeated calls
to ``Math.Pow``, and verify that both forms agree to machine precision while
counting how many multiplications are saved.

Exercise 13: Collections — ``List<T>`` vs. ``Dictionary<TKey, TValue>`` (Guided)
--------------------------------------------------------------------------------

Store sparse residual histories and named physical material properties using
appropriate generic collections from ``System.Collections.Generic``.


.. code-block:: csharp

   // Step 1: Create a List<double> named 'residuals' and append five decreasing
   //         error values: 1.0, 2.5e-1, 4.1e-3, 8.9e-6, 1.2e-9.

   // Step 2: Create a Dictionary<string, double> named 'fluidProps' mapping
   //         "Density" -> 998.2, "Viscosity" -> 1.002e-3, and "SpecificHeat" -> 4184.0.

   // Step 3: Safely look up "ThermalConductivity" using TryGetValue with a fallback
   //         default of 0.606, and print the final residual from 'residuals'.


Exercise 14: LINQ Query Pipeline for Filtering and Transforming Data
--------------------------------------------------------------------

Given an array of 20 experimental temperature readings in Celsius, write a
fluent LINQ chain (``Where``, ``Select``, ``OrderByDescending``, ``Average``)
that filters out sensor outliers outside :math:`[15^\circ\text{C}, 45^\circ\text{C}]`,
converts valid readings to Kelvin (:math:`T_K = T_C + 273.15`), and computes
the mean Kelvin temperature.

Exercise 15: Demonstrating LINQ Deferred Execution (Guided)
-----------------------------------------------------------

Observe how a LINQ query stores execution logic rather than materialized data
until enumerated, and compare it against eager materialization via ``ToList()``.


.. code-block:: csharp

   // Step 1: Initialize a List<double> 'values = new List<double> { 1.0, 2.0, 3.0, 4.0 }'.

   // Step 2: Define a LINQ query 'var squares = values.Select(x => x * x);' without
   //         calling ToList() or ToArray().

   // Step 3: Append 5.0 to 'values', then iterate over 'squares' with a foreach loop
   //         and observe whether 25.0 appears in the output.

   // Step 4: Repeat the test after calling .ToList() immediately on the query and
   //         explain the difference in behavior.


Exercise 16: Performance Benchmark — LINQ vs. Raw Loops
-------------------------------------------------------

Generate a ``double[]`` of :math:`1\,000\,000` elements and compute the Euclidean
norm :math:`\|x\|_2 = \sqrt{\sum_{i=0}^{N-1} x_i^2}` using (a) LINQ
``Math.Sqrt(x.Select(v => v * v).Sum())`` and (b) a standard ``for`` loop.
Measure elapsed milliseconds using ``System.Diagnostics.Stopwatch`` over 20
runs and explain why tight loops outperform LINQ in hot numerical kernels.

Exercise 17: Conditional Branching and Switch Expressions (Guided)
------------------------------------------------------------------

Classify flow regimes in a circular pipe based on the dimensionless Reynolds
number :math:`Re` using both ``if-else if-else`` blocks and a modern C#
``switch`` expression with relational patterns.


.. math::

   \text{Regime}(Re) = \begin{cases}
   \text{Laminar}, & Re < 2300 \\
   \text{Transitional}, & 2300 \le Re \le 4000 \\
   \text{Turbulent}, & Re > 4000
   \end{cases}



.. code-block:: csharp

   // Step 1: Define an array of test Reynolds numbers: { 850.0, 2300.0, 3100.0, 12500.0 }.

   // Step 2: Write a helper function ClassifyFlow(double re) using a C# switch
   //         expression with relational patterns (< 2300, <= 4000, _).

   // Step 3: Loop through the test array and print each Reynolds number alongside
   //         its classified flow regime.


Exercise 18: Iterative Root Approximation with ``while`` and Convergence Guards
-------------------------------------------------------------------------------

Implement Newton's iteration :math:`x_{k+1} = \frac{1}{2}\left(x_k + \frac{S}{x_k}\right)`
to compute :math:`\sqrt{S}` for :math:`S = 53.0` starting from :math:`x_0 = 7.0`.
Use a ``while`` loop guarded by both a relative error tolerance
:math:`|x_{k+1} - x_k| / |x_{k+1}| < 10^{-12}` and a hard cap of ``maxIter = 50``,
printing the iteration count and final residual :math:`|x^2 - S|`.

Exercise 19: Nested Loops for Matrix Multiplication and Trace (Guided)
----------------------------------------------------------------------

Implement dense matrix-matrix multiplication :math:`C = AB` for two
:math:`4 \times 4` 2D arrays using triple-nested ``for`` loops, and compute
the trace :math:`\text{tr}(C) = \sum_{i=0}^{3} C_{ii}`.


.. code-block:: csharp

   // Step 1: Initialize two 4x4 double[,] matrices A and B with known entries.

   // Step 2: Allocate a 4x4 result array double[,] C = new double[4, 4].

   // Step 3: Write three nested for-loops (i, k, j) to accumulate C[i, j] += A[i, k] * B[k, j],
   //         ordering the loops (i, k, j) for cache-friendly row access.

   // Step 4: Loop over the diagonal indices to sum C[i, i] and print both matrix C
   //         and its trace.


Exercise 20: Combined Flow Control — Prime Sieve and Twin Prime Search
----------------------------------------------------------------------

Using boolean arrays, ``for`` loops, and conditional branching, implement the
Sieve of Eratosthenes to find all prime numbers up to :math:`N = 10\,000`.
Count the total number of primes found, identify all twin prime pairs
:math:`(p, p + 2)` below :math:`10\,000`, and print the largest twin prime pair.


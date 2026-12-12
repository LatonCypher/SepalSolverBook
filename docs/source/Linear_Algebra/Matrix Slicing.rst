Matrix Slicing
==============

Matrix Slicing(Extracting Parts of Matrix)
Matrix can be indexed to extract/set a single element, a row, a column, or a submatrix. 


Extracting/Setting part of a Vector
-----------------------------------


.. code-block:: csharp

   // A Vector can be indexed with one index
   RowVec R1 = Rand(4);
   Console.WriteLine($"R1 = {R1}");
   Console.WriteLine($"R1[2] = {R1[2]}");


   ColVec C1 = Rand(8);
   Console.WriteLine($"C1 = {C1}");
   Console.WriteLine($"C1[5] = {C1[5]}");




Ouput


.. terminal::

   R1 = 
      0.6790    0.6660    0.0531    0.7459
   
   R1[2] = 0.05308538888655623
   C1 = 
      0.2056
      0.9002
      0.2365
      0.2476
      0.3389
      0.6648
      0.2473
      0.2286
   
   C1[5] = 0.6647780482441832

Extracting part of a Matrix
---------------------------

.. code-block:: csharp

   Matrix A = new double[,]
   {
       { 8,    1,    6,    1,  16 },
       { 3,    5,    6,    2,  15 },
       { 4,    7,    2,    1,  14 }
   };

   //Print the matrix
   Console.WriteLine($"A = {A}");

       // Extract single element using subscript
       Console.WriteLine($"A[1,2] = {A[1, 2]}");

       //  Extract single element using index
       Console.WriteLine($"A[5] = {A[5]}");

   //  Extract multiple elements using index
   Console.WriteLine($"A[2..5] = {A[2..5]}");

   //  Extract multiple elements using subscript along a row
   Console.WriteLine($"A[1, 2..4] = {A[1, 2..4]}");

   //  Extract multiple elements using subscript along a col
   Console.WriteLine($"A[0..3, 3] = {A[0..3, 3]}");

   //  Extract submatrix elements
   Console.WriteLine($"A[0..3, 1..3] = {A[0..3, 1..3]}");

   // Extract single row
   Console.WriteLine($"A[1, ..] = {A[1, ..]}");

   // Extract multiple rows
   Console.WriteLine($"A[1..3, ..] = {A[1..3, ..]}");

// 



Ouput


.. terminal::

   A = 
    8   1   6   1  16 
    3   5   6   2  15 
    4   7   2   1  14 
   
   A[1,2] = 6
   A[5] = 7
   A[2..5] = 
    4 
    1 
    5 
   
   A[1, 2..4] = 
    6   2 
   
   A[0..3, 3] = 
    1 
    2 
    1 
   
   A[0..3, 1..3] = 
    1   6 
    5   6 
    7   2 
   
   A[1, ..] = 
    3   5   6   2  15 
   
   A[1..3, ..] = 
    3   5   6   2  15 
    4   7   2   1  14 
   

Setting Portions of a Matrix
----------------------------

.. code-block:: csharp

   Matrix A = new double[,]
   {
       { 8,    1,    6,    1,  16 },
       { 3,    5,    6,    2,  15 },
       { 4,    7,    2,    1,  14 }
   };
   // set single element using subscript
   Console.WriteLine($"A = {A}");

   A[1, 2] = 125;
   Console.WriteLine($"A = {A}");

   //  set single element using index
   A[5] = 110;
   Console.WriteLine($"A = {A}");

   //  set multiple elements using index
   A[2..5] = new double[] { 10, 15, 20 };
   Console.WriteLine($"A = {A}");

   //  set multiple elements using subscript along a row
   A[1, 2..4] = new double[] { 150, 200 };
   Console.WriteLine($"A = {A}");

   //  set multiple elements using subscript along a col
   A[0..3, 3] = new double[] { 100, 150, 200 };
   Console.WriteLine($"A = {A}");

   //  set submatrix elements
   A[0..3, 1..3] = new double[,]
   {
           { 100, 150 },
           { 100, 150 },
           { 100, 150 }
   };
   Console.WriteLine($"A = {A}");

   // set single row
   A[1, ..] = new double[] { 1, 2, 3, 4, 5 };
   Console.WriteLine($"A = {A}");

   // set multiple rows
   A[1..3, ..] = Rand(2, 5);
   Console.WriteLine($"A = {A}");




Ouput


.. terminal::

   A = 
    8   1   6   1  16 
    3   5   6   2  15 
    4   7   2   1  14 
   
   A = 
    8   1   6   1  16 
    3   5  125  2  15 
    4   7   2   1  14 
   
   A = 
    8   1   6   1  16 
    3   5  125  2  15 
    4  110  2   1  14 
   
   A = 
    8  15   6   1  16 
    3  20  125  2  15 
   10  110  2   1  14 
   
   A = 
    8  15   6   1  16 
    3  20  150 200 15 
   10  110  2   1  14 
   
   A = 
    8  15   6  100 16 
    3  20  150 150 15 
   10  110  2  200 14 
   
   A = 
    8  100 150 100 16 
    3  100 150 150 15 
   10  100 150 200 14 
   
   A = 
    8  100 150 100 16 
    1   2   3   4   5 
   10  100 150 200 14 
   
   A = 
      8.0000  100.0000  150.0000  100.0000   16.0000
      0.8881    0.1157    0.2129    0.6667    0.8913
      0.8050    0.0993    0.1854    0.6935    0.1193
   

Application of Matrix Slicing: Strassen Multiplication
------------------------------------------------------
Strassen’s Matrix Multiplication
Overview
--------


- **Inventor**: Volker Strassen, 1969
- **Purpose**: Improve efficiency of matrix multiplication beyond the classical cubic-time algorithm.
- **Key Idea**: Replace some multiplications with additions/subtractions by reorganizing computation.

Standard vs. Strassen Multiplication
------------------------------------


.. list-table:: 
   :header-rows: 1

   * - Feature
     - Standard Algorithm
     - Strassen Algorithm
   * - Approach
     - Direct row-by-column multiplication
     - Divide-and-conquer with recursive submatrices
   * - Multiplications for 2×2 matrices
     - 8
     - 7
   * - Additions/Subtractions
     - 4
     - 18
   * - Time Complexity
     - :math:`O(n^3)`
     - :math:`O(n^{\log_2 ^7}) \approx O(n^{2.81})`
   * - Best Use Case
     - Small matrices
     - Large matrices

Algorithm Steps
---------------

1. **Divide**: Split each n×n matrix into four (n/2)×(n/2) submatrices

.. math::

   A = \begin{bmatrix}
   A_{11} & A_{12} \\
   A_{21} & A_{22}
   \end{bmatrix}
   
   B = \begin{bmatrix}
   B_{11} & B_{12} \\
   B_{21} & B_{22}
   \end{bmatrix}


2. **Compute 7 products** (instead of 8)

.. math::

   \begin{array}{rcl}
   M_1 &=& \left(A_{11} + A_{22}\right)\left(B_{11} + B_{22}\right) \\
   M_2 &=& \left(A_{21} + A_{22}\right)B_{11} \\
   M_3 &=& A_{11}\left(B_{12} - B_{22}\right) \\
   M_4 &=& A_{22}\left(B_{21} - B_{11}\right) \\
   M_5 &=& \left(A_{11} + A_{12}\right)B_{22} \\
   M_6 &=& \left(A_{21} - A_{11}\right)\left(B_{11} + B_{12}\right) \\
   M_7 &=& \left(A_{12} - A_{22}\right)\left(B_{21} + B_{22}\right)
   \end{array}


3. **Combine results** to form the product matrix

.. math::

   \begin{array}{rcl}
   C_{11} &=& M_1 + M_4 - M_5 + M_7 \\
   C_{12} &=& M_3 + M_5 \\
   C_{21} &=& M_2 + M_4 \\
   C_{22} &=& M_1 - M_2 + M_3 + M_6
   \end{array}


4. **Return the result**

.. math::

   C = \begin{bmatrix}
   C_{11} & C_{12} \\
   C_{21} & C_{22}
   \end{bmatrix}



Advantages
----------

- Fewer multiplications → faster for large matrices.
- Foundation for advanced algorithms (e.g., Coppersmith–Winograd).
- Works over any ring (addition and multiplication defined).


Limitations
-----------

- Overhead of additions makes it slower for small matrices.
- Numerical stability issues (rounding errors).
- Not optimal compared to modern optimized libraries (BLAS, GPU-based methods).


Applications
------------

-Computer graphics (large matrix transformations).
-Scientific computing (linear algebra problems).
-Machine learning (deep learning frameworks).


.. code-block:: csharp

   static Matrix Strass(Matrix A, Matrix B)
   {
       if (A.Cols != B.Rows)
           throw new Exception("Matrices are not conformable for multiplication");
       if (A.Cols <= 2)
           return A * B;
       else
       {
           // get matrix size
           int N = A.Cols / 2;
           // Step 1: Divide matrices into quadrants
           Matrix A11 = A[..N, ..N], A12 = A[..N, N..],
                  A21 = A[N.., ..N], A22 = A[N.., N..],

                  B11 = B[..N, ..N], B12 = B[..N, N..],
                  B21 = B[N.., ..N], B22 = B[N.., N..],

           // Step 2: Calculate the 7 Strassen products (M1 through M7)
           M1 = Strass(A11 + A22, B11 + B22),
           M2 = Strass(A21 + A22, B11),
           M3 = Strass(A11, B12 - B22),
           M4 = Strass(A22, B21 - B11),
           M5 = Strass(A11 + A12, B22),
           M6 = Strass(A21 - A11, B11 + B12),
           M7 = Strass(A12 - A22, B21 + B22),

           // Step 3: Combine products into the quadrants of C
           C11 = M1 + M4 - M5 + M7,
           C12 = M3 + M5,
           C21 = M2 + M4,
           C22 = M1 - M2 + M3 + M6,

           // Step 4: Assemble the final matrix
           C = new Matrix[,] 
           {
               { C11, C12 }, 
               { C21, C22 } 
           };
           return C;
       }
   }

   Matrix A = Rand(8, 8), B = Rand(8, 8), C = Strass(A, B), D = A * B;
   Console.WriteLine($"A = \n{A}");
   Console.WriteLine($"B = \n{B}");
   Console.WriteLine($"C = \n{C}");
   Console.WriteLine($"D = \n{D}");




Ouput


.. terminal::

   A = 
   
      0.5805    0.8388    0.7747    0.0639    0.0439    0.1649    0.0407    0.4375
      0.8299    0.5529    0.2580    0.0398    0.0687    0.7436    0.8576    0.1805
      0.5946    0.2000    0.6876    0.3276    0.8593    0.6812    0.9223    0.4619
      0.9665    0.9823    0.6398    0.6564    0.0091    0.8272    0.1439    0.7497
      0.5505    0.8556    0.3327    0.8247    0.8182    0.2273    0.3979    0.1072
      0.9907    0.7412    0.5748    0.9802    0.3102    0.5719    0.4767    0.9375
      0.6160    0.3410    0.3412    0.3265    0.9332    0.1483    0.5916    0.2070
      0.9917    0.9950    0.8042    0.4050    0.5470    0.1852    0.0979    0.7801
   
   B = 
   
      0.4510    0.7951    0.8345    0.9495    0.0418    0.8130    0.4736    0.5113
      0.9088    0.9224    0.5191    0.4801    0.7575    0.3343    0.8768    0.9773
      0.1282    0.7630    0.8783    0.3032    0.3297    0.4096    0.4977    0.5497
      0.4464    0.2524    0.0152    0.9855    0.1922    0.7866    0.9532    0.7725
      0.9240    0.4841    0.5773    0.3991    0.0289    0.1025    0.0650    0.5919
      0.8641    0.2855    0.2053    0.6035    0.7479    0.6393    0.5387    0.9495
      0.3447    0.8338    0.1647    0.7741    0.6423    0.4127    0.2053    0.8739
      0.5178    0.9071    0.5802    0.8919    0.0311    0.6434    0.9575    0.6649
   
   C = 
   
      1.5756    2.3416    1.9211    1.7905    1.0917    1.5281    1.9758    2.1007
      2.0226    2.5011    1.6450    2.4719    1.6608    1.9490    1.7981    2.7533
      2.6240    3.0630    2.2647    3.0720    1.6071    2.2910    2.1659    3.3990
      2.8647    3.3691    2.5223    3.5133    1.8564    2.9642    3.4569    3.7281
      2.5816    2.5789    1.8551    2.7145    1.3918    1.9809    2.3226    3.0567
      3.0621    3.7186    2.6501    4.1108    1.7528    3.2570    3.6633    4.0705
      2.0787    2.3223    1.7824    2.2784    0.9836    1.5792    1.5320    2.4358
      2.7385    3.5290    2.8791    3.1639    1.3797    2.5036    3.0308    3.3381
   
   D = 
   
      1.5756    2.3416    1.9211    1.7905    1.0917    1.5281    1.9758    2.1007
      2.0226    2.5011    1.6450    2.4719    1.6608    1.9490    1.7981    2.7533
      2.6240    3.0630    2.2647    3.0720    1.6071    2.2910    2.1659    3.3990
      2.8647    3.3691    2.5223    3.5133    1.8564    2.9642    3.4569    3.7281
      2.5816    2.5789    1.8551    2.7145    1.3918    1.9809    2.3226    3.0567
      3.0621    3.7186    2.6501    4.1108    1.7528    3.2570    3.6633    4.0705
      2.0787    2.3223    1.7824    2.2784    0.9836    1.5792    1.5320    2.4358
      2.7385    3.5290    2.8791    3.1639    1.3797    2.5036    3.0308    3.3381
   


Logical Indexing
----------------
Logical indexing is a powerful feature in **Sepal Solver** that allows you to access or modify matrix elements based on specific conditions rather than explicit coordinates. If you are familiar with MATLAB or NumPy, this syntax will feel natural.

Instead of using integer coordinates (e.g., ``A[0, 5]``), you pass a **boolean condition** into the indexer. Sepal Solver evaluates this condition across the entire matrix to create a mask, then applies the operation only to the elements where the condition is ``true``.

To extract elements that meet a specific criterion, use relational operators directly within the brackets. This returns a vector containing all matching values.


.. code-block:: csharp

   Matrix A = Rand(5, 6);
   Console.WriteLine(A);

   // Extract all values greater than 0.5
   var L = A[A > 0.5];
   Console.WriteLine(L);




Ouput


.. terminal::

   
      0.7577    0.2801    0.0400    0.1981    0.4658    0.7866
      0.3124    0.1195    0.3078    0.2463    0.8106    0.8988
      0.5938    0.0801    0.7366    0.0425    0.3131    0.3100
      0.4967    0.5371    0.8677    0.0112    0.9496    0.9110
      0.6938    0.7715    0.2041    0.2115    0.2981    0.5405
   
   
      0.7577
      0.5938
      0.6938
      0.5371
      0.7715
      0.7366
      0.8677
      0.8106
      0.9496
      0.7866
      0.8988
      0.9110
      0.5405
   

Logical indexing is most effective when performing bulk updates. You can set values for specific elements without affecting the rest of the matrix.


.. code-block:: csharp

   Matrix A = Rand(5, 6);
   A *= 10;
   Console.WriteLine(A);

   // Set all elements less than 5 to zero
   A[A < 5] = 0;
   Console.WriteLine(A);

   // Replace specific "masquerading" integers or outliers
   A[A > 9] = double.NaN;
   Console.WriteLine(A);




Ouput


.. terminal::

   
      1.2841    4.1988    7.7505    4.6786    9.7433    6.4637
      0.3066    6.2412    4.7977    5.9717    0.1881    2.5066
      8.3908    1.7796    3.7392    0.8141    8.9339    7.3129
      4.7310    6.0634    1.3763    6.4705    9.9682    4.5898
      2.7139    1.9312    1.2824    8.3987    9.1037    4.5331
   
   
      0.0000    0.0000    7.7505    0.0000    9.7433    6.4637
      0.0000    6.2412    0.0000    5.9717    0.0000    0.0000
      8.3908    0.0000    0.0000    0.0000    8.9339    7.3129
      0.0000    6.0634    0.0000    6.4705    9.9682    0.0000
      0.0000    0.0000    0.0000    8.3987    9.1037    0.0000
   
   
      0.0000    0.0000    7.7505    0.0000       NaN    6.4637
      0.0000    6.2412    0.0000    5.9717    0.0000    0.0000
      8.3908    0.0000    0.0000    0.0000    8.9339    7.3129
      0.0000    6.0634    0.0000    6.4705       NaN    0.0000
      0.0000    0.0000    0.0000    8.3987       NaN    0.0000
   

Complex Conditions
^^^^^^^^^^^^^^^^^^
You can combine multiple conditions using logical operators. This allows for precise data "clipping" or windowing.
* Use ``&`` for **AND**
* Use ``|`` for **OR**

.. code-block:: csharp

   Matrix A = Rand(5, 6);
   A *= 10;
   // Set values within the range (5, 8) to a new value
   A[(A > 5) & (A < 8)] = 6.5;
   Console.WriteLine(A);




Ouput


.. terminal::

   
      9.5086    0.4733    9.1803    6.5000    4.1284    6.5000
      6.5000    6.5000    3.8328    8.8077    6.5000    9.5052
      6.5000    9.8360    1.1367    3.0657    4.8936    8.2628
      6.5000    6.5000    6.5000    1.5545    2.0598    6.5000
      4.8872    6.5000    1.2822    9.6210    3.4546    2.0351
   
Advantages
^^^^^^^^^^


.. list-table:: 
   :header-rows: 1

   * - - Feature
     - - Benefit
   * - - **Declarative Syntax**
     - - Express *what* to filter rather than *how* to loop, making code easier to read.
   * - - **Vectorization**
     - - Operations are optimized internally, providing better performance than manual C# nested loops.
   * - - **In-place Updates**
     - - Modify subsets of large matrices efficiently without creating intermediate copies.

Example: Finding Integers in a Double Matrix
As discussed in the type-checking guidelines, you can use logical indexing to identify and manipulate whole numbers stored as doubles:

.. code-block:: csharp

   Matrix A = new double[,]
   {
       {1.1, 2.0, 3.9, 4.2 },
       {1.5, 3.5, 4.0, 5.1 }
   };
   Console.WriteLine(A);
   // Find all "integers" and scale them by 10
   A[A % 1 == 0] *= 10;
   Console.WriteLine(A);





Ouput


.. terminal::

   
      1.1000    2.0000    3.9000    4.2000
      1.5000    3.5000    4.0000    5.1000
   
   
      1.1000   20.0000    3.9000    4.2000
      1.5000    3.5000   40.0000    5.1000
   

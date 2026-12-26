Matrix Slicing
**************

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
      0.6920    0.0341    0.2665    0.3135
   
   R1[2] = 0.2665032016750737
   C1 = 
      0.9962
      0.0946
      0.3714
      0.8282
      0.4566
      0.9722
      0.6218
      0.4025
   
   C1[5] = 0.9722116602140508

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
      0.2887    0.6732    0.3241    0.1567    0.8358
      0.4634    0.9955    0.4101    0.1742    0.1684
   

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
   
      0.2967    0.3942    0.4898    0.1296    0.0837    0.1825    0.8905    0.3561
      0.9258    0.8017    0.1859    0.2929    0.3472    0.0843    0.9607    0.1339
      0.1994    0.6702    0.0511    0.3765    0.1422    0.0815    0.9394    0.7408
      0.0066    0.1344    0.9467    0.7822    0.3871    0.9106    0.3330    0.5274
      0.7501    0.4586    0.7454    0.8085    0.0875    0.7575    0.9553    0.5125
      0.1595    0.8163    0.7290    0.5001    0.5501    0.6153    0.8948    0.0611
      0.2825    0.5924    0.0067    0.0067    0.1013    0.4887    0.9725    0.8720
      0.4997    0.8396    0.8141    0.4156    0.5573    0.3251    0.2551    0.7412
   
   B = 
   
      0.8298    0.1086    0.9841    0.1346    0.1845    0.5682    0.5788    0.9638
      0.3574    0.9202    0.2862    0.7831    0.2409    0.2606    0.8917    0.0106
      0.2117    0.8917    0.9323    0.0620    0.7893    0.9962    0.9770    0.3390
      0.9142    0.9281    0.4037    0.4627    0.2851    0.5021    0.7848    0.1763
      0.0863    0.1652    0.7584    0.5208    0.0410    0.0222    0.5687    0.2951
      0.5628    0.3429    0.4261    0.6079    0.2431    0.4854    0.4138    0.1692
      0.5102    0.0694    0.9691    0.5228    0.7995    0.9497    0.3684    0.7715
      0.4036    0.8449    0.0779    0.7455    0.7626    0.9335    0.6828    0.2217
   
   C = 
   
      1.3173    1.3912    1.9457    1.3246    1.6046    2.0930    1.7979    1.3005
      1.9835    1.5419    2.6727    1.7337    1.4991    2.1532    2.3399    1.9030
      1.5964    1.7758    1.6983    1.8961    1.6875    2.1543    2.0249    1.2277
      1.8977    2.5394    2.2887    1.8491    1.9095    2.6339    2.7422    1.1087
      2.8114    2.6920    3.2455    2.2679    2.4100    3.4496    3.2709    2.1276
      1.9106    2.2982    2.8233    2.1112    1.8782    2.4985    2.8637    1.4680
      1.5856    1.5765    1.7519    2.0138    1.7674    2.3020    1.9171    1.3381
      1.9274    2.7860    2.5249    2.1413    1.9266    2.6268    3.2109    1.4204
   
   D = 
   
      1.3173    1.3912    1.9457    1.3246    1.6046    2.0930    1.7979    1.3005
      1.9835    1.5419    2.6727    1.7337    1.4991    2.1532    2.3399    1.9030
      1.5964    1.7758    1.6983    1.8961    1.6875    2.1543    2.0249    1.2277
      1.8977    2.5394    2.2887    1.8491    1.9095    2.6339    2.7422    1.1087
      2.8114    2.6920    3.2455    2.2679    2.4100    3.4496    3.2709    2.1276
      1.9106    2.2982    2.8233    2.1112    1.8782    2.4985    2.8637    1.4680
      1.5856    1.5765    1.7519    2.0138    1.7674    2.3020    1.9171    1.3381
      1.9274    2.7860    2.5249    2.1413    1.9266    2.6268    3.2109    1.4204
   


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

   
      0.0480    0.2668    0.1097    0.3924    0.5749    0.2000
      0.3159    0.1643    0.4528    0.4223    0.6715    0.9230
      0.4930    0.5607    0.3422    0.6357    0.7013    0.4512
      0.8590    0.0190    0.3538    0.1638    0.7634    0.7365
      0.8095    0.8644    0.1036    0.6000    0.6682    0.4664
   
   
      0.8590
      0.8095
      0.5607
      0.8644
      0.6357
      0.6000
      0.5749
      0.6715
      0.7013
      0.7634
      0.6682
      0.9230
      0.7365
   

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

   
      7.7593    5.0824    9.0691    1.4613    6.7033    9.1981
      9.9708    4.6834    7.5494    0.8859    3.1371    1.1650
      6.2679    7.6180    1.3705    4.3164    5.3200    3.6703
      0.0650    2.2019    8.7566    8.5240    0.1222    3.9973
      9.1848    3.2602    1.4822    9.4220    8.9102    5.5605
   
   
      7.7593    5.0824    9.0691    0.0000    6.7033    9.1981
      9.9708    0.0000    7.5494    0.0000    0.0000    0.0000
      6.2679    7.6180    0.0000    0.0000    5.3200    0.0000
      0.0000    0.0000    8.7566    8.5240    0.0000    0.0000
      9.1848    0.0000    0.0000    9.4220    8.9102    5.5605
   
   
      7.7593    5.0824       NaN    0.0000    6.7033       NaN
         NaN    0.0000    7.5494    0.0000    0.0000    0.0000
      6.2679    7.6180    0.0000    0.0000    5.3200    0.0000
      0.0000    0.0000    8.7566    8.5240    0.0000    0.0000
         NaN    0.0000    0.0000       NaN    8.9102    5.5605
   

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

   
      6.5000    3.1322    1.3726    4.9230    6.5000    3.3470
      1.2636    6.5000    2.5933    3.7815    2.8679    6.5000
      9.8740    0.1155    2.3924    0.3021    8.6244    6.5000
      3.1618    1.0865    0.9795    2.7221    6.5000    0.7952
      9.8612    3.5880    8.7844    4.8650    2.3216    6.5000
   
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
   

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
      0.3684    0.6086    0.8645    0.1686
   
   R1[2] = 0.8644999884201164
   C1 = 
      0.9218
      0.9177
      0.4989
      0.1030
      0.5701
      0.5339
      0.4214
      0.3096
   
   C1[5] = 0.533886775570272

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
      0.5780    0.9165    0.8838    0.1362    0.9482
      0.4191    0.2977    0.8498    0.7158    0.1890
   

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
   
      0.6797    0.7303    0.6087    0.1022    0.8619    0.4384    0.9796    0.5792
      0.8060    0.7330    0.2971    0.5422    0.8614    0.8338    0.9579    0.2647
      0.7585    0.4331    0.6561    0.8862    0.5774    0.6881    0.3856    0.5703
      0.8341    0.7448    0.0960    0.3054    0.8634    0.2552    0.9853    0.9799
      0.2365    0.1520    0.0752    0.2656    0.5695    0.4387    0.6309    0.7414
      0.3786    0.0574    0.2701    0.4869    0.9807    0.5153    0.9875    0.7333
      0.0068    0.2412    0.6938    0.5095    0.8315    0.6620    0.0881    0.9505
      0.6136    0.5367    0.1136    0.2804    0.5904    0.9847    0.2837    0.4809
   
   B = 
   
      0.9283    0.2115    0.7791    0.3464    0.5697    0.9046    0.7112    0.9148
      0.1518    0.5768    0.6136    0.4330    0.1951    0.6440    0.8232    0.9577
      0.7546    0.9016    0.8089    0.0939    0.1294    0.9710    0.7605    0.7961
      0.1917    0.2256    0.4559    0.3630    0.0245    0.9387    0.1691    0.4273
      0.9271    0.6436    0.6428    0.4587    0.3214    0.7316    0.8869    0.9140
      0.3671    0.4175    0.4635    0.0516    0.8042    0.7118    0.3972    0.0094
      0.7516    0.7532    0.1681    0.3529    0.9880    0.7551    0.7986    0.2523
      0.6950    0.9001    0.6826    0.2091    0.4084    0.7763    0.7062    0.1852
   
   C = 
   
      3.3195    3.1337    2.8339    1.5307    2.4450    3.9041    3.6946    2.9958
      3.1963    2.8458    2.8472    1.6529    2.6559    4.1512    3.5414    2.9935
      2.9089    2.6643    2.9356    1.3892    1.9760    4.0800    3.0408    2.7467
      3.3340    3.0479    2.8316    1.6931    2.4969    3.9321    3.6769    2.9049
      2.0287    1.9576    1.6410    0.9127    1.6426    2.4150    2.1022    1.3564
      3.0076    2.7168    2.3065    1.3363    2.2786    3.4980    2.9852    2.1106
      2.4048    2.6145    2.4517    1.0023    1.4281    3.1974    2.5592    1.9718
      2.2467    2.0425    2.2389    1.0796    1.9342    2.9945    2.4928    1.9950
   
   D = 
   
      3.3195    3.1337    2.8339    1.5307    2.4450    3.9041    3.6946    2.9958
      3.1963    2.8458    2.8472    1.6529    2.6559    4.1512    3.5414    2.9935
      2.9089    2.6643    2.9356    1.3892    1.9760    4.0800    3.0408    2.7467
      3.3340    3.0479    2.8316    1.6931    2.4969    3.9321    3.6769    2.9049
      2.0287    1.9576    1.6410    0.9127    1.6426    2.4150    2.1022    1.3564
      3.0076    2.7168    2.3065    1.3363    2.2786    3.4980    2.9852    2.1106
      2.4048    2.6145    2.4517    1.0023    1.4281    3.1974    2.5592    1.9718
      2.2467    2.0425    2.2389    1.0796    1.9342    2.9945    2.4928    1.9950
   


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

   
      0.8944    0.2413    0.0340    0.5363    0.2920    0.7180
      0.9988    0.1612    0.8515    0.8917    0.7578    0.9783
      0.4039    0.1788    0.5004    0.6591    0.7072    0.3266
      0.4999    0.8915    0.6886    0.7297    0.1047    0.3164
      0.9403    0.4963    0.0842    0.2558    0.6186    0.3358
   
   
      0.8944
      0.9988
      0.9403
      0.8915
      0.8515
      0.5004
      0.6886
      0.5363
      0.8917
      0.6591
      0.7297
      0.7578
      0.7072
      0.6186
      0.7180
      0.9783
   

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

   
      1.0202    6.0191    3.2102    1.6107    1.0443    4.3423
      2.3790    3.5459    5.4348    4.7603    3.3634    1.1113
      8.4276    3.6210    4.3251    1.2304    3.7341    6.2226
      3.8731    5.2825    7.0371    1.0086    1.8231    6.9828
      9.4031    1.6941    8.6985    4.0902    8.4107    2.4578
   
   
      0.0000    6.0191    0.0000    0.0000    0.0000    0.0000
      0.0000    0.0000    5.4348    0.0000    0.0000    0.0000
      8.4276    0.0000    0.0000    0.0000    0.0000    6.2226
      0.0000    5.2825    7.0371    0.0000    0.0000    6.9828
      9.4031    0.0000    8.6985    0.0000    8.4107    0.0000
   
   
      0.0000    6.0191    0.0000    0.0000    0.0000    0.0000
      0.0000    0.0000    5.4348    0.0000    0.0000    0.0000
      8.4276    0.0000    0.0000    0.0000    0.0000    6.2226
      0.0000    5.2825    7.0371    0.0000    0.0000    6.9828
         NaN    0.0000    8.6985    0.0000    8.4107    0.0000
   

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

   
      6.5000    6.5000    6.5000    3.5391    9.1786    1.3218
      8.3997    2.4056    8.7337    1.5778    3.2654    6.5000
      9.1335    1.9193    6.5000    4.3825    6.5000    2.0671
      4.7133    9.3291    6.5000    6.5000    6.5000    6.5000
      1.3380    3.3335    9.4194    2.5356    8.9373    0.9870
   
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
   

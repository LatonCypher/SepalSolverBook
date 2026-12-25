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
      0.9035    0.2258    0.3687    0.0921
   
   R1[2] = 0.36865849712504795
   C1 = 
      0.9663
      0.8260
      0.9389
      0.2055
      0.7371
      0.6656
      0.8455
      0.9903
   
   C1[5] = 0.6655618585092805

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
      0.9453    0.1073    0.3852    0.1435    0.1118
      0.3918    0.2420    0.1227    0.2995    0.5543
   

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
   
      0.6401    0.3536    0.7258    0.2409    0.2511    0.3568    0.6592    0.3749
      0.3625    0.0439    0.2401    0.0102    0.2684    0.1082    0.5349    0.4127
      0.7125    0.8392    0.2136    0.3477    0.7821    0.6744    0.9621    0.4301
      0.9055    0.2739    0.9690    0.1944    0.5200    0.6008    0.3271    0.3343
      0.9709    0.4705    0.1621    0.8288    0.5198    0.2191    0.7958    0.9096
      0.6528    0.0171    0.0144    0.4897    0.0354    0.5215    0.8930    0.6849
      0.9465    0.3043    0.1911    0.4298    0.3438    0.8864    0.5197    0.3113
      0.4240    0.7101    0.1244    0.2917    0.5544    0.6389    0.6236    0.0672
   
   B = 
   
      0.7131    0.5606    0.7738    0.9514    0.2398    0.3655    0.2072    0.1735
      0.1015    0.2231    0.1629    0.4956    0.7936    0.7378    0.8515    0.8007
      0.5415    0.5292    0.8798    0.6816    0.6128    0.5881    0.7742    0.6277
      0.2446    0.9804    0.4710    0.6619    0.7188    0.3491    0.8160    0.9916
      0.8730    0.3435    0.1354    0.0222    0.4959    0.3530    0.7908    0.4381
      0.6085    0.9333    0.5666    0.1673    0.6372    0.6409    0.4003    0.1780
      0.3734    0.2901    0.9458    0.0246    0.8633    0.0424    0.7611    0.3224
      0.1984    0.4208    0.4093    0.0404    0.4519    0.9881    0.2721    0.5804
   
   C = 
   
      1.7011    1.8262    2.3180    1.5350    2.1424    1.7215    2.1373    1.6923
      0.9772    0.8722    1.2762    0.5910    1.1267    0.9043    1.0817    0.8078
      2.3316    2.3987    2.6137    1.6408    3.0602    2.3006    3.0490    2.2969
      2.2538    2.2470    2.5465    1.9201    2.2423    2.0837    2.3214    1.8118
      2.0952    2.5442    2.6805    1.9205    2.7968    2.3431    2.7555    2.5200
      1.4122    1.9035    2.1764    1.1011    1.9612    1.4919    1.6632    1.4153
      2.0098    2.3481    2.3204    1.6473    2.2193    1.8520    2.0609    1.6107
      1.6321    1.7439    1.7450    1.1705    2.2019    1.5520    2.2139    1.6061
   
   D = 
   
      1.7011    1.8262    2.3180    1.5350    2.1424    1.7215    2.1373    1.6923
      0.9772    0.8722    1.2762    0.5910    1.1267    0.9043    1.0817    0.8078
      2.3316    2.3987    2.6137    1.6408    3.0602    2.3006    3.0490    2.2969
      2.2538    2.2470    2.5465    1.9201    2.2423    2.0837    2.3214    1.8118
      2.0952    2.5442    2.6805    1.9205    2.7968    2.3431    2.7555    2.5200
      1.4122    1.9035    2.1764    1.1011    1.9612    1.4919    1.6632    1.4153
      2.0098    2.3481    2.3204    1.6473    2.2193    1.8520    2.0609    1.6107
      1.6321    1.7439    1.7450    1.1705    2.2019    1.5520    2.2139    1.6061
   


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

   
      0.0472    0.7205    0.3283    0.1107    0.4765    0.5528
      0.9242    0.5262    0.7120    0.2489    0.3331    0.2794
      0.5010    0.7152    0.8684    0.9529    0.6933    0.5614
      0.4323    0.3277    0.2857    0.3068    0.7120    0.4795
      0.2643    0.5006    0.8504    0.0978    0.5915    0.6378
   
   
      0.9242
      0.5010
      0.7205
      0.5262
      0.7152
      0.5006
      0.7120
      0.8684
      0.8504
      0.9529
      0.6933
      0.7120
      0.5915
      0.5528
      0.5614
      0.6378
   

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

   
      7.0870    2.4323    9.3794    7.0574    6.2918    7.9285
      4.0884    2.9970    3.8002    7.2653    4.1587    6.0914
      3.0624    4.6550    6.3743    4.4625    3.4703    9.3965
      0.4179    0.1512    5.4878    1.8816    3.8017    5.0225
      1.7332    2.4034    4.1687    2.1013    5.0758    3.5702
   
   
      7.0870    0.0000    9.3794    7.0574    6.2918    7.9285
      0.0000    0.0000    0.0000    7.2653    0.0000    6.0914
      0.0000    0.0000    6.3743    0.0000    0.0000    9.3965
      0.0000    0.0000    5.4878    0.0000    0.0000    5.0225
      0.0000    0.0000    0.0000    0.0000    5.0758    0.0000
   
   
      7.0870    0.0000       NaN    7.0574    6.2918    7.9285
      0.0000    0.0000    0.0000    7.2653    0.0000    6.0914
      0.0000    0.0000    6.3743    0.0000    0.0000       NaN
      0.0000    0.0000    5.4878    0.0000    0.0000    5.0225
      0.0000    0.0000    0.0000    0.0000    5.0758    0.0000
   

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

   
      2.5812    6.5000    9.9081    6.5000    6.5000    6.5000
      6.5000    1.1267    3.4400    6.5000    6.5000    0.0286
      6.5000    0.9070    2.0644    4.1644    6.5000    9.9888
      6.5000    6.5000    6.5000    8.3376    4.5878    1.8021
      0.9422    8.2626    4.2904    3.4303    4.3449    6.5000
   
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
   

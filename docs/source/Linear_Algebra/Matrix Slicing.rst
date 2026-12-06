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
      0.9405    0.4189    0.7598    0.9226
   
   R1[2] = 0.7598296699752843
   C1 = 
      0.5365
      0.6119
      0.3460
      0.1531
      0.5892
      0.9485
      0.8914
      0.5574
   
   C1[5] = 0.9484827128258024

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
      0.2413    0.9872    0.6028    0.4196    0.1322
      0.1663    0.8626    0.1501    0.9204    0.4369
   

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
   
      0.5968    0.6199    0.5429    0.2119    0.4213    0.7637    0.3330    0.8487
      0.4540    0.6082    0.2159    0.7961    0.1770    0.1762    0.5034    0.8691
      0.9484    0.7806    0.7786    0.8608    0.7078    0.0435    0.1061    0.7776
      0.6159    0.3839    0.9079    0.0343    0.3271    0.0114    0.3576    0.4867
      0.1269    0.5004    0.8645    0.2393    0.3565    0.7102    0.3082    0.3195
      0.9069    0.5887    0.8823    0.3533    0.9230    0.5710    0.4715    0.8524
      0.3259    0.8634    0.3689    0.1240    0.3368    0.9290    0.7314    0.4646
      0.2816    0.0597    0.5293    0.9256    0.6241    0.2810    0.8580    0.0548
   
   B = 
   
      0.5926    0.3165    0.6208    0.9424    0.3400    0.0323    0.4451    0.2321
      0.0753    0.2969    0.7834    0.4064    0.7692    0.9178    0.5267    0.3167
      0.0533    0.4720    0.2006    0.9245    0.9202    0.4255    0.1691    0.6022
      0.7698    0.8956    0.2401    0.3242    0.3908    0.5323    0.0645    0.0458
      0.8469    0.4063    0.9653    0.7770    0.7501    0.0596    0.0209    0.9477
      0.9235    0.0013    0.2842    0.1448    0.0327    0.1630    0.7913    0.8015
      0.2957    0.5596    0.5382    0.7811    0.5176    0.6405    0.8598    0.2921
      0.6941    0.2260    0.4854    0.7109    0.5351    0.7510    0.5941    0.1908
   
   C = 
   
      2.3421    1.3693    2.2309    2.6863    2.2297    1.9323    2.1012    1.9421
      2.0040    1.6894    1.9066    2.3069    1.9962    2.1029    1.7026    1.0864
      2.5356    2.1930    2.6933    3.4017    2.9791    2.2376    1.6227    1.8605
      1.1998    1.2112    1.6212    2.4681    2.0448    1.3927    1.2445    1.3293
      1.6140    1.2016    1.5687    2.0474    1.9382    1.5329    1.5059    1.7776
      2.9410    2.0269    3.0069    3.7983    3.1224    2.2233    2.2686    2.5772
      2.0553    1.2970    2.1909    2.3371    2.0731    2.0147    2.3172    1.9431
      1.9919    1.9321    1.7207    2.3138    1.9413    1.4554    1.3116    1.5231
   
   D = 
   
      2.3421    1.3693    2.2309    2.6863    2.2297    1.9323    2.1012    1.9421
      2.0040    1.6894    1.9066    2.3069    1.9962    2.1029    1.7026    1.0864
      2.5356    2.1930    2.6933    3.4017    2.9791    2.2376    1.6227    1.8605
      1.1998    1.2112    1.6212    2.4681    2.0448    1.3927    1.2445    1.3293
      1.6140    1.2016    1.5687    2.0474    1.9382    1.5329    1.5059    1.7776
      2.9410    2.0269    3.0069    3.7983    3.1224    2.2233    2.2686    2.5772
      2.0553    1.2970    2.1909    2.3371    2.0731    2.0147    2.3172    1.9431
      1.9919    1.9321    1.7207    2.3138    1.9413    1.4554    1.3116    1.5231
   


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

   
      0.6903    0.1672    0.5344    0.1305    0.8424    0.4664
      0.4136    0.3564    0.7734    0.0238    0.2117    0.2209
      0.9868    0.0515    0.1241    0.7831    0.1871    0.7559
      0.2966    0.9997    0.2211    0.6700    0.0383    0.5495
      0.0524    0.0845    0.2274    0.3059    0.2078    0.1252
   
   
      0.6903
      0.9868
      0.9997
      0.5344
      0.7734
      0.7831
      0.6700
      0.8424
      0.7559
      0.5495
   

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

   
      0.5501    1.3775    6.0499    8.3145    4.1735    1.7633
      4.7496    2.8944    1.0372    4.3313    6.3631    3.0578
      7.7347    9.6913    8.1642    2.2985    3.5875    5.8373
      8.1220    5.1562    2.0200    9.0097    1.5912    8.7483
      9.6439    6.3146    4.6614    9.5752    4.8911    8.1828
   
   
      0.0000    0.0000    6.0499    8.3145    0.0000    0.0000
      0.0000    0.0000    0.0000    0.0000    6.3631    0.0000
      7.7347    9.6913    8.1642    0.0000    0.0000    5.8373
      8.1220    5.1562    0.0000    9.0097    0.0000    8.7483
      9.6439    6.3146    0.0000    9.5752    0.0000    8.1828
   
   
      0.0000    0.0000    6.0499    8.3145    0.0000    0.0000
      0.0000    0.0000    0.0000    0.0000    6.3631    0.0000
      7.7347       NaN    8.1642    0.0000    0.0000    5.8373
      8.1220    5.1562    0.0000       NaN    0.0000    8.7483
         NaN    6.3146    0.0000       NaN    0.0000    8.1828
   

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

   
      6.5000    6.5000    6.5000    0.5406    9.4208    0.9948
      0.9703    6.5000    6.5000    6.5000    8.7517    6.5000
      4.2106    9.3576    4.3765    1.3981    8.4826    3.5558
      0.6237    6.5000    4.4503    6.5000    8.2130    2.8411
      6.5000    6.5000    0.7854    8.2960    6.5000    6.5000
   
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
   

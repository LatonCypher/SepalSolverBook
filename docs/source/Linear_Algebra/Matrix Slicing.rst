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
      0.0957    0.1471    0.2742    0.9695
   
   R1[2] = 0.27416356776821404
   C1 = 
      0.4617
      0.2530
      0.1032
      0.8880
      0.2155
      0.9902
      0.1213
      0.1365
   
   C1[5] = 0.9901771625654683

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
      0.1081    0.0228    0.1071    0.3585    0.2447
      0.4211    0.5927    0.4017    0.0328    0.6597
   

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
   
      0.3210    0.1405    0.3643    0.0833    0.9913    0.1002    0.7635    0.3396
      0.7562    0.3958    0.5056    0.2583    0.8129    0.1021    0.0337    0.6946
      0.7730    0.4821    0.4977    0.7424    0.1750    0.4792    0.1825    0.6226
      0.6225    0.1970    0.3793    0.2131    0.0840    0.6575    0.8559    0.6132
      0.6154    0.3266    0.3920    0.1224    0.4307    0.6219    0.6177    0.3694
      0.3585    0.2522    0.0580    0.2748    0.9387    0.4287    0.3323    0.1133
      0.9887    0.4384    0.9616    0.9247    0.9248    0.0148    0.7626    0.6094
      0.2366    0.3546    0.8768    0.5901    0.0096    0.5109    0.5255    0.3878
   
   B = 
   
      0.8464    0.5099    0.0109    0.2626    0.5942    0.6980    0.9824    0.3556
      0.3070    0.7124    0.5176    0.2968    0.3069    0.3511    0.7635    0.4759
      0.1345    0.0301    0.9232    0.6991    0.8799    0.7593    0.5474    0.9923
      0.9570    0.4533    0.1034    0.1694    0.3532    0.5136    0.0972    0.0210
      0.4368    0.0761    0.3535    0.7378    0.9010    0.0572    0.2311    0.4093
      0.0399    0.2081    0.4013    0.1395    0.3750    0.6312    0.5076    0.9879
      0.9148    0.5207    0.4323    0.2386    0.7530    0.5043    0.0905    0.4272
      0.5502    0.0169    0.1327    0.5290    0.6939    0.8390    0.3869    0.4251
   
   C = 
   
      1.7658    0.8121    1.1869    1.5019    2.3252    1.3827    1.1105    1.5195
      1.8489    0.9122    1.1417    1.7026    2.3850    1.8941    1.8584    1.7076
      2.1848    1.3077    1.2099    1.3886    2.2143    2.3949    2.0132    1.9014
      2.0256    1.1650    1.2259    1.2054    2.2317    2.2671    1.6582    2.0062
      1.7723    1.1038    1.2682    1.3006    2.1969    1.9434    1.6944    1.9774
      1.4450    0.8243    0.8790    1.1476    1.7739    1.1109    1.1116    1.3086
      3.4232    1.7454    1.9645    2.4072    3.7307    3.0073    2.4483    2.5118
      1.7105    1.0544    1.5437    1.2892    2.0944    2.1719    1.4997    2.0334
   
   D = 
   
      1.7658    0.8121    1.1869    1.5019    2.3252    1.3827    1.1105    1.5195
      1.8489    0.9122    1.1417    1.7026    2.3850    1.8941    1.8584    1.7076
      2.1848    1.3077    1.2099    1.3886    2.2143    2.3949    2.0132    1.9014
      2.0256    1.1650    1.2259    1.2054    2.2317    2.2671    1.6582    2.0062
      1.7723    1.1038    1.2682    1.3006    2.1969    1.9434    1.6944    1.9774
      1.4450    0.8243    0.8790    1.1476    1.7739    1.1109    1.1116    1.3086
      3.4232    1.7454    1.9645    2.4072    3.7307    3.0073    2.4483    2.5118
      1.7105    1.0544    1.5437    1.2892    2.0944    2.1719    1.4997    2.0334
   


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

   
      0.3341    0.2025    0.7074    0.8275    0.6267    0.8234
      0.0456    0.3939    0.4556    0.8140    0.9795    0.7430
      0.6895    0.7479    0.1197    0.3809    0.2896    0.6895
      0.2203    0.9263    0.0199    0.8868    0.2668    0.8495
      0.7648    0.1500    0.1067    0.4373    0.7740    0.4901
   
   
      0.6895
      0.7648
      0.7479
      0.9263
      0.7074
      0.8275
      0.8140
      0.8868
      0.6267
      0.9795
      0.7740
      0.8234
      0.7430
      0.6895
      0.8495
   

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

   
      0.8805    4.2375    0.7522    4.9259    0.8106    7.9297
      2.8647    2.3818    8.3098    0.7889    4.0646    0.1609
      4.1549    1.0377    5.5433    0.8586    1.1756    7.1709
      6.3816    9.8968    2.4420    6.2985    8.4456    6.5398
      9.3683    8.8161    7.6652    5.5746    5.7031    3.9596
   
   
      0.0000    0.0000    0.0000    0.0000    0.0000    7.9297
      0.0000    0.0000    8.3098    0.0000    0.0000    0.0000
      0.0000    0.0000    5.5433    0.0000    0.0000    7.1709
      6.3816    9.8968    0.0000    6.2985    8.4456    6.5398
      9.3683    8.8161    7.6652    5.5746    5.7031    0.0000
   
   
      0.0000    0.0000    0.0000    0.0000    0.0000    7.9297
      0.0000    0.0000    8.3098    0.0000    0.0000    0.0000
      0.0000    0.0000    5.5433    0.0000    0.0000    7.1709
      6.3816       NaN    0.0000    6.2985    8.4456    6.5398
         NaN    8.8161    7.6652    5.5746    5.7031    0.0000
   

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

   
      9.2099    8.8007    4.1289    3.8661    6.5000    8.5579
      0.3790    6.5000    3.7545    1.2646    4.8355    2.7399
      1.3850    3.5071    0.5311    6.5000    6.5000    8.3139
      6.5000    0.8198    9.1865    9.6560    6.5000    3.5967
      4.2946    2.5105    2.2623    9.4423    4.4033    8.1021
   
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
   

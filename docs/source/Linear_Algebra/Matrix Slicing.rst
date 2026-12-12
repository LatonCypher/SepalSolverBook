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
      0.0660    0.8421    0.9837    0.2159
   
   R1[2] = 0.9837171587146717
   C1 = 
      0.1097
      0.3432
      0.3744
      0.0813
      0.5241
      0.5054
      0.7706
      0.4244
   
   C1[5] = 0.5054329294212608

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
      0.8367    0.2420    0.4992    0.6219    0.2822
      0.6471    0.0997    0.9965    0.5301    0.6180
   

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
   
      0.2781    0.0019    0.4281    0.5515    0.6977    0.7332    0.7145    0.8857
      0.7445    0.3331    0.2945    0.6976    0.0414    0.6272    0.5378    0.3187
      0.4048    0.5795    0.5055    0.5544    0.8007    0.2395    0.3258    0.4713
      0.4902    0.9855    0.8384    0.4954    0.9422    0.1686    0.2276    0.8970
      0.2075    0.8519    0.4654    0.5661    0.2214    0.3123    0.5106    0.2622
      0.9414    0.3781    0.9053    0.7348    0.4984    0.3919    0.6022    0.2679
      0.1557    0.8524    0.8031    0.5685    0.6981    0.4174    0.2067    0.5941
      0.7030    0.3886    0.4144    0.2632    0.6294    0.1748    0.1094    0.4200
   
   B = 
   
      0.7947    0.9396    0.8010    0.5082    0.6175    0.9092    0.4521    0.9603
      0.6897    0.7979    0.5766    0.1506    0.7221    0.0821    0.5106    0.2465
      0.7156    0.8778    0.4667    0.3702    0.6085    0.2993    0.2544    0.5222
      0.6887    0.9977    0.2912    0.9689    0.7717    0.2739    0.9799    0.3908
      0.3536    0.1458    0.3041    0.6212    0.0784    0.4597    0.0160    0.8089
      0.2908    0.6525    0.6914    0.6791    0.6801    0.0170    0.1168    0.1637
      0.5066    0.6984    0.5334    0.2851    0.5586    0.5205    0.7389    0.4555
      0.8878    0.5945    0.7819    0.3259    0.8066    0.1104    0.5819    0.7895
   
   C = 
   
      2.5167    2.7946    2.3770    2.2582    2.5261    1.3352    1.9162    2.4158
      2.2649    2.9001    2.1113    1.9223    2.4050    1.3284    1.9219    1.8562
      2.4011    2.6203    2.0071    1.9238    2.1917    1.3126    1.7066    2.2196
      3.3042    3.4168    2.7223    2.2449    2.9460    1.5668    2.1485    2.9467
      2.1359    2.5967    1.8001    1.5352    2.1898    0.9548    1.7718    1.5433
      2.9958    3.6222    2.5617    2.4171    2.8302    1.9380    2.2235    2.7102
      2.6782    2.9704    2.2322    2.0253    2.5724    1.1089    1.8255    2.1974
      2.0062    2.1289    1.7563    1.5020    1.7381    1.2628    1.2353    2.0093
   
   D = 
   
      2.5167    2.7946    2.3770    2.2582    2.5261    1.3352    1.9162    2.4158
      2.2649    2.9001    2.1113    1.9223    2.4050    1.3284    1.9219    1.8562
      2.4011    2.6203    2.0071    1.9238    2.1917    1.3126    1.7066    2.2196
      3.3042    3.4168    2.7223    2.2449    2.9460    1.5668    2.1485    2.9467
      2.1359    2.5967    1.8001    1.5352    2.1898    0.9548    1.7718    1.5433
      2.9958    3.6222    2.5617    2.4171    2.8302    1.9380    2.2235    2.7102
      2.6782    2.9704    2.2322    2.0253    2.5724    1.1089    1.8255    2.1974
      2.0062    2.1289    1.7563    1.5020    1.7381    1.2628    1.2353    2.0093
   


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

   
      0.4051    0.3372    0.9418    0.2750    0.6671    0.2362
      0.4334    0.8140    0.4282    0.0260    0.4338    0.2108
      0.1188    0.6524    0.8185    0.3264    0.6136    0.3791
      0.9970    0.5969    0.2083    0.5210    0.2407    0.3308
      0.1240    0.8115    0.5308    0.2290    0.7173    0.0674
   
   
      0.9970
      0.8140
      0.6524
      0.5969
      0.8115
      0.9418
      0.8185
      0.5308
      0.5210
      0.6671
      0.6136
      0.7173
   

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

   
      5.0608    2.2986    6.7381    6.3700    7.8363    0.2204
      4.1362    0.0693    5.8113    8.2216    8.3668    1.3068
      4.7233    1.7264    9.5436    7.6545    8.3246    7.7530
      5.3121    0.4078    1.2003    6.6443    9.5330    2.3264
      6.2164    9.0480    1.1055    9.1402    7.4841    1.1874
   
   
      5.0608    0.0000    6.7381    6.3700    7.8363    0.0000
      0.0000    0.0000    5.8113    8.2216    8.3668    0.0000
      0.0000    0.0000    9.5436    7.6545    8.3246    7.7530
      5.3121    0.0000    0.0000    6.6443    9.5330    0.0000
      6.2164    9.0480    0.0000    9.1402    7.4841    0.0000
   
   
      5.0608    0.0000    6.7381    6.3700    7.8363    0.0000
      0.0000    0.0000    5.8113    8.2216    8.3668    0.0000
      0.0000    0.0000       NaN    7.6545    8.3246    7.7530
      5.3121    0.0000    0.0000    6.6443       NaN    0.0000
      6.2164       NaN    0.0000       NaN    7.4841    0.0000
   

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

   
      2.8980    1.1344    3.9389    3.1078    3.3913    3.0837
      6.5000    6.5000    9.4278    8.0538    6.5000    6.5000
      8.3348    8.1262    6.5000    2.5158    9.4411    6.5000
      1.3293    6.5000    9.2222    0.6204    6.5000    0.1632
      6.5000    8.2550    6.5000    6.5000    8.0832    6.5000
   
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
   

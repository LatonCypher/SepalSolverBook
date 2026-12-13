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
      0.8541    0.1601    0.3231    0.8511
   
   R1[2] = 0.3230531564214165
   C1 = 
      0.4587
      0.4816
      0.3688
      0.7738
      0.7377
      0.0966
      0.9860
      0.1072
   
   C1[5] = 0.09657048326651663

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
      0.2079    0.6192    0.4069    0.3973    0.8826
      0.1336    0.6305    0.2781    0.9109    0.4824
   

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
   
      0.4826    0.2051    0.2079    0.8145    0.5696    0.5175    0.6517    0.1135
      0.3920    0.2295    0.0405    0.1272    0.6621    0.4752    0.8452    0.4238
      0.0189    0.5455    0.2187    0.9119    0.8531    0.4496    0.2247    0.2552
      0.2008    0.2426    0.1893    0.0052    0.1926    0.8538    0.5123    0.2743
      0.6336    0.4261    0.7674    0.7827    0.9633    0.5456    0.2013    0.8788
      0.5914    0.6586    0.0852    0.6528    0.2100    0.1346    0.2503    0.7577
      0.9990    0.8591    0.3332    0.5708    0.9865    0.9773    0.9619    0.2220
      0.5113    0.7584    0.7460    0.9214    0.5320    0.3191    0.2298    0.7762
   
   B = 
   
      0.3167    0.5245    0.9998    0.3189    0.0193    0.1967    0.7014    0.0355
      0.2340    0.8516    0.3739    0.5925    0.0589    0.7176    0.3063    0.8076
      0.0786    0.5384    0.4324    0.1619    0.9060    0.0044    0.3764    0.6578
      0.7530    0.7402    0.1310    0.9435    0.8825    0.7466    0.4641    0.0616
      0.2436    0.9502    0.0322    0.9582    0.1347    0.0025    0.2652    0.2204
      0.9496    0.9052    0.4040    0.2779    0.1333    0.9493    0.4147    0.5068
      0.1299    0.9124    0.3254    0.4469    0.8399    0.5455    0.0800    0.0503
      0.3969    0.4157    0.1025    0.9952    0.5874    0.3870    0.3704    0.4733
   
   C = 
   
      1.5903    2.7941    1.2068    2.1713    1.6883    1.7432    1.3174    0.8440
      1.1674    2.5236    1.0437    1.9535    1.2814    1.4148    1.0169    0.8636
      1.6027    2.7960    0.7453    2.5218    1.5489    1.7272    1.2111    1.1892
      1.1722    1.9550    0.9199    1.1670    0.9255    1.4149    0.8365    0.9586
      2.0777    3.6459    1.6342    3.3564    2.3111    1.9884    2.0504    1.8345
      1.3518    2.2649    1.1801    2.3130    1.4051    1.6347    1.3638    1.1349
      2.3548    4.6495    2.3012    3.2876    2.0770    2.7815    2.1804    1.8499
      1.8623    3.3244    1.5384    3.0760    2.3067    2.0660    1.8787    1.8360
   
   D = 
   
      1.5903    2.7941    1.2068    2.1713    1.6883    1.7432    1.3174    0.8440
      1.1674    2.5236    1.0437    1.9535    1.2814    1.4148    1.0169    0.8636
      1.6027    2.7960    0.7453    2.5218    1.5489    1.7272    1.2111    1.1892
      1.1722    1.9550    0.9199    1.1670    0.9255    1.4149    0.8365    0.9586
      2.0777    3.6459    1.6342    3.3564    2.3111    1.9884    2.0504    1.8345
      1.3518    2.2649    1.1801    2.3130    1.4051    1.6347    1.3638    1.1349
      2.3548    4.6495    2.3012    3.2876    2.0770    2.7815    2.1804    1.8499
      1.8623    3.3244    1.5384    3.0760    2.3067    2.0660    1.8787    1.8360
   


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

   
      0.1597    0.3636    0.6060    0.2643    0.7958    0.2635
      0.6316    0.1743    0.8872    0.4447    0.0013    0.8867
      0.9914    0.9981    0.5888    0.0444    0.3280    0.6518
      0.7133    0.6828    0.6065    0.2586    0.6745    0.2702
      0.7264    0.9505    0.7422    0.3492    0.6393    0.8213
   
   
      0.6316
      0.9914
      0.7133
      0.7264
      0.9981
      0.6828
      0.9505
      0.6060
      0.8872
      0.5888
      0.6065
      0.7422
      0.7958
      0.6745
      0.6393
      0.8867
      0.6518
      0.8213
   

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

   
      8.4400    7.7253    9.3872    9.8097    4.0010    5.9976
      1.5576    3.0844    6.3860    7.0904    3.7005    7.1274
      5.3390    2.3808    6.0231    1.8313    9.7010    3.5518
      6.4467    7.9159    4.3514    7.6850    1.3458    7.5731
      0.8537    6.3737    9.8554    0.1056    4.2204    4.9024
   
   
      8.4400    7.7253    9.3872    9.8097    0.0000    5.9976
      0.0000    0.0000    6.3860    7.0904    0.0000    7.1274
      5.3390    0.0000    6.0231    0.0000    9.7010    0.0000
      6.4467    7.9159    0.0000    7.6850    0.0000    7.5731
      0.0000    6.3737    9.8554    0.0000    0.0000    0.0000
   
   
      8.4400    7.7253       NaN       NaN    0.0000    5.9976
      0.0000    0.0000    6.3860    7.0904    0.0000    7.1274
      5.3390    0.0000    6.0231    0.0000       NaN    0.0000
      6.4467    7.9159    0.0000    7.6850    0.0000    7.5731
      0.0000    6.3737       NaN    0.0000    0.0000    0.0000
   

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

   
      9.6826    6.5000    1.5119    2.1902    9.8504    4.2711
      6.5000    9.2692    0.8347    2.2021    3.9855    0.5649
      4.6695    6.5000    6.5000    6.5000    2.9213    0.4022
      2.2821    9.1331    0.9061    6.5000    9.1802    6.5000
      1.2776    6.5000    6.5000    6.5000    4.3849    4.2408
   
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
   

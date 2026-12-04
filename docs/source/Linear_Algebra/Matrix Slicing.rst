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
      0.5530    0.6562    0.9929    0.9387
   
   R1[2] = 0.9929320516392603
   C1 = 
      0.7018
      0.3415
      0.7063
      0.9673
      0.1697
      0.6272
      0.4693
      0.0585
   
   C1[5] = 0.6272139266401886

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
      0.9780    0.3110    0.2123    0.8417    0.5254
      0.4454    0.9121    0.3064    0.2734    0.8670
   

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
   
      0.6609    0.8424    0.0743    0.3068    0.4928    0.1190    0.0687    0.5506
      0.6656    0.4408    0.5380    0.1484    0.3795    0.7148    0.1042    0.0867
      0.6941    0.1327    0.1933    0.8164    0.5691    0.4331    0.8384    0.4424
      0.7944    0.0458    0.9181    0.7248    0.5751    0.5447    0.0431    0.9754
      0.0898    0.5094    0.8826    0.7601    0.6529    0.5224    0.3409    0.8484
      0.2925    0.2361    0.0723    0.4961    0.3652    0.5971    0.8616    0.9065
      0.3713    0.9680    0.2362    0.2774    0.7027    0.8093    0.6923    0.8375
      0.1755    0.7958    0.1812    0.3385    0.1745    0.4354    0.8570    0.2994
   
   B = 
   
      0.2250    0.6186    0.7673    0.3580    0.3823    0.0323    0.2335    0.8303
      0.3948    0.2116    0.4751    0.1699    0.1203    0.0530    0.0190    0.5765
      0.7372    0.3661    0.0393    0.5718    0.3419    0.0035    0.1946    0.3991
      0.4112    0.6802    0.8570    0.1804    0.5725    0.9567    0.5918    0.0787
      0.3894    0.0943    0.3867    0.8911    0.5946    0.2435    0.7849    0.5122
      0.2966    0.5323    0.9314    0.1994    0.6448    0.8227    0.7914    0.5793
      0.2101    0.1871    0.8599    0.2063    0.5769    0.0831    0.4862    0.1848
      0.6240    0.4976    0.8922    0.2555    0.9370    0.7215    0.8477    0.0028
   
   C = 
   
      1.2475    1.2196    2.0250    1.0953    1.4804    0.9807    1.3476    1.4237
      1.2172    1.2818    1.8480    1.1719    1.4044    0.9405    1.3441    1.6611
      1.4890    1.7447    3.0420    1.4082    2.3306    1.6949    2.2574    1.4927
      2.1749    2.1678    2.9256    1.8270    2.6701    2.0202    2.5242    1.7301
      2.1948    1.8290    2.7863    1.7335    2.5493    1.9894    2.4632    1.4827
      1.4824    1.5593    3.0117    1.1295    2.3976    1.8026    2.3270    1.1415
      1.9356    1.7529    3.3600    1.6269    2.6218    1.8282    2.5539    1.9414
      1.1904    1.1310    2.2871    0.8583    1.5780    1.0602    1.4437    1.2042
   
   D = 
   
      1.2475    1.2196    2.0250    1.0953    1.4804    0.9807    1.3476    1.4237
      1.2172    1.2818    1.8480    1.1719    1.4044    0.9405    1.3441    1.6611
      1.4890    1.7447    3.0420    1.4082    2.3306    1.6949    2.2574    1.4927
      2.1749    2.1678    2.9256    1.8270    2.6701    2.0202    2.5242    1.7301
      2.1948    1.8290    2.7863    1.7335    2.5493    1.9894    2.4632    1.4827
      1.4824    1.5593    3.0117    1.1295    2.3976    1.8026    2.3270    1.1415
      1.9356    1.7529    3.3600    1.6269    2.6218    1.8282    2.5539    1.9414
      1.1904    1.1310    2.2871    0.8583    1.5780    1.0602    1.4437    1.2042
   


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

   
      0.1201    0.1399    0.8559    0.6574    0.6367    0.7133
      0.9602    0.6037    0.4420    0.5123    0.7170    0.3591
      0.1023    0.5399    0.9730    0.4767    0.1827    0.6597
      0.1364    0.8412    0.2935    0.0546    0.6853    0.0068
      0.9208    0.5213    0.9760    0.7385    0.8775    0.5474
   
   
      0.9602
      0.9208
      0.6037
      0.5399
      0.8412
      0.5213
      0.8559
      0.9730
      0.9760
      0.6574
      0.5123
      0.7385
      0.6367
      0.7170
      0.6853
      0.8775
      0.7133
      0.6597
      0.5474
   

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

   
      6.4733    7.9293    7.6430    3.9945    1.0604    8.5514
      5.8028    8.1244    4.8097    7.7777    1.0505    7.3594
      8.7023    3.3991    0.6462    4.4095    0.3911    1.6560
      6.3644    1.6288    5.6218    3.8571    5.3056    9.0123
      0.2590    5.3775    5.3429    9.7492    3.9326    9.1019
   
   
      6.4733    7.9293    7.6430    0.0000    0.0000    8.5514
      5.8028    8.1244    0.0000    7.7777    0.0000    7.3594
      8.7023    0.0000    0.0000    0.0000    0.0000    0.0000
      6.3644    0.0000    5.6218    0.0000    5.3056    9.0123
      0.0000    5.3775    5.3429    9.7492    0.0000    9.1019
   
   
      6.4733    7.9293    7.6430    0.0000    0.0000    8.5514
      5.8028    8.1244    0.0000    7.7777    0.0000    7.3594
      8.7023    0.0000    0.0000    0.0000    0.0000    0.0000
      6.3644    0.0000    5.6218    0.0000    5.3056       NaN
      0.0000    5.3775    5.3429       NaN    0.0000       NaN
   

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

   
      3.8930    8.5747    6.5000    6.5000    6.5000    0.2521
      9.3168    6.5000    6.5000    6.5000    4.7738    1.2145
      1.6385    2.5471    1.2060    3.7123    6.5000    1.2224
      6.5000    4.6267    4.0977    6.5000    3.8811    4.9836
      6.5000    1.0511    0.2193    6.5000    6.5000    3.1114
   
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
   

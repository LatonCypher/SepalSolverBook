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
      0.9376    0.0106    0.6610    0.8467
   
   R1[2] = 0.6610132308852776
   C1 = 
      0.6025
      0.4336
      0.0577
      0.7846
      0.7278
      0.2786
      0.6386
      0.6414
   
   C1[5] = 0.2786483800276348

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
      0.1959    0.8705    0.4109    0.6158    0.1502
      0.8407    0.0426    0.1614    0.6248    0.3395
   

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
   
      0.0164    0.8594    0.6076    0.1449    0.5437    0.7928    0.7948    0.5679
      0.9174    0.0617    0.2033    0.9858    0.2786    0.5543    0.5824    0.1923
      0.0130    0.9545    0.7845    0.7735    0.8150    0.1087    0.1268    0.5921
      0.4234    0.3582    0.7505    0.6121    0.9256    0.4635    0.4852    0.8510
      0.6662    0.9851    0.7094    0.6556    0.8312    0.1012    0.3202    0.0102
      0.3577    0.7130    0.5319    0.7286    0.8123    0.7688    0.8127    0.6530
      0.0152    0.7318    0.1885    0.3571    0.1104    0.9496    0.4788    0.9884
      0.8748    0.8207    0.2592    0.1228    0.7219    0.2302    0.5519    0.2456
   
   B = 
   
      0.1311    0.9215    0.3434    0.2700    0.4243    0.8992    0.6044    0.9630
      0.1722    0.6141    0.7473    0.2960    0.3411    0.5764    0.4836    0.1218
      0.8657    0.2369    0.9168    0.0288    0.0177    0.1419    0.7889    0.3902
      0.5672    0.8205    0.3998    0.3874    0.5322    0.8515    0.0200    0.0586
      0.9324    0.9801    0.2228    0.1442    0.5840    0.8954    0.0386    0.1692
      0.5310    0.3017    0.4348    0.6122    0.0092    0.6191    0.1718    0.8263
      0.6129    0.5293    0.5069    0.3086    0.7090    0.6620    0.1813    0.5607
      0.5929    0.1486    0.2537    0.4242    0.8055    0.0126    0.3513    0.2703
   
   C = 
   
      2.5101    2.0828    2.2757    1.3824    1.7338    2.2307    1.4086    1.7123
      1.8910    2.5174    1.5887    1.2945    1.6741    2.7093    1.0436    1.9117
      2.5302    2.4053    2.1895    1.0826    1.8004    2.2203    1.3849    0.9390
      3.0252    2.7205    2.2156    1.4071    2.2153    2.6627    1.5359    1.8218
      2.2739    2.9411    2.2715    1.0308    1.7018    2.8449    1.5630    1.4833
      3.0943    3.0467    2.5276    1.7208    2.3759    3.1782    1.5355    2.0865
      1.9802    1.5960    1.7986    1.5287    1.6583    1.7824    1.1204    1.5373
      1.8293    2.5779    1.8035    1.0537    1.7340    2.5585    1.3864    1.7390
   
   D = 
   
      2.5101    2.0828    2.2757    1.3824    1.7338    2.2307    1.4086    1.7123
      1.8910    2.5174    1.5887    1.2945    1.6741    2.7093    1.0436    1.9117
      2.5302    2.4053    2.1895    1.0826    1.8004    2.2203    1.3849    0.9390
      3.0252    2.7205    2.2156    1.4071    2.2153    2.6627    1.5359    1.8218
      2.2739    2.9411    2.2715    1.0308    1.7018    2.8449    1.5630    1.4833
      3.0943    3.0467    2.5276    1.7208    2.3759    3.1782    1.5355    2.0865
      1.9802    1.5960    1.7986    1.5287    1.6583    1.7824    1.1204    1.5373
      1.8293    2.5779    1.8035    1.0537    1.7340    2.5585    1.3864    1.7390
   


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

   
      0.0242    0.2343    0.1303    0.1697    0.1404    0.9429
      0.3450    0.9461    0.8203    0.9395    0.0666    0.4765
      0.4673    0.4283    0.4511    0.0968    0.8149    0.2069
      0.4165    0.9158    0.8243    0.5776    0.3070    0.0029
      0.5907    0.3334    0.2610    0.0213    0.1176    0.4147
   
   
      0.5907
      0.9461
      0.9158
      0.8203
      0.8243
      0.9395
      0.5776
      0.8149
      0.9429
   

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

   
      4.6156    6.0365    5.6764    9.5852    8.7987    3.9801
      3.9653    7.6524    2.5003    2.4361    0.7189    6.8605
      3.4248    9.0635    2.0861    6.3138    5.4914    3.1034
      9.6129    0.7643    8.0570    2.3840    5.1971    3.3229
      9.2320    5.4887    9.2700    2.5594    9.8203    3.2732
   
   
      0.0000    6.0365    5.6764    9.5852    8.7987    0.0000
      0.0000    7.6524    0.0000    0.0000    0.0000    6.8605
      0.0000    9.0635    0.0000    6.3138    5.4914    0.0000
      9.6129    0.0000    8.0570    0.0000    5.1971    0.0000
      9.2320    5.4887    9.2700    0.0000    9.8203    0.0000
   
   
      0.0000    6.0365    5.6764       NaN    8.7987    0.0000
      0.0000    7.6524    0.0000    0.0000    0.0000    6.8605
      0.0000       NaN    0.0000    6.3138    5.4914    0.0000
         NaN    0.0000    8.0570    0.0000    5.1971    0.0000
         NaN    5.4887       NaN    0.0000       NaN    0.0000
   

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

   
      4.8421    4.5521    3.3025    6.5000    2.6122    8.9947
      2.3815    6.5000    1.6560    6.5000    6.5000    8.2869
      6.5000    0.4483    0.7584    6.5000    0.2515    2.5454
      2.8461    6.5000    9.5462    6.5000    8.0672    1.9796
      6.5000    6.5000    4.7182    0.0161    4.4269    8.8656
   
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
   

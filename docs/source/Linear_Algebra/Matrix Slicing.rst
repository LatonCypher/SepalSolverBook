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
      0.5746    0.5349    0.6932    0.7954
   
   R1[2] = 0.6932263840245269
   C1 = 
      0.1810
      0.1724
      0.1709
      0.4875
      0.7407
      0.5312
      0.2390
      0.7938
   
   C1[5] = 0.5312087818143566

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
      0.5867    0.7622    0.3193    0.8874    0.9756
      0.5003    0.7451    0.0517    0.9193    0.3750
   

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
   
      0.8036    0.7129    0.3394    0.5279    0.9516    0.4363    0.0940    0.5133
      0.3183    0.0618    0.1945    0.2186    0.0992    0.2331    0.7463    0.1096
      0.3880    0.0663    0.4285    0.7554    0.0927    0.3760    0.7038    0.7095
      0.9671    0.4514    0.2096    0.3201    0.8836    0.8074    0.6006    0.0656
      0.9105    0.9788    0.6741    0.9045    0.5770    0.9796    0.5042    0.1591
      0.8272    0.0688    0.4450    0.3624    0.4474    0.0134    0.0533    0.8856
      0.5910    0.3609    0.1922    0.0928    0.4365    0.4050    0.8601    0.3459
      0.8358    0.4032    0.8614    0.1175    0.2386    0.3855    0.6345    0.4683
   
   B = 
   
      0.9106    0.6036    0.1926    0.8702    0.1468    0.6697    0.6793    0.7621
      0.3580    0.3367    0.9274    0.8465    0.5302    0.8700    0.0952    0.6489
      0.3250    0.5057    0.6264    0.5311    0.4647    0.5938    0.7639    0.8393
      0.0245    0.3185    0.5702    0.9957    0.2474    0.6203    0.8347    0.0844
      0.4491    0.1817    0.8085    0.6851    0.9040    0.1624    0.8797    0.0592
      0.7650    0.0474    0.0251    0.8612    0.4144    0.8616    0.6651    0.3609
      0.7566    0.1403    0.3181    0.1163    0.6470    0.6130    0.3955    0.3857
      0.1387    0.1812    0.1258    0.0196    0.3644    0.5763    0.4224    0.2736
   
   C = 
   
      2.0136    1.3646    2.2043    3.0572    2.0732    2.5713    2.6950    1.7949
      1.1834    0.5346    0.7024    1.0080    0.9331    1.2558    1.1370    0.8723
      1.4949    0.9757    1.2328    1.8565    1.4316    2.2199    2.1374    1.3688
      2.5964    1.2387    1.8527    3.0256    2.1038    2.6087    2.7068    1.8263
      2.8329    1.7589    2.6926    4.1802    2.5015    3.7613    3.4073    2.5968
      1.3057    1.1127    1.1989    1.7168    1.2216    1.7301    2.0085    1.3732
      1.9366    0.8868    1.3019    1.7688    1.6352    2.0279    1.7996    1.4520
      2.1354    1.3488    1.6048    2.2216    1.7225    2.5247    2.2773    2.1576
   
   D = 
   
      2.0136    1.3646    2.2043    3.0572    2.0732    2.5713    2.6950    1.7949
      1.1834    0.5346    0.7024    1.0080    0.9331    1.2558    1.1370    0.8723
      1.4949    0.9757    1.2328    1.8565    1.4316    2.2199    2.1374    1.3688
      2.5964    1.2387    1.8527    3.0256    2.1038    2.6087    2.7068    1.8263
      2.8329    1.7589    2.6926    4.1802    2.5015    3.7613    3.4073    2.5968
      1.3057    1.1127    1.1989    1.7168    1.2216    1.7301    2.0085    1.3732
      1.9366    0.8868    1.3019    1.7688    1.6352    2.0279    1.7996    1.4520
      2.1354    1.3488    1.6048    2.2216    1.7225    2.5247    2.2773    2.1576
   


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

   
      0.8371    0.6477    0.7890    0.6916    0.9161    0.9363
      0.3724    0.7375    0.1969    0.8576    0.4509    0.1877
      0.8583    0.3101    0.1566    0.0817    0.5596    0.6888
      0.9986    0.8300    0.3776    0.8712    0.0726    0.0960
      0.9274    0.6351    0.0696    0.2281    0.1143    0.6311
   
   
      0.8371
      0.8583
      0.9986
      0.9274
      0.6477
      0.7375
      0.8300
      0.6351
      0.7890
      0.6916
      0.8576
      0.8712
      0.9161
      0.5596
      0.9363
      0.6888
      0.6311
   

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

   
      4.5649    0.0454    0.9583    7.1976    7.1749    8.8972
      5.7232    0.1947    9.2788    0.4946    7.7226    6.1600
      8.9726    8.0530    9.8412    8.3929    2.9492    2.9262
      3.9423    5.1855    3.7444    2.8447    1.3927    2.4100
      9.0988    6.2187    3.1135    2.6400    2.4442    7.4774
   
   
      0.0000    0.0000    0.0000    7.1976    7.1749    8.8972
      5.7232    0.0000    9.2788    0.0000    7.7226    6.1600
      8.9726    8.0530    9.8412    8.3929    0.0000    0.0000
      0.0000    5.1855    0.0000    0.0000    0.0000    0.0000
      9.0988    6.2187    0.0000    0.0000    0.0000    7.4774
   
   
      0.0000    0.0000    0.0000    7.1976    7.1749    8.8972
      5.7232    0.0000       NaN    0.0000    7.7226    6.1600
      8.9726    8.0530       NaN    8.3929    0.0000    0.0000
      0.0000    5.1855    0.0000    0.0000    0.0000    0.0000
         NaN    6.2187    0.0000    0.0000    0.0000    7.4774
   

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

   
      1.1662    6.5000    9.1131    6.5000    6.5000    3.2492
      3.5115    0.8361    6.5000    3.5937    6.5000    9.0331
      4.1427    8.8244    1.6712    6.5000    6.5000    6.5000
      1.1943    6.5000    4.1115    4.9678    1.8766    6.5000
      8.6395    9.8419    1.0075    4.4972    4.0327    4.2621
   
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
   

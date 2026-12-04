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
      0.5651    0.6930    0.5415    0.8022
   
   R1[2] = 0.5415248414546084
   C1 = 
      0.3286
      0.6389
      0.0258
      0.5688
      0.8268
      0.6158
      0.4576
      0.4415
   
   C1[5] = 0.6158312550705352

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
      0.5461    0.2583    0.8438    0.2525    0.4978
      0.1346    0.8398    0.5565    0.1659    0.3402
   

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
   
      0.2794    0.4222    0.5213    0.8615    0.1250    0.2496    0.1360    0.0507
      0.5509    0.1701    0.4823    0.7188    0.5207    0.9007    0.8742    0.9257
      0.9761    0.4109    0.0887    0.2399    0.1958    0.4947    0.0823    0.1375
      0.1463    0.1949    0.1294    0.1281    0.1904    0.8844    0.2683    0.1170
      0.5403    0.9367    0.4180    0.8591    0.4150    0.9129    0.3865    0.3658
      0.5971    0.4872    0.6826    0.4280    0.3150    0.1401    0.7702    0.5846
      0.6513    0.8778    0.4954    0.9316    0.0836    0.4183    0.6058    0.0997
      0.8325    0.8322    0.4521    0.4274    0.7022    0.4539    0.6049    0.1718
   
   B = 
   
      0.7002    0.5997    0.7404    0.1511    0.5570    0.3130    0.3524    0.1509
      0.5121    0.2213    0.7749    0.4559    0.4637    0.7589    0.6199    0.0686
      0.4324    0.7740    0.8367    0.6614    0.9240    0.7710    0.8959    0.7885
      0.3577    0.8588    0.8713    0.8062    0.6961    0.7272    0.5080    0.1539
      0.0407    0.9590    0.3021    0.1199    0.6355    0.9233    0.0815    0.8570
      0.2005    0.8790    0.8679    0.7218    0.0713    0.6267    0.3867    0.9919
      0.2947    0.2101    0.5689    0.3122    0.4993    0.4994    0.2261    0.1268
      0.0664    0.7858    0.8878    0.7509    0.2629    0.1046    0.4692    0.9799
   
   C = 
   
      1.0440    1.8120    2.0977    1.5498    1.6113    1.7814    1.4262    1.0364
      1.4594    3.5607    3.8277    2.7400    2.4068    2.7747    2.1196    2.9432
      1.1586    1.6988    1.9817    1.0964    1.2201    1.4064    1.0904    1.0859
      0.5760    1.4493    1.5609    1.1327    0.7295    1.2630    0.8265    1.3463
      1.6842    3.1616    3.6864    2.5818    2.3376    3.0135    2.2279    2.2761
      1.4225    2.4082    2.9375    1.9272    2.2356    2.2186    1.8697    1.8070
      1.7254    2.4218    3.2101    2.1534    2.2877    2.5817    2.0431    1.3536
      1.6666    2.7348    3.1146    1.8785    2.3907    2.8043    1.8816    1.9020
   
   D = 
   
      1.0440    1.8120    2.0977    1.5498    1.6113    1.7814    1.4262    1.0364
      1.4594    3.5607    3.8277    2.7400    2.4068    2.7747    2.1196    2.9432
      1.1586    1.6988    1.9817    1.0964    1.2201    1.4064    1.0904    1.0859
      0.5760    1.4493    1.5609    1.1327    0.7295    1.2630    0.8265    1.3463
      1.6842    3.1616    3.6864    2.5818    2.3376    3.0135    2.2279    2.2761
      1.4225    2.4082    2.9375    1.9272    2.2356    2.2186    1.8697    1.8070
      1.7254    2.4218    3.2101    2.1534    2.2877    2.5817    2.0431    1.3536
      1.6666    2.7348    3.1146    1.8785    2.3907    2.8043    1.8816    1.9020
   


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

   
      0.9599    0.0313    0.3210    0.3387    0.0876    0.1359
      0.1248    0.9219    0.6218    0.8263    0.2376    0.4480
      0.7692    0.5433    0.4665    0.7457    0.3032    0.9880
      0.6785    0.6839    0.6850    0.1090    0.0390    0.3526
      0.4451    0.9084    0.8240    0.9250    0.1652    0.3693
   
   
      0.9599
      0.7692
      0.6785
      0.9219
      0.5433
      0.6839
      0.9084
      0.6218
      0.6850
      0.8240
      0.8263
      0.7457
      0.9250
      0.9880
   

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

   
      6.4754    9.2587    8.2267    1.7937    3.2645    2.9954
      2.2314    9.5439    1.7892    7.4818    2.7746    9.5477
      6.0193    0.9574    3.1246    9.2327    3.5190    6.7769
      0.0653    0.1759    0.6838    6.9209    6.3841    3.9180
      4.5754    8.5369    8.7737    0.8531    5.3800    0.1155
   
   
      6.4754    9.2587    8.2267    0.0000    0.0000    0.0000
      0.0000    9.5439    0.0000    7.4818    0.0000    9.5477
      6.0193    0.0000    0.0000    9.2327    0.0000    6.7769
      0.0000    0.0000    0.0000    6.9209    6.3841    0.0000
      0.0000    8.5369    8.7737    0.0000    5.3800    0.0000
   
   
      6.4754       NaN    8.2267    0.0000    0.0000    0.0000
      0.0000       NaN    0.0000    7.4818    0.0000       NaN
      6.0193    0.0000    0.0000       NaN    0.0000    6.7769
      0.0000    0.0000    0.0000    6.9209    6.3841    0.0000
      0.0000    8.5369    8.7737    0.0000    5.3800    0.0000
   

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

   
      6.5000    0.7095    3.3208    6.5000    6.5000    3.2249
      2.4309    9.3193    4.1349    2.7236    6.5000    9.5735
      0.0003    6.5000    3.0804    4.4036    9.5406    2.6028
      9.4261    0.0231    8.8946    2.8086    6.5000    0.1846
      6.5000    3.2210    6.5000    3.6037    8.7603    9.3602
   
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
   

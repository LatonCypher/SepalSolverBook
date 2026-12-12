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
      0.3547    0.0495    0.1943    0.5894
   
   R1[2] = 0.19428481168828338
   C1 = 
      0.7539
      0.2846
      0.2501
      0.5419
      0.5474
      0.1699
      0.9478
      0.9563
   
   C1[5] = 0.1698880200873013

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
      0.0498    0.9548    0.9799    0.5047    0.6928
      0.7292    0.8387    0.3582    0.2660    0.1531
   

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
   
      0.0246    0.6428    0.0579    0.5489    0.4860    0.8642    0.9240    0.1484
      0.6103    0.4357    0.2815    0.1654    0.3410    0.7525    0.1749    0.7743
      0.4210    0.8476    0.4326    0.6278    0.3007    0.5667    0.3811    0.2415
      0.2984    0.1025    0.5523    0.1001    0.3681    0.2094    0.4558    0.2731
      0.7700    0.3247    0.7389    0.1375    0.1575    0.4261    0.3714    0.6973
      0.1893    0.2599    0.6561    0.5373    0.4880    0.8872    0.3429    0.2858
      0.1442    0.8324    0.0917    0.5542    0.6420    0.1823    0.6067    0.4433
      0.9646    0.1941    0.1840    0.4299    0.1223    0.0311    0.0013    0.6370
   
   B = 
   
      0.3231    0.7811    0.3623    0.0053    0.5348    0.8451    0.5220    0.4335
      0.9657    0.6899    0.2753    0.7138    0.3313    0.1504    0.5927    0.6841
      0.5722    0.5961    0.7606    0.0529    0.8590    0.6496    0.5071    0.8291
      0.7692    0.8705    0.3851    0.6366    0.4162    0.6560    0.2036    0.0390
      0.0456    0.7628    0.3175    0.5914    0.3596    0.5974    0.0506    0.6667
      0.4682    0.8822    0.3957    0.8459    0.9204    0.5293    0.9259    0.3593
      0.1397    0.2364    0.7501    0.1835    0.7828    0.4478    0.8133    0.7491
      0.1262    0.0374    0.6622    0.5573    0.7345    0.0197    0.8830    0.1536
   
   C = 
   
      1.6587    2.3321    1.7289    2.0822    2.3067    1.6796    2.2422    1.8693
      1.3962    2.0833    1.6689    1.7362    2.3022    1.5682    2.2932    1.5500
      2.0478    2.5464    1.7222    1.8915    2.2442    1.8311    2.1324    1.8721
      0.8014    1.3036    1.3174    0.7983    1.5921    1.2322    1.3413    1.3653
      1.4376    1.9956    1.9424    1.2728    2.4630    1.7695    2.3174    1.8173
      1.6225    2.4327    1.7986    1.8246    2.4450    1.8980    2.0724    1.7696
      1.5845    2.0345    1.5892    1.8448    1.8614    1.4305    1.8141    1.7456
      1.0359    1.5162    1.1824    0.8810    1.4586    1.3486    1.3979    0.9117
   
   D = 
   
      1.6587    2.3321    1.7289    2.0822    2.3067    1.6796    2.2422    1.8693
      1.3962    2.0833    1.6689    1.7362    2.3022    1.5682    2.2932    1.5500
      2.0478    2.5464    1.7222    1.8915    2.2442    1.8311    2.1324    1.8721
      0.8014    1.3036    1.3174    0.7983    1.5921    1.2322    1.3413    1.3653
      1.4376    1.9956    1.9424    1.2728    2.4630    1.7695    2.3174    1.8173
      1.6225    2.4327    1.7986    1.8246    2.4450    1.8980    2.0724    1.7696
      1.5845    2.0345    1.5892    1.8448    1.8614    1.4305    1.8141    1.7456
      1.0359    1.5162    1.1824    0.8810    1.4586    1.3486    1.3979    0.9117
   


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

   
      0.3367    0.9700    0.6381    0.8662    0.1482    0.7591
      0.1010    0.5035    0.9974    0.7244    0.7553    0.5384
      0.1717    0.5754    0.4770    0.6091    0.7293    0.3807
      0.0384    0.4157    0.4470    0.9689    0.8869    0.8150
      0.0429    0.8493    0.5349    0.2266    0.6190    0.8437
   
   
      0.9700
      0.5035
      0.5754
      0.8493
      0.6381
      0.9974
      0.5349
      0.8662
      0.7244
      0.6091
      0.9689
      0.7553
      0.7293
      0.8869
      0.6190
      0.7591
      0.5384
      0.8150
      0.8437
   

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

   
      3.6258    0.1825    7.3733    5.9086    0.4344    3.8876
      4.9430    1.2356    6.3587    3.6761    3.1306    2.3704
      9.5884    7.4040    7.2920    8.0660    1.4593    3.1431
      1.3979    2.8231    1.3822    4.7272    6.5240    2.9477
      5.5707    9.2932    9.0151    4.7054    9.9379    4.1793
   
   
      0.0000    0.0000    7.3733    5.9086    0.0000    0.0000
      0.0000    0.0000    6.3587    0.0000    0.0000    0.0000
      9.5884    7.4040    7.2920    8.0660    0.0000    0.0000
      0.0000    0.0000    0.0000    0.0000    6.5240    0.0000
      5.5707    9.2932    9.0151    0.0000    9.9379    0.0000
   
   
      0.0000    0.0000    7.3733    5.9086    0.0000    0.0000
      0.0000    0.0000    6.3587    0.0000    0.0000    0.0000
         NaN    7.4040    7.2920    8.0660    0.0000    0.0000
      0.0000    0.0000    0.0000    0.0000    6.5240    0.0000
      5.5707       NaN       NaN    0.0000       NaN    0.0000
   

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

   
      9.6132    6.5000    9.5692    8.0916    8.6465    6.5000
      8.6267    0.3017    6.5000    8.9320    1.6765    8.5833
      0.5629    8.2084    0.3564    1.4968    6.5000    1.0309
      0.5593    6.5000    1.8529    0.8180    2.0022    6.5000
      9.6373    1.7253    6.5000    3.5051    6.5000    6.5000
   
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
   

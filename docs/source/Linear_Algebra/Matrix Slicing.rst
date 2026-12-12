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
      0.8255    0.0489    0.8525    0.4396
   
   R1[2] = 0.8525392538885124
   C1 = 
      0.2942
      0.3033
      0.4604
      0.1752
      0.1020
      0.2062
      0.5596
      0.2616
   
   C1[5] = 0.20622979602538838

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
      0.9757    0.9204    0.7548    0.6382    0.5862
      0.9649    0.1461    0.0923    0.2602    0.4606
   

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
   
      0.9889    0.0761    0.7187    0.6660    0.8104    0.6500    0.9418    0.2511
      0.4972    0.3835    0.2871    0.7604    0.3974    0.2285    0.4324    0.7211
      0.5466    0.8419    0.5467    0.7109    0.3849    0.3399    0.8838    0.2308
      0.0275    0.6077    0.7077    0.2141    0.5288    0.4418    0.7070    0.5580
      0.1558    0.5694    0.8779    0.6276    0.7648    0.4989    0.8276    0.3421
      0.3365    0.6102    0.0854    0.2243    0.1987    0.2291    0.1177    0.9933
      0.1387    0.7028    0.5944    0.0891    0.0677    0.5679    0.3913    0.4739
      0.4602    0.2782    0.0149    0.7296    0.5997    0.1858    0.7851    0.5738
   
   B = 
   
      0.8106    0.5477    0.5715    0.2102    0.8568    0.9196    0.2466    0.3556
      0.5226    0.7256    0.9185    0.0179    0.9309    0.0701    0.4269    0.2488
      0.7737    0.6142    0.5628    0.3529    0.1867    0.1270    0.9558    0.5018
      0.0636    0.2195    0.5933    0.4596    0.1138    0.4534    0.8552    0.2361
      0.1403    0.7244    0.4099    0.2810    0.4222    0.4066    0.5629    0.5001
      0.0779    0.7840    0.9341    0.8055    0.9644    0.6509    0.1228    0.2135
      0.7964    0.5096    0.8334    0.8688    0.7095    0.3608    0.1167    0.5841
      0.9203    0.1287    0.0630    0.6683    0.6201    0.0099    0.5696    0.2165
   
   C = 
   
      2.5851    2.7933    3.1748    2.5063    2.9211    2.4029    2.3217    2.0369
      1.9554    1.6739    2.0312    1.7154    2.0652    1.3388    1.9240    1.2520
      2.3479    2.4274    3.0415    1.9537    2.6955    1.6524    2.1178    1.6773
      2.0862    2.0992    2.3531    1.8565    2.2428    1.0182    1.8780    1.4593
      2.2630    2.5863    2.9692    2.2056    2.5022    1.5169    2.4405    1.8322
      1.7255    1.2401    1.3901    1.2214    1.9022    0.7470    1.3365    0.7994
      1.7468    1.7252    2.0264    1.4257    2.0420    0.8358    1.4020    1.0298
      1.8283    1.6773    2.0697    1.8261    2.0844    1.4292    1.6494    1.3350
   
   D = 
   
      2.5851    2.7933    3.1748    2.5063    2.9211    2.4029    2.3217    2.0369
      1.9554    1.6739    2.0312    1.7154    2.0652    1.3388    1.9240    1.2520
      2.3479    2.4274    3.0415    1.9537    2.6955    1.6524    2.1178    1.6773
      2.0862    2.0992    2.3531    1.8565    2.2428    1.0182    1.8780    1.4593
      2.2630    2.5863    2.9692    2.2056    2.5022    1.5169    2.4405    1.8322
      1.7255    1.2401    1.3901    1.2214    1.9022    0.7470    1.3365    0.7994
      1.7468    1.7252    2.0264    1.4257    2.0420    0.8358    1.4020    1.0298
      1.8283    1.6773    2.0697    1.8261    2.0844    1.4292    1.6494    1.3350
   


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

   
      0.7060    0.7610    0.5444    0.6151    0.9157    0.8350
      0.6544    0.9215    0.5937    0.1008    0.9508    0.9777
      0.9591    0.2082    0.4481    0.6982    0.4122    0.6370
      0.6515    0.6737    0.9165    0.3259    0.3184    0.9555
      0.8141    0.2828    0.5844    0.8112    0.6867    0.9173
   
   
      0.7060
      0.6544
      0.9591
      0.6515
      0.8141
      0.7610
      0.9215
      0.6737
      0.5444
      0.5937
      0.9165
      0.5844
      0.6151
      0.6982
      0.8112
      0.9157
      0.9508
      0.6867
      0.8350
      0.9777
      0.6370
      0.9555
      0.9173
   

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

   
      8.5168    7.7552    2.9957    7.1132    0.6279    2.3536
      1.7742    1.3227    1.2151    7.5862    0.0436    8.8531
      1.5406    5.0436    5.2135    1.4245    8.3789    6.6790
      4.9281    3.2050    3.1510    7.3907    9.8832    3.2215
      5.1948    1.7667    3.6779    4.7420    8.7412    4.8761
   
   
      8.5168    7.7552    0.0000    7.1132    0.0000    0.0000
      0.0000    0.0000    0.0000    7.5862    0.0000    8.8531
      0.0000    5.0436    5.2135    0.0000    8.3789    6.6790
      0.0000    0.0000    0.0000    7.3907    9.8832    0.0000
      5.1948    0.0000    0.0000    0.0000    8.7412    0.0000
   
   
      8.5168    7.7552    0.0000    7.1132    0.0000    0.0000
      0.0000    0.0000    0.0000    7.5862    0.0000    8.8531
      0.0000    5.0436    5.2135    0.0000    8.3789    6.6790
      0.0000    0.0000    0.0000    7.3907       NaN    0.0000
      5.1948    0.0000    0.0000    0.0000    8.7412    0.0000
   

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

   
      6.5000    6.5000    6.5000    3.1837    6.5000    4.4271
      1.5620    0.2617    3.0467    0.1297    2.8976    3.7431
      6.5000    1.1325    6.5000    6.5000    6.5000    9.1073
      0.1019    8.5925    1.4892    2.8139    9.4475    9.0036
      6.5000    8.5445    0.9243    6.5000    3.5932    6.5000
   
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
   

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
      0.0560    0.4897    0.6311    0.8000
   
   R1[2] = 0.631138297723368
   C1 = 
      0.8291
      0.2894
      0.6474
      0.8864
      0.8617
      0.5324
      0.3882
      0.7816
   
   C1[5] = 0.5324067679608044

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
      0.0283    0.4111    0.7992    0.4380    0.8896
      0.2860    0.1073    0.8111    0.3168    0.2427
   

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
   
      0.0983    0.5432    0.1273    0.1548    0.4241    0.9089    0.6965    0.3075
      0.2998    0.0446    0.3392    0.6638    0.9365    0.4692    0.2052    0.6288
      0.6064    0.7333    0.3065    0.1002    0.8887    0.4258    0.0506    0.8912
      0.8923    0.9790    0.7401    0.0601    0.6729    0.0662    0.4358    0.5694
      0.8536    0.1405    0.5540    0.4463    0.9808    0.2078    0.0019    0.7614
      0.7949    0.6096    0.2020    0.6469    0.8022    0.2162    0.1049    0.1265
      0.4559    0.7566    0.0552    0.2387    0.5304    0.2368    0.3046    0.5059
      0.4218    0.6047    0.3397    0.9687    0.5255    0.0608    0.6527    0.5264
   
   B = 
   
      0.8453    0.1604    0.2078    0.6554    0.9408    0.7395    0.3656    0.4206
      0.6167    0.2096    0.7393    0.5895    0.6835    0.2462    0.3789    0.7896
      0.7928    0.8906    0.7947    0.7823    0.6742    0.7950    0.3031    0.3247
      0.5853    0.5574    0.2082    0.1035    0.9893    0.5644    0.0441    0.4519
      0.7041    0.3981    0.5423    0.9638    0.2204    0.7898    0.9145    0.1023
      0.7528    0.1945    0.8397    0.3911    0.9483    0.0844    0.8628    0.5130
      0.6132    0.5278    0.4949    0.3573    0.6905    0.1883    0.3497    0.3299
      0.7450    0.0411    0.2461    0.8196    0.9393    0.3007    0.9612    0.2597
   
   C = 
   
      2.2487    1.0552    1.9690    1.7655    2.4279    1.0302    1.9984    1.4009
      2.5452    1.3277    1.6611    2.2316    2.5815    1.8839    2.1960    1.1389
      2.9078    1.0798    2.0164    2.8515    2.8491    1.9445    2.6513    1.5363
      3.1949    1.5751    2.2861    3.0439    3.1137    2.3134    2.2962    1.8102
      2.9241    1.3717    1.7091    2.7732    2.8439    2.3797    2.3617    1.2568
      2.4729    1.2177    1.6107    2.1042    2.5138    1.9732    1.6898    1.4340
      2.1509    0.8527    1.5094    1.9401    2.2464    1.3504    1.7628    1.3226
      2.7739    1.6241    1.7949    2.1938    3.1161    1.9789    1.7963    1.6399
   
   D = 
   
      2.2487    1.0552    1.9690    1.7655    2.4279    1.0302    1.9984    1.4009
      2.5452    1.3277    1.6611    2.2316    2.5815    1.8839    2.1960    1.1389
      2.9078    1.0798    2.0164    2.8515    2.8491    1.9445    2.6513    1.5363
      3.1949    1.5751    2.2861    3.0439    3.1137    2.3134    2.2962    1.8102
      2.9241    1.3717    1.7091    2.7732    2.8439    2.3797    2.3617    1.2568
      2.4729    1.2177    1.6107    2.1042    2.5138    1.9732    1.6898    1.4340
      2.1509    0.8527    1.5094    1.9401    2.2464    1.3504    1.7628    1.3226
      2.7739    1.6241    1.7949    2.1938    3.1161    1.9789    1.7963    1.6399
   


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

   
      0.3970    0.4962    0.7000    0.3275    0.6493    0.3580
      0.9565    0.7181    0.4367    0.1945    0.9577    0.6398
      0.4082    0.1397    0.6890    0.6098    0.3234    0.0427
      0.2737    0.3793    0.8371    0.3152    0.1715    0.0901
      0.7061    0.5475    0.1445    0.4604    0.0444    0.5829
   
   
      0.9565
      0.7061
      0.7181
      0.5475
      0.7000
      0.6890
      0.8371
      0.6098
      0.6493
      0.9577
      0.6398
      0.5829
   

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

   
      2.9077    8.7004    0.7013    3.8088    4.0564    3.1240
      3.5085    7.9599    7.0388    5.3218    2.6681    8.5432
      4.1780    0.3295    7.6469    1.3958    8.3154    5.8088
      5.3766    2.2317    2.4820    0.0201    1.8504    2.9207
      0.4404    9.8992    5.8760    9.2167    4.0815    2.4631
   
   
      0.0000    8.7004    0.0000    0.0000    0.0000    0.0000
      0.0000    7.9599    7.0388    5.3218    0.0000    8.5432
      0.0000    0.0000    7.6469    0.0000    8.3154    5.8088
      5.3766    0.0000    0.0000    0.0000    0.0000    0.0000
      0.0000    9.8992    5.8760    9.2167    0.0000    0.0000
   
   
      0.0000    8.7004    0.0000    0.0000    0.0000    0.0000
      0.0000    7.9599    7.0388    5.3218    0.0000    8.5432
      0.0000    0.0000    7.6469    0.0000    8.3154    5.8088
      5.3766    0.0000    0.0000    0.0000    0.0000    0.0000
      0.0000       NaN    5.8760       NaN    0.0000    0.0000
   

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

   
      0.9784    9.0184    2.7600    8.8377    3.2830    6.5000
      4.7676    6.5000    1.4091    1.7595    4.9140    6.5000
      8.0346    8.6671    8.5938    6.5000    9.0398    3.9382
      0.8049    8.9703    2.9933    4.0776    3.8556    6.5000
      1.5051    9.6911    6.5000    2.0385    4.5434    3.6228
   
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
   

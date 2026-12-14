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
      0.7390    0.3638    0.8627    0.9882
   
   R1[2] = 0.8626568688000812
   C1 = 
      0.9916
      0.2740
      0.4140
      0.1631
      0.7710
      0.4078
      0.7456
      0.0244
   
   C1[5] = 0.40784353426967224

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
      0.8266    0.2515    0.5532    0.0035    0.7423
      0.0369    0.3756    0.9292    0.6143    0.3794
   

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
   
      0.6545    0.4611    0.3036    0.4905    0.3086    0.6562    0.2226    0.5701
      0.8395    0.0294    0.8637    0.0860    0.7510    0.6003    0.9933    0.9184
      0.6781    0.2914    0.0167    0.5960    0.1197    0.6854    0.1292    0.0988
      0.7540    0.5917    0.7537    0.8589    0.0816    0.9970    0.8335    0.3395
      0.8351    0.7686    0.8964    0.8267    0.2493    0.4675    0.4227    0.9779
      0.2095    0.1707    0.5632    0.5469    0.7178    0.3217    0.0147    0.8763
      0.1901    0.6947    0.6289    0.2549    0.7307    0.2246    0.2995    0.8640
      0.2467    0.7857    0.2273    0.1370    0.2755    0.3296    0.6450    0.4854
   
   B = 
   
      0.4396    0.9380    0.1103    0.3548    0.5626    0.8804    0.0443    0.7721
      0.6821    0.6013    0.8199    0.2868    0.7589    0.2184    0.9003    0.4386
      0.0417    0.0763    0.9701    0.4152    0.7209    0.0708    0.7524    0.1957
      0.3482    0.3902    0.6356    0.6744    0.0093    0.7320    0.1068    0.9517
      0.4293    0.8897    0.1631    0.1371    0.6019    0.9584    0.8276    0.6645
      0.0156    0.9326    0.2243    0.6610    0.9324    0.7020    0.9798    0.8933
      0.9855    0.0893    0.4539    0.4423    0.1228    0.2536    0.7528    0.0203
      0.7527    0.9445    0.5838    0.9654    0.9164    0.2588    0.1178    0.5708
   
   C = 
   
      1.5769    2.5506    1.6879    1.9462    2.2890    2.0178    1.8579    2.3549
      2.4570    3.0887    2.2535    2.5486    3.0934    2.5004    2.7882    2.4916
      0.9689    1.8956    0.9983    1.3550    1.4378    1.7523    1.2481    1.9727
      2.1931    2.8532    2.6588    2.6959    2.8168    2.5525    2.9366    2.9621
      2.4837    3.2558    3.0257    2.9208    3.2412    2.4992    2.5895    3.0942
      1.4097    2.3231    1.7645    1.8895    2.1954    1.8062    1.6686    2.1321
      1.9350    2.4457    2.1725    1.9149    2.5677    1.7076    2.2862    2.0025
      1.8260    1.8432    1.6740    1.5092    1.8974    1.2898    1.9976    1.4776
   
   D = 
   
      1.5769    2.5506    1.6879    1.9462    2.2890    2.0178    1.8579    2.3549
      2.4570    3.0887    2.2535    2.5486    3.0934    2.5004    2.7882    2.4916
      0.9689    1.8956    0.9983    1.3550    1.4378    1.7523    1.2481    1.9727
      2.1931    2.8532    2.6588    2.6959    2.8168    2.5525    2.9366    2.9621
      2.4837    3.2558    3.0257    2.9208    3.2412    2.4992    2.5895    3.0942
      1.4097    2.3231    1.7645    1.8895    2.1954    1.8062    1.6686    2.1321
      1.9350    2.4457    2.1725    1.9149    2.5677    1.7076    2.2862    2.0025
      1.8260    1.8432    1.6740    1.5092    1.8974    1.2898    1.9976    1.4776
   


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

   
      0.5454    0.1720    0.6408    0.1800    0.6318    0.4490
      0.6968    0.9025    0.4959    0.6568    0.0691    0.2279
      0.3724    0.0034    0.8486    0.4010    0.7380    0.3379
      0.1366    0.0679    0.7423    0.7236    0.6049    0.7014
      0.0698    0.4258    0.4836    0.7034    0.7918    0.8197
   
   
      0.5454
      0.6968
      0.9025
      0.6408
      0.8486
      0.7423
      0.6568
      0.7236
      0.7034
      0.6318
      0.7380
      0.6049
      0.7918
      0.7014
      0.8197
   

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

   
      6.9273    8.2681    6.8627    5.3682    5.1268    9.4358
      8.1867    5.0707    3.4596    6.6771    0.0870    5.9844
      4.5089    1.1988    6.4466    6.4660    6.5660    9.5694
      3.9478    4.1038    1.7232    5.3177    4.4983    0.3857
      3.6465    0.1507    9.3130    9.8517    4.8598    5.7154
   
   
      6.9273    8.2681    6.8627    5.3682    5.1268    9.4358
      8.1867    5.0707    0.0000    6.6771    0.0000    5.9844
      0.0000    0.0000    6.4466    6.4660    6.5660    9.5694
      0.0000    0.0000    0.0000    5.3177    0.0000    0.0000
      0.0000    0.0000    9.3130    9.8517    0.0000    5.7154
   
   
      6.9273    8.2681    6.8627    5.3682    5.1268       NaN
      8.1867    5.0707    0.0000    6.6771    0.0000    5.9844
      0.0000    0.0000    6.4466    6.4660    6.5660       NaN
      0.0000    0.0000    0.0000    5.3177    0.0000    0.0000
      0.0000    0.0000       NaN       NaN    0.0000    5.7154
   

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

   
      1.0226    0.8773    9.2373    1.6953    6.5000    6.5000
      2.2665    3.7971    8.2695    2.6898    6.5000    4.4849
      4.4743    4.2651    6.5000    3.5768    0.6771    2.4971
      0.3565    6.5000    0.2917    0.1483    6.5000    1.9686
      9.4219    8.7900    3.8771    3.6155    3.1093    3.0657
   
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
   

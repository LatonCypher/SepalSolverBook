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
      0.6954    0.9475    0.1068    0.6059
   
   R1[2] = 0.10680943770456897
   C1 = 
      0.4513
      0.9547
      0.0367
      0.1222
      0.6314
      0.6571
      0.9164
      0.0543
   
   C1[5] = 0.657078660740737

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
      0.9179    0.1905    0.9974    0.0985    0.3141
      0.5526    0.5833    0.2418    0.8256    0.4620
   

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
   
      0.6587    0.6988    0.5534    0.1627    0.9392    0.5621    0.3932    0.5484
      0.5207    0.3144    0.5793    0.0198    0.5346    0.4604    0.1661    0.6642
      0.8867    0.0353    0.9875    0.7762    0.4036    0.1928    0.7160    0.6800
      0.8416    0.9786    0.7077    0.0532    0.1721    0.8362    0.5922    0.7273
      0.2716    0.5234    0.6741    0.1325    0.5919    0.8381    0.0561    0.6282
      0.7167    0.0640    0.2985    0.6936    0.6242    0.6071    0.2190    0.9935
      0.4439    0.4688    0.6092    0.1856    0.4476    0.8831    0.4751    0.1958
      0.9670    0.2814    0.4842    0.7994    0.9107    0.4178    0.5514    0.4633
   
   B = 
   
      0.1186    0.7631    0.6153    0.2824    0.1226    0.4806    0.6941    0.2265
      0.2794    0.4831    0.0753    0.1633    0.6145    0.3528    0.9231    0.3853
      0.6563    0.7008    0.7253    0.4727    0.4048    0.0234    0.4141    0.5242
      0.0216    0.0593    0.8138    0.6048    0.4100    0.1649    0.0802    0.9311
      0.1847    0.6754    0.0800    0.5008    0.3518    0.5360    0.0648    0.6989
      0.8589    0.4021    0.6201    0.5355    0.5908    0.0491    0.8502    0.5551
      0.0725    0.3994    0.9627    0.5594    0.6943    0.4613    0.7911    0.4150
      0.7654    0.4922    0.8670    0.7288    0.2847    0.9064    0.8311    0.4582
   
   C = 
   
      1.7446    2.5249    2.2693    2.0511    1.8925    1.8123    2.6500    2.2428
      1.5447    1.8957    1.8443    1.5754    1.2641    1.3657    2.0025    1.5636
      1.5923    2.4024    3.3266    2.3938    1.7949    1.7622    2.4407    2.4525
      2.1885    2.6610    2.8810    2.1595    2.1856    1.8407    3.5799    2.1516
      1.9378    2.0087    1.9690    1.7954    1.6034    1.3066    2.2789    1.9300
      1.7268    2.0702    2.7253    2.2577    1.5456    1.8543    2.2913    2.3086
      1.6130    1.9467    2.1119    1.7077    1.7301    1.1036    2.3264    1.8632
      1.4500    2.4919    2.8823    2.3573    1.8973    1.8901    2.4311    2.6351
   
   D = 
   
      1.7446    2.5249    2.2693    2.0511    1.8925    1.8123    2.6500    2.2428
      1.5447    1.8957    1.8443    1.5754    1.2641    1.3657    2.0025    1.5636
      1.5923    2.4024    3.3266    2.3938    1.7949    1.7622    2.4407    2.4525
      2.1885    2.6610    2.8810    2.1595    2.1856    1.8407    3.5799    2.1516
      1.9378    2.0087    1.9690    1.7954    1.6034    1.3066    2.2789    1.9300
      1.7268    2.0702    2.7253    2.2577    1.5456    1.8543    2.2913    2.3086
      1.6130    1.9467    2.1119    1.7077    1.7301    1.1036    2.3264    1.8632
      1.4500    2.4919    2.8823    2.3573    1.8973    1.8901    2.4311    2.6351
   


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

   
      0.6944    0.3815    0.7630    0.8201    0.1989    0.5804
      0.9292    0.8410    0.7716    0.2137    0.4701    0.9690
      0.2563    0.6308    0.0105    0.6837    0.9183    0.5000
      0.0776    0.7724    0.2732    0.7360    0.3154    0.6811
      0.8715    0.8562    0.2036    0.1255    0.2755    0.5193
   
   
      0.6944
      0.9292
      0.8715
      0.8410
      0.6308
      0.7724
      0.8562
      0.7630
      0.7716
      0.8201
      0.6837
      0.7360
      0.9183
      0.5804
      0.9690
      0.5000
      0.6811
      0.5193
   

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

   
      6.7422    4.4743    3.3424    2.7662    3.1225    4.5845
      2.0123    7.5504    6.4581    1.4877    9.1217    3.9521
      0.7487    4.3716    1.7027    5.2835    6.4948    2.5996
      0.5292    3.7181    8.2927    6.1867    6.4139    6.2732
      6.9400    2.4214    4.7047    1.0937    5.8318    7.2117
   
   
      6.7422    0.0000    0.0000    0.0000    0.0000    0.0000
      0.0000    7.5504    6.4581    0.0000    9.1217    0.0000
      0.0000    0.0000    0.0000    5.2835    6.4948    0.0000
      0.0000    0.0000    8.2927    6.1867    6.4139    6.2732
      6.9400    0.0000    0.0000    0.0000    5.8318    7.2117
   
   
      6.7422    0.0000    0.0000    0.0000    0.0000    0.0000
      0.0000    7.5504    6.4581    0.0000       NaN    0.0000
      0.0000    0.0000    0.0000    5.2835    6.4948    0.0000
      0.0000    0.0000    8.2927    6.1867    6.4139    6.2732
      6.9400    0.0000    0.0000    0.0000    5.8318    7.2117
   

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

   
      6.5000    4.8335    8.4281    6.5000    1.6560    6.5000
      6.5000    6.5000    0.8089    4.6535    2.4276    6.5000
      4.9477    9.0661    2.2073    1.6123    2.8089    1.7338
      4.9864    0.8976    4.0023    6.5000    0.8529    6.5000
      3.9004    9.0364    6.5000    6.5000    6.5000    9.7030
   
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
   

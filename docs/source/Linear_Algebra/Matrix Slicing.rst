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
      0.9511    0.9211    0.6633    0.7440
   
   R1[2] = 0.6633253646868407
   C1 = 
      0.3701
      0.8239
      0.1466
      0.9276
      0.9989
      0.3244
      0.2110
      0.5389
   
   C1[5] = 0.32442554845581184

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
      0.4273    0.2651    0.8302    0.5287    0.9911
      0.8152    0.2388    0.1803    0.6608    0.1012
   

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
   
      0.1479    0.5843    0.0887    0.6433    0.5769    0.0220    0.4552    0.6843
      0.8140    0.6610    0.9426    0.1413    0.9643    0.2037    0.5555    0.2929
      0.2640    0.5366    0.4512    0.3577    0.9561    0.9134    0.0001    0.9578
      0.0905    0.5569    0.9554    0.4594    0.0225    0.8065    0.3174    0.1465
      0.9399    0.3480    0.4476    0.0340    0.3069    0.4612    0.1166    0.5748
      0.2506    0.6210    0.6796    0.1637    0.3902    0.6792    0.9821    0.8607
      0.5233    0.8789    0.7417    0.0765    0.3148    0.9300    0.9822    0.3824
      0.3415    0.1023    0.3314    0.3603    0.5255    0.9327    0.5002    0.6394
   
   B = 
   
      0.9421    0.6353    0.6701    0.3242    0.8072    0.5718    0.4411    0.9043
      0.9530    0.6824    0.9895    0.2443    0.4609    0.4799    0.3378    0.4261
      0.0302    0.2821    0.8972    0.3195    0.6814    0.1090    0.6409    0.3630
      0.9479    0.8452    0.0994    0.3268    0.3769    0.3745    0.0157    0.8701
      0.6301    0.1884    0.8785    0.9503    0.7504    0.5971    0.3151    0.8617
      0.5117    0.9869    0.0880    0.0119    0.2387    0.6493    0.6645    0.0468
      0.1984    0.2807    0.2270    0.1913    0.3393    0.2233    0.7388    0.4406
      0.8745    0.0805    0.4866    0.5580    0.9514    0.7421    0.6363    0.5215
   
   C = 
   
      2.3722    1.3748    1.7659    1.4467    1.9353    1.5838    1.2978    2.0303
      2.6374    1.9158    3.1929    1.9612    2.8967    1.9877    2.2247    2.7210
      3.0202    2.1223    2.5345    1.9316    2.7494    2.4663    2.1103    2.3086
      1.6982    1.9965    1.7487    0.7942    1.6104    1.3118    1.7184    1.3392
      2.2181    1.5816    1.9954    1.1840    2.1637    1.7012    1.6746    1.8275
      2.5445    2.0019    2.4527    1.5506    2.6203    2.1086    2.6060    2.1300
      2.6291    2.4899    2.6609    1.3579    2.5171    2.1254    2.6905    2.1306
      2.2376    1.8963    1.6316    1.3223    2.0794    1.9210    1.9650    1.8366
   
   D = 
   
      2.3722    1.3748    1.7659    1.4467    1.9353    1.5838    1.2978    2.0303
      2.6374    1.9158    3.1929    1.9612    2.8967    1.9877    2.2247    2.7210
      3.0202    2.1223    2.5345    1.9316    2.7494    2.4663    2.1103    2.3086
      1.6982    1.9965    1.7487    0.7942    1.6104    1.3118    1.7184    1.3392
      2.2181    1.5816    1.9954    1.1840    2.1637    1.7012    1.6746    1.8275
      2.5445    2.0019    2.4527    1.5506    2.6203    2.1086    2.6060    2.1300
      2.6291    2.4899    2.6609    1.3579    2.5171    2.1254    2.6905    2.1306
      2.2376    1.8963    1.6316    1.3223    2.0794    1.9210    1.9650    1.8366
   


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

   
      0.6774    0.1046    0.2035    0.0535    0.5488    0.6582
      0.4404    0.9888    0.1707    0.4854    0.2598    0.7835
      0.2113    0.6495    0.8637    0.1267    0.4133    0.2093
      0.9787    0.6286    0.6162    0.7680    0.3382    0.6433
      0.4570    0.4098    0.6751    0.1469    0.5906    0.9888
   
   
      0.6774
      0.9787
      0.9888
      0.6495
      0.6286
      0.8637
      0.6162
      0.6751
      0.7680
      0.5488
      0.5906
      0.6582
      0.7835
      0.6433
      0.9888
   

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

   
      8.3812    4.6788    5.5566    8.4105    3.3841    6.6161
      4.6554    1.9950    5.8431    4.5424    7.0279    5.2776
      3.8601    6.4204    4.3815    3.6126    4.3050    9.2188
      6.9953    2.8282    4.4998    6.2213    7.9284    8.5893
      8.5079    1.5018    4.3662    5.6405    0.2372    8.9268
   
   
      8.3812    0.0000    5.5566    8.4105    0.0000    6.6161
      0.0000    0.0000    5.8431    0.0000    7.0279    5.2776
      0.0000    6.4204    0.0000    0.0000    0.0000    9.2188
      6.9953    0.0000    0.0000    6.2213    7.9284    8.5893
      8.5079    0.0000    0.0000    5.6405    0.0000    8.9268
   
   
      8.3812    0.0000    5.5566    8.4105    0.0000    6.6161
      0.0000    0.0000    5.8431    0.0000    7.0279    5.2776
      0.0000    6.4204    0.0000    0.0000    0.0000       NaN
      6.9953    0.0000    0.0000    6.2213    7.9284    8.5893
      8.5079    0.0000    0.0000    5.6405    0.0000    8.9268
   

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

   
      3.3965    4.9866    2.2368    4.0280    9.5882    9.1475
      8.0037    1.5567    8.5699    6.5000    6.5000    6.5000
      6.5000    4.0206    1.0726    0.7467    3.1899    2.1403
      4.5685    3.1269    6.5000    8.3047    6.5000    2.1145
      6.5000    8.5971    0.2088    9.0322    1.6207    4.6373
   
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
   

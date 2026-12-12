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
      0.0739    0.2800    0.6711    0.1820
   
   R1[2] = 0.6711244860764931
   C1 = 
      0.2649
      0.8585
      0.7261
      0.8940
      0.9516
      0.8004
      0.8387
      0.7941
   
   C1[5] = 0.8004369853216903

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
      0.4939    0.5461    0.1156    0.6684    0.7658
      0.4487    0.3998    0.8881    0.1156    0.6737
   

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
   
      0.7637    0.7700    0.7999    0.9703    0.3775    0.9939    0.4201    0.6368
      0.9743    0.2410    0.9163    0.0262    0.7071    0.9768    0.9660    0.5191
      0.6104    0.0249    0.5938    0.8611    0.8683    0.9251    0.6836    0.5167
      0.3346    0.2227    0.5373    0.4165    0.9995    0.3857    0.4402    0.6619
      0.5978    0.9197    0.3890    0.2766    0.9575    0.1213    0.2324    0.8570
      0.5841    0.8283    0.9615    0.0938    0.7498    0.8726    0.2984    0.4731
      0.2184    0.1523    0.8502    0.1096    0.0175    0.1509    0.2211    0.2345
      0.9426    0.3588    0.3178    0.0926    0.4524    0.8984    0.6137    0.2609
   
   B = 
   
      0.0061    0.4780    0.5723    0.5536    0.5052    0.0507    0.5576    0.9868
      0.0395    0.5394    0.3850    0.2217    0.9916    0.8928    0.4559    0.3666
      0.6804    0.9631    0.7715    0.5193    0.3176    0.7597    0.4139    0.6811
      0.1316    0.6818    0.8637    0.1812    0.5945    0.0983    0.7142    0.3721
      0.5648    0.8873    0.0769    0.7706    0.7475    0.2993    0.8883    0.9345
      0.8702    0.3979    0.3525    0.3251    0.1260    0.4993    0.1573    0.1085
      0.2871    0.2212    0.0855    0.5060    0.8509    0.7790    0.7883    0.9877
      0.2462    0.8947    0.8337    0.0485    0.1793    0.4137    0.3122    0.1647
   
   C = 
   
      2.0626    3.6054    3.1349    2.0421    2.8592    2.6293    2.8226    2.9222
      2.2969    3.1901    2.2940    2.4497    2.6044    2.6300    2.7564    3.4899
      2.1410    3.2161    2.4429    2.1486    2.4735    2.0571    2.8294    3.0084
      1.6208    2.8113    1.8538    1.7395    2.0971    1.7735    2.3101    2.4524
      1.2651    3.0609    2.0860    1.7233    2.5843    2.0569    2.4315    2.5736
      2.0878    3.2176    2.2612    2.0586    2.4867    2.5971    2.3545    2.7378
      0.8628    1.4145    1.2033    0.8019    0.8589    1.1537    0.9083    1.1810
      1.5261    2.1414    1.6243    1.7470    2.0083    1.7888    1.9953    2.4820
   
   D = 
   
      2.0626    3.6054    3.1349    2.0421    2.8592    2.6293    2.8226    2.9222
      2.2969    3.1901    2.2940    2.4497    2.6044    2.6300    2.7564    3.4899
      2.1410    3.2161    2.4429    2.1486    2.4735    2.0571    2.8294    3.0084
      1.6208    2.8113    1.8538    1.7395    2.0971    1.7735    2.3101    2.4524
      1.2651    3.0609    2.0860    1.7233    2.5843    2.0569    2.4315    2.5736
      2.0878    3.2176    2.2612    2.0586    2.4867    2.5971    2.3545    2.7378
      0.8628    1.4145    1.2033    0.8019    0.8589    1.1537    0.9083    1.1810
      1.5261    2.1414    1.6243    1.7470    2.0083    1.7888    1.9953    2.4820
   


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

   
      0.0481    0.8200    0.9880    0.9503    0.7374    0.5267
      0.8845    0.1569    0.6352    0.4172    0.4062    0.4001
      0.9896    0.5629    0.6540    0.8472    0.1138    0.1950
      0.8306    0.8635    0.2700    0.8861    0.2107    0.2552
      0.3095    0.2827    0.2506    0.8766    0.7035    0.3982
   
   
      0.8845
      0.9896
      0.8306
      0.8200
      0.5629
      0.8635
      0.9880
      0.6352
      0.6540
      0.9503
      0.8472
      0.8861
      0.8766
      0.7374
      0.7035
      0.5267
   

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

   
      4.4983    4.8480    7.5690    0.4401    5.7613    4.3658
      3.1961    1.8120    9.5009    8.0978    6.0076    8.5634
      2.2716    8.2302    7.7366    8.6512    8.5536    6.6089
      3.7984    6.8339    2.4079    0.9428    2.3504    5.9442
      7.7724    3.2506    3.8137    2.3034    0.4544    0.0636
   
   
      0.0000    0.0000    7.5690    0.0000    5.7613    0.0000
      0.0000    0.0000    9.5009    8.0978    6.0076    8.5634
      0.0000    8.2302    7.7366    8.6512    8.5536    6.6089
      0.0000    6.8339    0.0000    0.0000    0.0000    5.9442
      7.7724    0.0000    0.0000    0.0000    0.0000    0.0000
   
   
      0.0000    0.0000    7.5690    0.0000    5.7613    0.0000
      0.0000    0.0000       NaN    8.0978    6.0076    8.5634
      0.0000    8.2302    7.7366    8.6512    8.5536    6.6089
      0.0000    6.8339    0.0000    0.0000    0.0000    5.9442
      7.7724    0.0000    0.0000    0.0000    0.0000    0.0000
   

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

   
      6.5000    1.1002    6.5000    9.4721    6.5000    9.5972
      6.5000    6.5000    0.9531    6.5000    0.0048    1.8392
      6.5000    6.5000    2.2035    6.5000    9.3106    8.6300
      2.9210    0.0728    6.5000    3.7954    0.5775    0.2325
      0.8143    6.5000    0.4606    6.5000    1.8810    0.9575
   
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
   

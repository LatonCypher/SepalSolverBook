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
      0.0552    0.7305    0.0100    0.8626
   
   R1[2] = 0.009994040235370094
   C1 = 
      0.4234
      0.8402
      0.0084
      0.2954
      0.2584
      0.9396
      0.9708
      0.9240
   
   C1[5] = 0.9395561514830483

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
      0.9390    0.3102    0.1655    0.0455    0.8572
      0.4533    0.2085    0.9090    0.4799    0.6173
   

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
   
      0.4739    0.6428    0.8274    0.6968    0.1361    0.3662    0.5408    0.5178
      0.2872    0.6404    0.6323    0.6914    0.5994    0.1466    0.0764    0.8430
      0.6721    0.6035    0.4972    0.6198    0.5186    0.3039    0.9911    0.3777
      0.4063    0.3257    0.9476    0.7486    0.3460    0.3821    0.1706    0.2442
      0.9828    0.2092    0.1383    0.1555    0.0635    0.0554    0.4504    0.6910
      0.9474    0.1860    0.6158    0.5369    0.6513    0.9009    0.0830    0.2741
      0.8267    0.6887    0.9885    0.3046    0.7045    0.4732    0.0639    0.2051
      0.5188    0.5097    0.9752    0.1366    0.6956    0.8152    0.3579    0.8064
   
   B = 
   
      0.1857    0.3795    0.7656    0.7204    0.0118    0.7117    0.7228    0.4207
      0.5561    0.5479    0.4485    0.2033    0.7327    0.4387    0.6809    0.7438
      0.6370    0.4750    0.4670    0.7943    0.2387    0.8029    0.8692    0.5763
      0.9458    0.0381    0.6688    0.1260    0.5338    0.2894    0.5403    0.8619
      0.2324    0.3407    0.1979    0.1327    0.2992    0.4270    0.2271    0.1345
      0.3413    0.5173    0.4947    0.4859    0.2454    0.3903    0.9775    0.2057
      0.8787    0.5960    0.4910    0.8885    0.6822    0.3867    0.4580    0.9790
      0.5922    0.3832    0.3131    0.5626    0.9184    0.8722    0.5654    0.5114
   
   C = 
   
      2.5699    1.7081    2.1391    2.1848    2.0211    2.3469    2.8051    2.6428
      2.2218    1.4352    1.7573    1.6193    2.0342    2.2709    2.3578    2.1743
      2.6821    1.9149    2.2898    2.3895    2.1524    2.3743    2.7461    2.8482
      2.0734    1.3220    1.8179    1.7263    1.4071    1.9852    2.4118    2.0216
      1.3727    1.1428    1.4923    1.7043    1.2554    1.7729    1.7226    1.5971
      1.8734    1.6168    2.1563    2.0291    1.3052    2.3064    2.8582    1.8489
      1.9570    1.7737    2.0761    2.0546    1.4717    2.4613    2.8580    2.0519
      2.3621    2.1256    2.1416    2.5292    2.0782    2.8722    3.2181    2.3013
   
   D = 
   
      2.5699    1.7081    2.1391    2.1848    2.0211    2.3469    2.8051    2.6428
      2.2218    1.4352    1.7573    1.6193    2.0342    2.2709    2.3578    2.1743
      2.6821    1.9149    2.2898    2.3895    2.1524    2.3743    2.7461    2.8482
      2.0734    1.3220    1.8179    1.7263    1.4071    1.9852    2.4118    2.0216
      1.3727    1.1428    1.4923    1.7043    1.2554    1.7729    1.7226    1.5971
      1.8734    1.6168    2.1563    2.0291    1.3052    2.3064    2.8582    1.8489
      1.9570    1.7737    2.0761    2.0546    1.4717    2.4613    2.8580    2.0519
      2.3621    2.1256    2.1416    2.5292    2.0782    2.8722    3.2181    2.3013
   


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

   
      0.9136    0.3194    0.9787    0.7996    0.8053    0.6147
      0.7851    0.3575    0.5595    0.8409    0.5455    0.3195
      0.7090    0.9236    0.3859    0.7166    0.2665    0.6126
      0.9440    0.2732    0.5817    0.0521    0.8738    0.8278
      0.0507    0.1690    0.6743    0.7927    0.7495    0.7068
   
   
      0.9136
      0.7851
      0.7090
      0.9440
      0.9236
      0.9787
      0.5595
      0.5817
      0.6743
      0.7996
      0.8409
      0.7166
      0.7927
      0.8053
      0.5455
      0.8738
      0.7495
      0.6147
      0.6126
      0.8278
      0.7068
   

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

   
      8.5551    9.7028    6.0317    9.9985    9.6608    8.4451
      4.9260    7.2600    9.2829    5.9779    0.8310    1.5645
      2.0688    7.5174    1.4235    6.3237    9.5078    3.5100
      9.1693    2.4027    7.8914    4.4439    7.0035    0.7617
      8.7008    4.6586    5.5886    9.2991    9.4355    7.2441
   
   
      8.5551    9.7028    6.0317    9.9985    9.6608    8.4451
      0.0000    7.2600    9.2829    5.9779    0.0000    0.0000
      0.0000    7.5174    0.0000    6.3237    9.5078    0.0000
      9.1693    0.0000    7.8914    0.0000    7.0035    0.0000
      8.7008    0.0000    5.5886    9.2991    9.4355    7.2441
   
   
      8.5551       NaN    6.0317       NaN       NaN    8.4451
      0.0000    7.2600       NaN    5.9779    0.0000    0.0000
      0.0000    7.5174    0.0000    6.3237       NaN    0.0000
         NaN    0.0000    7.8914    0.0000    7.0035    0.0000
      8.7008    0.0000    5.5886       NaN       NaN    7.2441
   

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

   
      8.2703    9.0041    3.7994    2.7907    6.5000    4.9222
      3.0422    9.3065    0.6982    6.5000    4.7287    0.7880
      1.1014    8.9301    9.6088    6.5000    3.4735    9.0786
      6.5000    2.6948    3.5423    3.0418    9.6619    1.0975
      2.2878    0.5652    6.5000    6.5000    9.1711    0.3337
   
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
   

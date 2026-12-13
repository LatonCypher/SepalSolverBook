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
      0.5269    0.9602    0.2930    0.0621
   
   R1[2] = 0.2930203919173666
   C1 = 
      0.0399
      0.0477
      0.3616
      0.5139
      0.6652
      0.4627
      0.6207
      0.5267
   
   C1[5] = 0.46268327466604486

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
      0.5044    0.8310    0.1706    0.4850    0.9550
      0.9045    0.9276    0.3818    0.0093    0.8724
   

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
   
      0.2604    0.7424    0.2575    0.6943    0.9070    0.2985    0.2860    0.8168
      0.5683    0.2618    0.2531    0.0951    0.5849    0.9228    0.6218    0.8339
      0.7884    0.4090    0.7816    0.6392    0.7514    0.5531    0.6834    0.0655
      0.1310    0.8981    0.5187    0.4754    0.5782    0.1892    0.2134    0.6537
      0.9954    0.6034    0.9454    0.7804    0.5567    0.1057    0.2094    0.3873
      0.6335    0.2978    0.1467    0.9179    0.3366    0.6548    0.3481    0.7035
      0.2256    0.8418    0.9179    0.6818    0.0208    0.0925    0.7331    0.7545
      0.3410    0.3559    0.0018    0.1019    0.2511    0.8734    0.6760    0.1117
   
   B = 
   
      0.8184    0.2202    0.4201    0.5956    0.8818    0.7384    0.0273    0.6347
      0.7449    0.5453    0.7176    0.2386    0.8383    0.0549    0.7052    0.6870
      0.9849    0.2739    0.8033    0.0797    0.2463    0.4321    0.2333    0.3914
      0.9553    0.9793    0.7325    0.9409    0.2596    0.8310    0.5972    0.5516
      0.5171    0.2686    0.0634    0.8660    0.9550    0.2222    0.9556    0.5335
      0.6632    0.7091    0.5949    0.7448    0.5416    0.4959    0.5348    0.4834
      0.8894    0.7417    0.8299    0.5671    0.6376    0.0184    0.7104    0.5879
      0.3357    0.5159    0.6475    0.0849    0.2396    0.8381    0.1326    0.8510
   
   C = 
   
      2.8785    2.3014    2.3589    2.2453    2.5016    1.9606    2.3432    2.6505
      2.7475    2.1331    2.3415    2.1277    2.4621    1.9202    1.9206    2.5253
      3.7155    2.3713    2.7071    2.6866    2.8652    1.9822    2.3820    2.5657
      2.5750    1.9112    2.2141    1.5991    2.0670    1.5394    1.9338    2.2472
      3.6149    2.1509    2.7049    2.2588    2.6342    2.3297    1.9278    2.6476
      2.9157    2.4168    2.4254    2.3600    2.1493    2.3058    1.8221    2.4698
      3.3445    2.4319    3.0889    1.6165    2.0259    1.8723    1.9113    2.5858
      1.9911    1.6153    1.6436    1.6449    1.7966    0.9517    1.5237    1.5665
   
   D = 
   
      2.8785    2.3014    2.3589    2.2453    2.5016    1.9606    2.3432    2.6505
      2.7475    2.1331    2.3415    2.1277    2.4621    1.9202    1.9206    2.5253
      3.7155    2.3713    2.7071    2.6866    2.8652    1.9822    2.3820    2.5657
      2.5750    1.9112    2.2141    1.5991    2.0670    1.5394    1.9338    2.2472
      3.6149    2.1509    2.7049    2.2588    2.6342    2.3297    1.9278    2.6476
      2.9157    2.4168    2.4254    2.3600    2.1493    2.3058    1.8221    2.4698
      3.3445    2.4319    3.0889    1.6165    2.0259    1.8723    1.9113    2.5858
      1.9911    1.6153    1.6436    1.6449    1.7966    0.9517    1.5237    1.5665
   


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

   
      0.6566    0.5272    0.3649    0.3133    0.9680    0.3414
      0.1675    0.0787    0.6304    0.0590    0.8591    0.3873
      0.8749    0.6140    0.6901    0.4049    0.9179    0.6221
      0.1009    0.6513    0.1423    0.4676    0.3410    0.1612
      0.1858    0.7731    0.0876    0.3739    0.6054    0.1295
   
   
      0.6566
      0.8749
      0.5272
      0.6140
      0.6513
      0.7731
      0.6304
      0.6901
      0.9680
      0.8591
      0.9179
      0.6054
      0.6221
   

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

   
      9.2486    0.0097    4.1284    1.6048    4.5643    7.5892
      2.9242    0.9161    2.4047    8.7443    3.0418    5.8811
      4.6700    5.3592    7.9557    9.7723    3.0825    3.7100
      9.3417    1.6053    4.1240    9.0392    0.7719    2.7361
      6.0065    7.1944    1.5413    7.7776    3.7430    8.4083
   
   
      9.2486    0.0000    0.0000    0.0000    0.0000    7.5892
      0.0000    0.0000    0.0000    8.7443    0.0000    5.8811
      0.0000    5.3592    7.9557    9.7723    0.0000    0.0000
      9.3417    0.0000    0.0000    9.0392    0.0000    0.0000
      6.0065    7.1944    0.0000    7.7776    0.0000    8.4083
   
   
         NaN    0.0000    0.0000    0.0000    0.0000    7.5892
      0.0000    0.0000    0.0000    8.7443    0.0000    5.8811
      0.0000    5.3592    7.9557       NaN    0.0000    0.0000
         NaN    0.0000    0.0000       NaN    0.0000    0.0000
      6.0065    7.1944    0.0000    7.7776    0.0000    8.4083
   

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

   
      0.5493    1.0888    4.8709    6.5000    3.0246    6.5000
      2.1638    4.4043    6.5000    4.7847    6.5000    4.0128
      9.1208    6.5000    3.5839    8.3256    0.5724    0.6901
      1.6084    9.2538    8.3063    3.7367    3.3868    8.6018
      9.1820    2.7581    8.3462    6.5000    8.2421    4.0286
   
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
   

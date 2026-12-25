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
      0.7960    0.3358    0.5784    0.1549
   
   R1[2] = 0.5784076972665713
   C1 = 
      0.0483
      0.1409
      0.1996
      0.9964
      0.2185
      0.5685
      0.0084
      0.6872
   
   C1[5] = 0.5685036688757203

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
      0.9106    0.2865    0.1640    0.7513    0.1478
      0.3461    0.5175    0.6731    0.0114    0.0272
   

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
   
      0.0814    0.1366    0.8863    0.4967    0.1560    0.1898    0.9532    0.5464
      0.0957    0.4163    0.8150    0.9072    0.6496    0.8798    0.4037    0.2190
      0.1789    0.6835    0.9171    0.8212    0.3337    0.7758    0.9034    0.2287
      0.9672    0.9605    0.8568    0.5802    0.5644    0.7132    0.4385    0.6604
      0.1304    0.4218    0.9255    0.2361    0.6942    0.6736    0.5387    0.6775
      0.4632    0.4595    0.5319    0.5408    0.5920    0.3811    0.8200    0.7268
      0.4123    0.8572    0.5840    0.1519    0.9881    0.8180    0.1004    0.0701
      0.8241    0.9623    0.0795    0.8912    0.9423    0.4874    0.2718    0.9192
   
   B = 
   
      0.3919    0.0007    0.5079    0.2700    0.5453    0.0409    0.4855    0.5652
      0.8616    0.2212    0.4347    0.8786    0.2262    0.7118    0.5562    0.5116
      0.9077    0.2305    0.7652    0.1515    0.3043    0.5798    0.1265    0.1208
      0.7600    0.8280    0.8715    0.2690    0.5094    0.0641    0.3574    0.1545
      0.8332    0.5732    0.7818    0.7299    0.1564    0.2655    0.8941    0.7422
      0.4266    0.8634    0.2346    0.1240    0.8769    0.7786    0.1515    0.6986
      0.5037    0.4921    0.7779    0.3956    0.8880    0.6871    0.7839    0.2999
      0.8193    0.1803    0.6787    0.5808    0.8952    0.8671    0.9268    0.5056
   
   C = 
   
      2.4703    1.4667    2.4906    1.2416    2.1244    1.9642    1.8269    1.1102
      3.1248    2.4013    2.8207    1.6292    2.2842    2.1558    1.9389    1.8343
      3.3669    2.3894    3.1062    1.8385    2.6889    2.5899    2.2125    1.8646
      3.9617    2.1651    3.4678    2.4482    2.9952    2.8363    2.8880    2.6137
      3.1262    1.8689    2.7431    1.8063    2.3525    2.5238    2.2723    1.9277
      3.1355    1.8752    2.9967    1.9806    2.5994    2.3366    2.6444    1.9637
      2.8259    1.7849    2.2513    1.8968    1.6975    2.0044    1.9562    2.1359
      3.7845    2.2300    3.3606    2.7093    2.7841    2.4354    3.2452    2.6915
   
   D = 
   
      2.4703    1.4667    2.4906    1.2416    2.1244    1.9642    1.8269    1.1102
      3.1248    2.4013    2.8207    1.6292    2.2842    2.1558    1.9389    1.8343
      3.3669    2.3894    3.1062    1.8385    2.6889    2.5899    2.2125    1.8646
      3.9617    2.1651    3.4678    2.4482    2.9952    2.8363    2.8880    2.6137
      3.1262    1.8689    2.7431    1.8063    2.3525    2.5238    2.2723    1.9277
      3.1355    1.8752    2.9967    1.9806    2.5994    2.3366    2.6444    1.9637
      2.8259    1.7849    2.2513    1.8968    1.6975    2.0044    1.9562    2.1359
      3.7845    2.2300    3.3606    2.7093    2.7841    2.4354    3.2452    2.6915
   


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

   
      0.9280    0.7951    0.7617    0.5053    0.4943    0.5619
      0.5771    0.0080    0.2953    0.4606    0.5122    0.0637
      0.3990    0.3833    0.2927    0.1636    0.3753    0.6127
      0.6761    0.5487    0.6828    0.4693    0.3994    0.6188
      0.9629    0.7869    0.2201    0.4995    0.1129    0.4774
   
   
      0.9280
      0.5771
      0.6761
      0.9629
      0.7951
      0.5487
      0.7869
      0.7617
      0.6828
      0.5053
      0.5122
      0.5619
      0.6127
      0.6188
   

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

   
      3.4026    0.3017    8.0203    0.2894    5.2079    8.1546
      2.2363    4.1079    0.3244    5.6405    6.5339    1.9665
      8.5539    0.7219    7.1005    6.5953    6.5009    7.4745
      4.6541    0.6043    7.6457    1.8162    7.5050    4.8966
      9.6695    8.6397    7.3927    2.9065    5.9962    1.7457
   
   
      0.0000    0.0000    8.0203    0.0000    5.2079    8.1546
      0.0000    0.0000    0.0000    5.6405    6.5339    0.0000
      8.5539    0.0000    7.1005    6.5953    6.5009    7.4745
      0.0000    0.0000    7.6457    0.0000    7.5050    0.0000
      9.6695    8.6397    7.3927    0.0000    5.9962    0.0000
   
   
      0.0000    0.0000    8.0203    0.0000    5.2079    8.1546
      0.0000    0.0000    0.0000    5.6405    6.5339    0.0000
      8.5539    0.0000    7.1005    6.5953    6.5009    7.4745
      0.0000    0.0000    7.6457    0.0000    7.5050    0.0000
         NaN    8.6397    7.3927    0.0000    5.9962    0.0000
   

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

   
      4.0097    6.5000    6.5000    0.9780    6.5000    9.8506
      1.2672    6.5000    6.5000    8.4464    8.6760    6.5000
      4.5293    6.5000    4.2158    4.2648    0.3169    3.4015
      6.5000    6.5000    1.4252    8.5179    2.7124    4.4465
      6.5000    6.5000    3.4047    8.1652    6.5000    3.2843
   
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
   

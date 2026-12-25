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
      0.3018    0.2995    0.3410    0.2502
   
   R1[2] = 0.34100564878011197
   C1 = 
      0.2444
      0.6594
      0.2210
      0.1263
      0.1867
      0.1942
      0.2455
      0.2728
   
   C1[5] = 0.19415851089150182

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
      0.7318    0.3503    0.7875    0.7817    0.8844
      0.3686    0.4744    0.4775    0.2301    0.6003
   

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
   
      0.4475    0.9300    0.2764    0.8219    0.2772    0.5029    0.3963    0.3308
      0.1537    0.4575    0.3082    0.3532    0.5250    0.8328    0.9013    0.3647
      0.6725    0.7211    0.3507    0.9261    0.7523    0.4922    0.5435    0.2819
      0.5017    0.6699    0.2782    0.8116    0.9230    0.7743    0.9824    0.4055
      0.1593    0.5856    0.8455    0.6985    0.3891    0.2715    0.7354    0.7648
      0.9339    0.7140    0.7075    0.8847    0.9070    0.4285    0.1848    0.6125
      0.1619    0.1189    0.6053    0.0681    0.0068    0.3072    0.4771    0.2659
      0.3291    0.6830    0.1390    0.4088    0.1728    0.9047    0.3504    0.6718
   
   B = 
   
      0.6383    0.3750    0.2533    0.9313    0.1947    0.0817    0.6495    0.9847
      0.5449    0.4985    0.2462    0.6560    0.0982    0.0408    0.9400    0.2357
      0.3940    0.0546    0.2305    0.6965    0.9005    0.4454    0.3403    0.3184
      0.9756    0.1869    0.8388    0.7855    0.1681    0.9234    0.9013    0.0547
      0.3355    0.2035    0.4278    0.2427    0.0512    0.7619    0.5450    0.6223
      0.0034    0.3388    0.2456    0.4513    0.0029    0.1964    0.2258    0.0923
      0.6755    0.1052    0.9588    0.7158    0.0841    0.5239    0.0289    0.3372
      0.9408    0.9762    0.4964    0.3424    0.3029    0.2126    0.1407    0.8571
   
   C = 
   
      2.3768    1.3916    1.8818    2.5561    0.7147    1.5445    2.3223    1.4288
      1.9444    1.2084    1.9932    2.2086    0.6274    1.6079    1.5046    1.3967
      2.7503    1.4561    2.3092    2.9613    0.8443    2.1102    2.6450    1.9329
      2.9442    1.6384    2.7652    3.1535    0.8054    2.3978    2.5450    2.1096
      2.7832    1.5235    2.2832    2.6754    1.2816    1.9562    1.9734    1.7730
      3.1339    1.8573    2.2920    3.2813    1.2865    2.2397    2.9984    2.5529
      1.0488    0.5810    0.9347    1.2767    0.7216    0.7225    0.6086    0.8053
      1.9656    1.5823    1.5920    2.1035    0.5695    1.1298    1.6746    1.4366
   
   D = 
   
      2.3768    1.3916    1.8818    2.5561    0.7147    1.5445    2.3223    1.4288
      1.9444    1.2084    1.9932    2.2086    0.6274    1.6079    1.5046    1.3967
      2.7503    1.4561    2.3092    2.9613    0.8443    2.1102    2.6450    1.9329
      2.9442    1.6384    2.7652    3.1535    0.8054    2.3978    2.5450    2.1096
      2.7832    1.5235    2.2832    2.6754    1.2816    1.9562    1.9734    1.7730
      3.1339    1.8573    2.2920    3.2813    1.2865    2.2397    2.9984    2.5529
      1.0488    0.5810    0.9347    1.2767    0.7216    0.7225    0.6086    0.8053
      1.9656    1.5823    1.5920    2.1035    0.5695    1.1298    1.6746    1.4366
   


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

   
      0.1113    0.5855    0.1903    0.9147    0.3631    0.3633
      0.5118    0.9225    0.3274    0.0021    0.9898    0.1153
      0.0678    0.1700    0.4912    0.0751    0.6955    0.3329
      0.9981    0.8059    0.2059    0.2242    0.3421    0.4139
      0.6875    0.0841    0.1885    0.9438    0.9948    0.9652
   
   
      0.5118
      0.9981
      0.6875
      0.5855
      0.9225
      0.8059
      0.9147
      0.9438
      0.9898
      0.6955
      0.9948
      0.9652
   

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

   
      1.1556    0.2748    6.4808    7.7372    5.8893    2.6240
      0.1435    2.2624    0.5979    0.9033    7.0937    8.1502
      6.4835    9.5989    5.7582    0.8460    4.7113    4.9769
      1.2762    5.4342    3.9832    7.9261    6.1778    6.9464
      1.1099    0.5355    5.0259    7.4427    2.8052    6.2787
   
   
      0.0000    0.0000    6.4808    7.7372    5.8893    0.0000
      0.0000    0.0000    0.0000    0.0000    7.0937    8.1502
      6.4835    9.5989    5.7582    0.0000    0.0000    0.0000
      0.0000    5.4342    0.0000    7.9261    6.1778    6.9464
      0.0000    0.0000    5.0259    7.4427    0.0000    6.2787
   
   
      0.0000    0.0000    6.4808    7.7372    5.8893    0.0000
      0.0000    0.0000    0.0000    0.0000    7.0937    8.1502
      6.4835       NaN    5.7582    0.0000    0.0000    0.0000
      0.0000    5.4342    0.0000    7.9261    6.1778    6.9464
      0.0000    0.0000    5.0259    7.4427    0.0000    6.2787
   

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

   
      1.3269    6.5000    9.4995    9.8381    9.8842    6.5000
      1.0661    1.6923    6.5000    6.5000    1.8621    1.4187
      6.5000    9.7916    6.5000    6.5000    4.3606    1.1811
      1.0515    3.1040    6.5000    8.0384    0.8699    6.5000
      1.4499    1.3374    4.6083    6.5000    1.7713    6.5000
   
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
   

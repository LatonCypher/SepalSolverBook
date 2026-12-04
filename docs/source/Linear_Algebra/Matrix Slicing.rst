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
      0.3443    0.0147    0.8739    0.8032
   
   R1[2] = 0.8739489697655296
   C1 = 
      0.9052
      0.2746
      0.0278
      0.9738
      0.2735
      0.0920
      0.3749
      0.7144
   
   C1[5] = 0.09199521540671807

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
      0.6574    0.6187    0.5818    0.8249    0.1479
      0.8180    0.8309    0.0224    0.7209    0.7977
   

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
   
      0.0805    0.1222    0.1587    0.5710    0.4038    0.0684    0.7336    0.8900
      0.0264    0.2831    0.2847    0.4274    0.6866    0.3830    0.5938    0.7049
      0.5312    0.2736    0.3751    0.0659    0.4994    0.3069    0.4282    0.0777
      0.7028    0.2397    0.6440    0.0094    0.7889    0.5182    0.6794    0.4039
      0.4843    0.2702    0.4426    0.1420    0.9011    0.9542    0.3922    0.8616
      0.3653    0.6559    0.2204    0.7411    0.9688    0.3904    0.1701    0.9160
      0.8534    0.9739    0.8411    0.2271    0.0549    0.5009    0.0668    0.7671
      0.3377    0.8187    0.1919    0.8275    0.1694    0.2050    0.9154    0.0343
   
   B = 
   
      0.3387    0.5337    0.3951    0.3976    0.9054    0.2749    0.9318    0.3773
      0.2815    0.2936    0.8378    0.9521    0.8808    0.4759    0.9745    0.4621
      0.7183    0.3266    0.4451    0.6690    0.4133    0.5793    0.2129    0.6087
      0.3998    0.3445    0.8334    0.4613    0.3207    0.4203    0.2170    0.3790
      0.5419    0.3529    0.8796    0.9974    0.6602    0.5085    0.1081    0.0673
      0.8871    0.9010    0.7296    0.9125    0.1695    0.7482    0.7772    0.4894
      0.8463    0.8488    0.5691    0.0673    0.9991    0.4029    0.3796    0.3276
      0.8769    0.6103    0.4131    0.5530    0.1263    0.4198    0.4811    0.8236
   
   C = 
   
      2.0849    1.6974    1.8711    1.5247    1.5529    1.3380    1.1553    1.4339
      2.2965    1.8590    2.2430    2.1317    1.7286    1.6574    1.3903    1.4848
      1.5261    1.3726    1.6000    1.6030    1.7175    1.2100    1.3482    0.9682
      2.5882    2.2274    2.3985    2.4716    2.4551    1.9165    1.9678    1.6334
      3.0370    2.5677    2.8011    3.0837    2.1623    2.2697    2.2421    1.9966
      2.5816    2.1118    3.0218    3.0995    2.2287    2.0895    2.1007    1.9224
      2.4615    2.0898    2.4855    2.8746    2.3358    2.0325    2.7623    2.2726
      1.8920    1.8107    2.4281    1.8604    2.4372    1.5642    1.8745    1.3760
   
   D = 
   
      2.0849    1.6974    1.8711    1.5247    1.5529    1.3380    1.1553    1.4339
      2.2965    1.8590    2.2430    2.1317    1.7286    1.6574    1.3903    1.4848
      1.5261    1.3726    1.6000    1.6030    1.7175    1.2100    1.3482    0.9682
      2.5882    2.2274    2.3985    2.4716    2.4551    1.9165    1.9678    1.6334
      3.0370    2.5677    2.8011    3.0837    2.1623    2.2697    2.2421    1.9966
      2.5816    2.1118    3.0218    3.0995    2.2287    2.0895    2.1007    1.9224
      2.4615    2.0898    2.4855    2.8746    2.3358    2.0325    2.7623    2.2726
      1.8920    1.8107    2.4281    1.8604    2.4372    1.5642    1.8745    1.3760
   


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

   
      0.5971    0.1952    0.1299    0.0740    0.8193    0.5974
      0.6194    0.9910    0.5848    0.7693    0.7530    0.4590
      0.6924    0.5420    0.8092    0.0025    0.9747    0.0810
      0.4284    0.3491    0.6510    0.6382    0.8493    0.4097
      0.6983    0.7075    0.5084    0.7676    0.2811    0.0102
   
   
      0.5971
      0.6194
      0.6924
      0.6983
      0.9910
      0.5420
      0.7075
      0.5848
      0.8092
      0.6510
      0.5084
      0.7693
      0.6382
      0.7676
      0.8193
      0.7530
      0.9747
      0.8493
      0.5974
   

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

   
      5.1960    2.2246    2.5564    7.8844    2.8986    9.2790
      1.2921    2.6114    3.1783    2.9760    3.7323    6.5718
      6.1568    2.7117    4.3224    4.6497    3.8150    7.7714
      9.6928    5.2509    6.9891    8.2440    1.8233    6.4283
      2.4818    8.7027    9.6983    3.8984    3.9821    6.6015
   
   
      5.1960    0.0000    0.0000    7.8844    0.0000    9.2790
      0.0000    0.0000    0.0000    0.0000    0.0000    6.5718
      6.1568    0.0000    0.0000    0.0000    0.0000    7.7714
      9.6928    5.2509    6.9891    8.2440    0.0000    6.4283
      0.0000    8.7027    9.6983    0.0000    0.0000    6.6015
   
   
      5.1960    0.0000    0.0000    7.8844    0.0000       NaN
      0.0000    0.0000    0.0000    0.0000    0.0000    6.5718
      6.1568    0.0000    0.0000    0.0000    0.0000    7.7714
         NaN    5.2509    6.9891    8.2440    0.0000    6.4283
      0.0000    8.7027       NaN    0.0000    0.0000    6.6015
   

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

   
      9.0809    3.0575    6.5000    3.8181    6.5000    9.2740
      9.5790    2.2514    4.0790    0.3672    2.6969    9.7880
      6.5000    6.5000    6.5000    1.7825    9.3793    1.8218
      6.5000    6.5000    4.4293    4.7788    4.6857    6.5000
      3.4736    9.0755    9.7234    9.9785    6.5000    6.5000
   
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
   

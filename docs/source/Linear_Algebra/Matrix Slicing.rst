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
      0.3320    0.5030    0.5519    0.6297
   
   R1[2] = 0.5519117700047711
   C1 = 
      0.1945
      0.3910
      0.9193
      0.5118
      0.3916
      0.6002
      0.3040
      0.7884
   
   C1[5] = 0.6002055439482236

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
      0.7139    0.4428    0.6672    0.5256    0.5961
      0.6691    0.6639    0.0444    0.0182    0.4642
   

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
   
      0.1956    0.1781    0.5665    0.5687    0.7164    0.4731    0.0888    0.0816
      0.0268    0.2434    0.1513    0.9680    0.8153    0.0329    0.2870    0.0885
      0.0458    0.5139    0.6640    0.0268    0.9235    0.0228    0.3394    0.7359
      0.9709    0.1370    0.9267    0.5224    0.0158    0.9841    0.7358    0.1041
      0.5415    0.6987    0.9403    0.0003    0.0144    0.1618    0.7381    0.0565
      0.6167    0.6565    0.4939    0.6462    0.5735    0.2243    0.8816    0.2410
      0.4482    0.2317    0.3692    0.7573    0.7256    0.7520    0.4275    0.0368
      0.8229    0.2696    0.7195    0.0512    0.6570    0.6610    0.5557    0.7295
   
   B = 
   
      0.9094    0.4962    0.1312    0.1437    0.5634    0.1659    0.8245    0.2003
      0.3798    0.5313    0.2757    0.5297    0.0902    0.7918    0.9733    0.3121
      0.2795    0.8048    0.4008    0.7020    0.2174    0.6618    0.8258    0.1252
      0.8448    0.7480    0.4164    0.6671    0.2457    0.2513    0.3385    0.7368
      0.4352    0.8632    0.1732    0.9622    0.7225    0.9054    0.2785    0.4943
      0.9377    0.7704    0.4838    0.8495    0.0129    0.6083    0.3617    0.0734
      0.7697    0.8550    0.5237    0.8208    0.9953    0.8161    0.0779    0.8417
      0.6619    0.0853    0.9315    0.2796    0.7084    0.5670    0.9189    0.5417
   
   C = 
   
      1.7620    2.1387    1.0142    2.0864    1.0591    1.7465    1.4475    1.0926
      1.6419    1.9704    0.9242    1.9575    1.2456    1.5832    1.0542    1.5084
      1.6167    2.0179    1.4592    2.1551    1.7498    2.4050    2.0634    1.4150
      3.2001    3.1007    1.7153    2.6952    1.7193    2.2865    2.3892    1.4939
      1.7842    2.1698    1.1606    1.8811    1.3597    2.0114    2.0750    1.1153
      2.7921    2.9777    1.6231    2.7475    2.1383    2.6233    2.3051    2.0389
      2.6128    2.7833    1.3337    2.6496    1.5253    2.1766    1.6974    1.5599
      2.9114    2.7825    1.8961    2.6539    2.2100    2.7030    2.6880    1.6129
   
   D = 
   
      1.7620    2.1387    1.0142    2.0864    1.0591    1.7465    1.4475    1.0926
      1.6419    1.9704    0.9242    1.9575    1.2456    1.5832    1.0542    1.5084
      1.6167    2.0179    1.4592    2.1551    1.7498    2.4050    2.0634    1.4150
      3.2001    3.1007    1.7153    2.6952    1.7193    2.2865    2.3892    1.4939
      1.7842    2.1698    1.1606    1.8811    1.3597    2.0114    2.0750    1.1153
      2.7921    2.9777    1.6231    2.7475    2.1383    2.6233    2.3051    2.0389
      2.6128    2.7833    1.3337    2.6496    1.5253    2.1766    1.6974    1.5599
      2.9114    2.7825    1.8961    2.6539    2.2100    2.7030    2.6880    1.6129
   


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

   
      0.8603    0.9135    0.4661    0.9063    0.8890    0.1732
      0.7954    0.1069    0.6417    0.5111    0.4235    0.6768
      0.1488    0.3445    0.8029    0.5978    0.5893    0.9928
      0.7629    0.1126    0.6657    0.1616    0.5586    0.3078
      0.3850    0.8725    0.8727    0.5578    0.9255    0.8271
   
   
      0.8603
      0.7954
      0.7629
      0.9135
      0.8725
      0.6417
      0.8029
      0.6657
      0.8727
      0.9063
      0.5111
      0.5978
      0.5578
      0.8890
      0.5893
      0.5586
      0.9255
      0.6768
      0.9928
      0.8271
   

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

   
      8.2011    3.9907    8.9192    5.9128    3.6773    9.1805
      2.0130    1.6891    2.7261    1.1444    1.1164    3.5275
      0.5682    3.9338    7.1581    8.9532    0.2788    0.8072
      1.7883    0.2268    1.3490    6.9593    9.7203    4.4387
      9.9415    5.4226    9.4607    8.9033    4.2501    3.0392
   
   
      8.2011    0.0000    8.9192    5.9128    0.0000    9.1805
      0.0000    0.0000    0.0000    0.0000    0.0000    0.0000
      0.0000    0.0000    7.1581    8.9532    0.0000    0.0000
      0.0000    0.0000    0.0000    6.9593    9.7203    0.0000
      9.9415    5.4226    9.4607    8.9033    0.0000    0.0000
   
   
      8.2011    0.0000    8.9192    5.9128    0.0000       NaN
      0.0000    0.0000    0.0000    0.0000    0.0000    0.0000
      0.0000    0.0000    7.1581    8.9532    0.0000    0.0000
      0.0000    0.0000    0.0000    6.9593       NaN    0.0000
         NaN    5.4226       NaN    8.9033    0.0000    0.0000
   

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

   
      3.7481    3.0972    6.5000    1.4287    9.2596    6.5000
      6.5000    0.0376    1.7179    8.7628    6.5000    8.7270
      2.2296    4.0547    9.1876    6.5000    8.7515    9.2307
      1.7991    2.2212    0.5558    1.0012    6.5000    9.3983
      6.5000    2.2281    9.1515    6.5000    6.5000    1.9026
   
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
   

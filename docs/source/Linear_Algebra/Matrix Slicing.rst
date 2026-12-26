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
      0.1582    0.7216    0.4593    0.8005
   
   R1[2] = 0.45931589692778263
   C1 = 
      0.6521
      0.2566
      0.1785
      0.5860
      0.7875
      0.8088
      0.0238
      0.3395
   
   C1[5] = 0.8087895893157491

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
      0.6182    0.3830    0.2914    0.6511    0.8845
      0.6065    0.6746    0.3503    0.9193    0.2114
   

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
   
      0.4517    0.9780    0.7481    0.4530    0.4159    0.1236    0.4941    0.1216
      0.9163    0.8268    0.9224    0.5226    0.9539    0.2187    0.2666    0.3807
      0.8522    0.2306    0.8363    0.4838    0.6397    0.5490    0.9969    0.1319
      0.8797    0.4377    0.5505    0.7698    0.5265    0.7391    0.0019    0.4918
      0.7785    0.1528    0.9996    0.4131    0.9734    0.0258    0.9159    0.7690
      0.3004    0.5796    0.4549    0.0095    0.1177    0.6444    0.2233    0.5005
      0.4705    0.6666    0.9854    0.8105    0.8776    0.1407    0.1449    0.8074
      0.9473    0.0702    0.2069    0.2039    0.1822    0.4676    0.0801    0.7629
   
   B = 
   
      0.3251    0.8050    0.8606    0.2878    0.5056    0.7480    0.8241    0.3793
      0.4960    0.4318    0.2331    0.1341    0.6682    0.6915    0.9823    0.9795
      0.8267    0.7793    0.7648    0.7889    0.4161    0.2167    0.0926    0.7149
      0.3489    0.2420    0.0669    0.8001    0.9055    0.3251    0.8007    0.5004
      0.7392    0.1101    0.4950    0.8662    0.1943    0.6024    0.1239    0.8834
      0.4792    0.8121    0.9368    0.8569    0.1008    0.2610    0.9924    0.6524
      0.1855    0.2277    0.3236    0.1818    0.9138    0.1850    0.0877    0.4420
      0.8086    0.9492    0.5172    0.4170    0.5841    0.4345    0.0207    0.2868
   
   C = 
   
      1.9651    1.8527    1.7636    1.8205    2.2191    1.7505    1.9850    2.5921
      2.8200    2.6447    2.6819    2.7412    2.5461    2.4733    2.4378    3.2907
      2.2791    2.4230    2.6809    2.5838    2.5387    1.9057    2.1079    2.7908
      2.3681    2.6378    2.5395    2.6568    2.1291    2.0543    2.6313    2.6303
      2.8230    2.6384    2.6979    2.7161    2.7636    2.1355    1.4575    2.8685
      1.6064    1.9111    1.7352    1.4341    1.3213    1.2249    1.5507    1.7782
      2.9770    2.6411    2.3990    2.8946    2.6161    2.2330    2.0607    3.1043
      1.5754    2.1457    1.9522    1.4996    1.3980    1.4463    1.5415    1.3983
   
   D = 
   
      1.9651    1.8527    1.7636    1.8205    2.2191    1.7505    1.9850    2.5921
      2.8200    2.6447    2.6819    2.7412    2.5461    2.4733    2.4378    3.2907
      2.2791    2.4230    2.6809    2.5838    2.5387    1.9057    2.1079    2.7908
      2.3681    2.6378    2.5395    2.6568    2.1291    2.0543    2.6313    2.6303
      2.8230    2.6384    2.6979    2.7161    2.7636    2.1355    1.4575    2.8685
      1.6064    1.9111    1.7352    1.4341    1.3213    1.2249    1.5507    1.7782
      2.9770    2.6411    2.3990    2.8946    2.6161    2.2330    2.0607    3.1043
      1.5754    2.1457    1.9522    1.4996    1.3980    1.4463    1.5415    1.3983
   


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

   
      0.0126    0.9160    0.2409    0.3958    0.2913    0.3804
      0.6459    0.8998    0.9593    0.5065    0.4339    0.8364
      0.7719    0.2560    0.4075    0.7467    0.0495    0.7300
      0.4059    0.7844    0.1232    0.6208    0.3272    0.1646
      0.8335    0.0928    0.3795    0.0019    0.7404    0.5199
   
   
      0.6459
      0.7719
      0.8335
      0.9160
      0.8998
      0.7844
      0.9593
      0.5065
      0.7467
      0.6208
      0.7404
      0.8364
      0.7300
      0.5199
   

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

   
      6.1637    3.1366    5.2711    0.8360    0.4047    6.1953
      1.9057    4.7904    7.6000    1.7283    2.8143    6.1565
      5.3560    2.0040    3.2206    9.8923    1.7605    0.5703
      2.3758    7.2214    8.6411    8.2113    5.3269    3.2119
      4.5630    7.9950    2.9119    9.3804    7.6048    2.3316
   
   
      6.1637    0.0000    5.2711    0.0000    0.0000    6.1953
      0.0000    0.0000    7.6000    0.0000    0.0000    6.1565
      5.3560    0.0000    0.0000    9.8923    0.0000    0.0000
      0.0000    7.2214    8.6411    8.2113    5.3269    0.0000
      0.0000    7.9950    0.0000    9.3804    7.6048    0.0000
   
   
      6.1637    0.0000    5.2711    0.0000    0.0000    6.1953
      0.0000    0.0000    7.6000    0.0000    0.0000    6.1565
      5.3560    0.0000    0.0000       NaN    0.0000    0.0000
      0.0000    7.2214    8.6411    8.2113    5.3269    0.0000
      0.0000    7.9950    0.0000       NaN    7.6048    0.0000
   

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

   
      8.7086    3.9394    0.6080    6.5000    9.6617    4.0249
      1.0524    2.0378    2.9565    6.5000    6.5000    1.1035
      9.1787    6.5000    4.2622    6.5000    6.5000    6.5000
      2.3828    9.7663    8.0390    6.5000    9.4094    4.0148
      4.5728    9.0038    9.2054    4.2417    3.6388    0.0217
   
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
   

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
      0.2065    0.1750    0.1846    0.1191
   
   R1[2] = 0.18459897679814408
   C1 = 
      0.9820
      0.6485
      0.3888
      0.4224
      0.2564
      0.0171
      0.0453
      0.9857
   
   C1[5] = 0.017068791778684256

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
      0.6939    0.7946    0.0988    0.1707    0.2136
      0.1973    0.4102    0.5167    0.5430    0.5861
   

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
   
      0.1848    0.4663    0.0328    0.1342    0.9568    0.2301    0.4494    0.0908
      0.0542    0.6827    0.7102    0.0550    0.0436    0.6141    0.4831    0.2063
      0.1622    0.8385    0.7506    0.5139    0.6644    0.5371    0.3613    0.2704
      0.8323    0.2359    0.8886    0.8431    0.4724    0.7583    0.9255    0.5089
      0.2176    0.9137    0.3390    0.0485    0.8603    0.9403    0.4339    0.1686
      0.5159    0.4689    0.9820    0.0142    0.6765    0.1396    0.0603    0.4263
      0.0351    0.3293    0.7362    0.5284    0.3398    0.0127    0.6421    0.1025
      0.3417    0.0950    0.6681    0.0602    0.9217    0.1114    0.4594    0.7626
   
   B = 
   
      0.0239    0.0432    0.6670    0.1425    0.5425    0.9482    0.5320    0.2531
      0.8865    0.5691    0.8582    0.6537    0.6879    0.4681    0.7567    0.7917
      0.6043    0.0371    0.8585    0.1797    0.2199    0.2801    0.5815    0.0727
      0.7277    0.5016    0.3785    0.2836    0.5438    0.5109    0.9163    0.4264
      0.9156    0.9748    0.5052    0.8256    0.5946    0.6856    0.2021    0.1652
      0.9978    0.1884    0.0102    0.9120    0.1843    0.4065    0.5896    0.3826
      0.4709    0.6415    0.4699    0.6906    0.3927    0.2131    0.0106    0.5682
      0.3104    0.4117    0.7585    0.2390    0.2056    0.6553    0.1154    0.4547
   
   C = 
   
      1.8807    1.6437    1.3682    1.7070    1.3077    1.3761    0.9375    1.0183
      2.0199    0.9978    1.6643    1.5762    1.0563    1.1156    1.4086    1.2398
      2.9731    1.8618    2.3828    2.2044    1.8009    1.9471    2.1142    1.6222
      3.1625    2.0327    2.9068    2.5140    2.1563    2.7420    2.5216    1.9470
      3.0380    1.9299    2.0147    2.6108    1.7374    1.9289    1.8011    1.6489
      1.9511    1.2326    2.2898    1.3898    1.3654    1.8037    1.4821    0.9725
      1.7801    1.2690    1.6893    1.2625    1.1724    1.1057    1.2748    1.0209
      1.9480    1.6520    2.1669    1.6100    1.3361    1.8612    1.0422    1.0387
   
   D = 
   
      1.8807    1.6437    1.3682    1.7070    1.3077    1.3761    0.9375    1.0183
      2.0199    0.9978    1.6643    1.5762    1.0563    1.1156    1.4086    1.2398
      2.9731    1.8618    2.3828    2.2044    1.8009    1.9471    2.1142    1.6222
      3.1625    2.0327    2.9068    2.5140    2.1563    2.7420    2.5216    1.9470
      3.0380    1.9299    2.0147    2.6108    1.7374    1.9289    1.8011    1.6489
      1.9511    1.2326    2.2898    1.3898    1.3654    1.8037    1.4821    0.9725
      1.7801    1.2690    1.6893    1.2625    1.1724    1.1057    1.2748    1.0209
      1.9480    1.6520    2.1669    1.6100    1.3361    1.8612    1.0422    1.0387
   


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

   
      0.1354    0.1584    0.4377    0.6676    0.4029    0.1368
      0.4794    0.6466    0.8683    0.6674    0.7982    0.8131
      0.3911    0.3304    0.9369    0.0158    0.2782    0.5602
      0.4302    0.6217    0.9770    0.9282    0.5592    0.9664
      0.3766    0.8120    0.8043    0.4319    0.4052    0.8439
   
   
      0.6466
      0.6217
      0.8120
      0.8683
      0.9369
      0.9770
      0.8043
      0.6676
      0.6674
      0.9282
      0.7982
      0.5592
      0.8131
      0.5602
      0.9664
      0.8439
   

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

   
      5.8464    4.0711    2.3167    5.9850    0.1256    1.2498
      2.4874    3.1216    6.3748    6.6626    5.6708    2.7114
      3.4745    5.8153    8.0150    4.2855    3.8469    1.9505
      3.8997    2.0730    4.9233    2.1210    7.3573    9.3778
      7.9498    3.1776    4.1758    4.6512    6.6915    5.8971
   
   
      5.8464    0.0000    0.0000    5.9850    0.0000    0.0000
      0.0000    0.0000    6.3748    6.6626    5.6708    0.0000
      0.0000    5.8153    8.0150    0.0000    0.0000    0.0000
      0.0000    0.0000    0.0000    0.0000    7.3573    9.3778
      7.9498    0.0000    0.0000    0.0000    6.6915    5.8971
   
   
      5.8464    0.0000    0.0000    5.9850    0.0000    0.0000
      0.0000    0.0000    6.3748    6.6626    5.6708    0.0000
      0.0000    5.8153    8.0150    0.0000    0.0000    0.0000
      0.0000    0.0000    0.0000    0.0000    7.3573       NaN
      7.9498    0.0000    0.0000    0.0000    6.6915    5.8971
   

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

   
      6.5000    1.9114    8.9098    2.3735    6.5000    8.7406
      3.9273    6.5000    8.0131    9.9443    9.1717    6.5000
      2.9223    9.0870    2.9616    6.5000    8.2465    1.9901
      6.5000    6.5000    6.5000    0.7433    6.5000    2.0516
      2.3739    1.7044    6.5000    6.5000    8.3958    2.1513
   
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
   

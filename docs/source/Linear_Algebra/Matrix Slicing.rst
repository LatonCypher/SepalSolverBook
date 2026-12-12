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
      0.4404    0.9886    0.3454    0.2676
   
   R1[2] = 0.34539313582318465
   C1 = 
      0.4542
      0.9042
      0.7471
      0.1547
      0.4511
      0.4399
      0.8101
      0.3564
   
   C1[5] = 0.43993185811686997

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
      0.2001    0.7089    0.0997    0.0450    0.6722
      0.3207    0.4942    0.5856    0.2175    0.3910
   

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
   
      0.0876    0.7837    0.2041    0.0885    0.3887    0.2159    0.0703    0.1103
      0.4578    0.7482    0.7350    0.3733    0.8055    0.1275    0.2830    0.6079
      0.5847    0.6096    0.8136    0.8694    0.4223    0.7836    0.8223    0.3417
      0.9997    0.3275    0.9403    0.9096    0.9893    0.1339    0.7608    0.0849
      0.4949    0.7249    0.3692    0.2053    0.7521    0.1125    0.2632    0.8060
      0.9320    0.8876    0.1070    0.1905    0.2584    0.6443    0.4961    0.9180
      0.0438    0.0622    0.3141    0.9315    0.3711    0.3502    0.9269    0.6216
      0.6512    0.1375    0.9603    0.6830    0.6839    0.9908    0.8512    0.5453
   
   B = 
   
      0.4612    0.7968    0.8374    0.0474    0.6346    0.5960    0.2549    0.1440
      0.8749    0.7027    0.2450    0.9130    0.1100    0.7445    0.1624    0.1471
      0.3906    0.6278    0.2449    0.9304    0.4817    0.2625    0.8341    0.6723
      0.7143    0.2024    0.0394    0.1119    0.3514    0.9731    0.6964    0.6649
      0.3644    0.7857    0.6129    0.6065    0.2861    0.6802    0.4021    0.5137
      0.4230    0.2842    0.7001    0.0004    0.8537    0.5673    0.0134    0.7768
      0.9641    0.0130    0.4684    0.9486    0.1773    0.7330    0.6415    0.4797
      0.1844    0.3629    0.8026    0.6212    0.7361    0.4576    0.1096    0.9896
   
   C = 
   
      1.1901    1.1743    0.8297    1.2905    0.6605    1.2643    0.5979    0.8342
      2.1520    2.3209    1.9649    2.5651    1.6950    2.4920    1.6851    2.1685
      3.0830    2.2701    2.3394    2.6872    2.3226    3.3528    2.2774    2.8571
      2.9310    2.6572    2.3082    2.6975    2.0378    3.3172    2.6228    2.4902
      1.8775    2.0959    2.0006    2.2584    1.5950    2.2686    1.2559    1.9603
      2.3986    2.1978    2.6103    2.1733    2.1952    2.7548    1.1351    2.2430
      2.1544    1.0931    1.5713    1.9460    1.5403    2.4763    1.7487    2.3684
      2.8731    2.3844    2.7904    2.6876    2.7248    3.3080    2.3591    3.2826
   
   D = 
   
      1.1901    1.1743    0.8297    1.2905    0.6605    1.2643    0.5979    0.8342
      2.1520    2.3209    1.9649    2.5651    1.6950    2.4920    1.6851    2.1685
      3.0830    2.2701    2.3394    2.6872    2.3226    3.3528    2.2774    2.8571
      2.9310    2.6572    2.3082    2.6975    2.0378    3.3172    2.6228    2.4902
      1.8775    2.0959    2.0006    2.2584    1.5950    2.2686    1.2559    1.9603
      2.3986    2.1978    2.6103    2.1733    2.1952    2.7548    1.1351    2.2430
      2.1544    1.0931    1.5713    1.9460    1.5403    2.4763    1.7487    2.3684
      2.8731    2.3844    2.7904    2.6876    2.7248    3.3080    2.3591    3.2826
   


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

   
      0.6078    0.4511    0.8387    0.2873    0.0145    0.1099
      0.5520    0.3720    0.8036    0.6672    0.9646    0.5737
      0.1867    0.1128    0.3505    0.8584    0.5315    0.2582
      0.4039    0.2930    0.4453    0.2864    0.7873    0.6127
      0.1993    0.8455    0.1905    0.8869    0.5344    0.2618
   
   
      0.6078
      0.5520
      0.8455
      0.8387
      0.8036
      0.6672
      0.8584
      0.8869
      0.9646
      0.5315
      0.7873
      0.5344
      0.5737
      0.6127
   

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

   
      7.7035    1.4557    9.7852    0.1377    5.4322    5.7228
      1.9831    2.4150    8.7645    4.6956    2.1613    4.0388
      7.6660    5.8065    1.2621    1.8788    9.8673    8.4280
      1.8407    5.3801    4.8435    4.0862    0.3287    5.5007
      1.7398    7.5427    0.4899    6.6278    3.2911    5.6895
   
   
      7.7035    0.0000    9.7852    0.0000    5.4322    5.7228
      0.0000    0.0000    8.7645    0.0000    0.0000    0.0000
      7.6660    5.8065    0.0000    0.0000    9.8673    8.4280
      0.0000    5.3801    0.0000    0.0000    0.0000    5.5007
      0.0000    7.5427    0.0000    6.6278    0.0000    5.6895
   
   
      7.7035    0.0000       NaN    0.0000    5.4322    5.7228
      0.0000    0.0000    8.7645    0.0000    0.0000    0.0000
      7.6660    5.8065    0.0000    0.0000       NaN    8.4280
      0.0000    5.3801    0.0000    0.0000    0.0000    5.5007
      0.0000    7.5427    0.0000    6.6278    0.0000    5.6895
   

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

   
      8.4189    1.3568    1.5083    6.5000    0.9819    6.5000
      6.5000    1.4637    0.5218    0.6288    2.1205    4.5504
      4.9618    4.7910    9.2255    0.5281    6.5000    8.2880
      8.1369    1.2731    9.6357    0.3736    6.5000    1.0072
      6.5000    6.5000    8.1982    6.5000    6.5000    6.5000
   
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
   

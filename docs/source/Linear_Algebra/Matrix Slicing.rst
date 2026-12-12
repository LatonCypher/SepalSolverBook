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
      0.8836    0.8153    0.0320    0.6298
   
   R1[2] = 0.03202670551560405
   C1 = 
      0.3319
      0.5522
      0.6870
      0.9719
      0.5894
      0.7402
      0.3585
      0.9577
   
   C1[5] = 0.7401973396275181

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
      0.6208    0.2635    0.7090    0.4178    0.3679
      0.5472    0.5163    0.7576    0.8518    0.2511
   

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
   
      0.1307    0.1139    0.7482    0.8976    0.7890    0.6301    0.4231    0.2234
      0.0102    0.8294    0.8771    0.7834    0.7704    0.8439    0.7951    0.3610
      0.7806    0.5628    0.5313    0.5214    0.2752    0.1741    0.4298    0.6882
      0.4893    0.6418    0.6422    0.7841    0.5703    0.1389    0.9977    0.3808
      0.4631    0.9738    0.1741    0.5245    0.9957    0.1510    0.7673    0.4806
      0.3095    0.2608    0.7693    0.8212    0.7316    0.0617    0.4130    0.5969
      0.9022    0.4871    0.0685    0.7604    0.5206    0.2468    0.3000    0.7526
      0.9862    0.7300    0.9008    0.0726    0.6186    0.7136    0.2855    0.0546
   
   B = 
   
      0.2773    0.1098    0.3781    0.1449    0.4674    0.2748    0.9051    0.3642
      0.3140    0.7868    0.8870    0.0222    0.6668    0.7077    0.4064    0.0865
      0.4908    0.0944    0.1080    0.6276    0.1438    0.9627    0.3060    0.2863
      0.1917    0.0009    0.9823    0.8344    0.4796    0.7741    0.8209    0.4556
      0.7399    0.7938    0.4873    0.2427    0.0643    0.5556    0.5567    0.0317
      0.5847    0.4561    0.0867    0.3948    0.2071    0.0826    0.4608    0.1080
      0.7707    0.2590    0.0208    0.2905    0.1556    0.2987    0.7461    0.2773
      0.6756    0.5403    0.6444    0.3665    0.3810    0.6129    0.7948    0.3904
   
   C = 
   
      2.0405    1.3194    1.7048    1.8850    1.0072    2.2854    2.3532    0.9782
      2.7641    2.1346    2.3015    2.1074    1.5452    2.9972    2.9558    1.1605
      1.8555    1.3600    1.9655    1.4067    1.4494    2.2454    2.6270    1.1381
      2.3322    1.6003    2.1500    1.7651    1.4908    2.6737    2.9725    1.2333
      2.3613    2.1516    2.3968    1.3359    1.5402    2.4795    2.8772    0.9901
      2.0016    1.3508    1.9931    1.7592    1.1744    2.5466    2.5139    1.1071
      1.8518    1.4996    2.2938    1.4058    1.5390    2.1078    2.8854    1.1570
      2.0905    1.6876    1.5934    1.3198    1.3648    2.2324    2.4541    0.9105
   
   D = 
   
      2.0405    1.3194    1.7048    1.8850    1.0072    2.2854    2.3532    0.9782
      2.7641    2.1346    2.3015    2.1074    1.5452    2.9972    2.9558    1.1605
      1.8555    1.3600    1.9655    1.4067    1.4494    2.2454    2.6270    1.1381
      2.3322    1.6003    2.1500    1.7651    1.4908    2.6737    2.9725    1.2333
      2.3613    2.1516    2.3968    1.3359    1.5402    2.4795    2.8772    0.9901
      2.0016    1.3508    1.9931    1.7592    1.1744    2.5466    2.5139    1.1071
      1.8518    1.4996    2.2938    1.4058    1.5390    2.1078    2.8854    1.1570
      2.0905    1.6876    1.5934    1.3198    1.3648    2.2324    2.4541    0.9105
   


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

   
      0.6288    0.0876    0.7826    0.8147    0.5266    0.8536
      0.2783    0.7818    0.4828    0.5282    0.7844    0.7809
      0.9341    0.2365    0.9131    0.3258    0.7830    0.7111
      0.9051    0.6213    0.5276    0.1508    0.7189    0.6122
      0.3616    0.6096    0.6842    0.1022    0.3393    0.1695
   
   
      0.6288
      0.9341
      0.9051
      0.7818
      0.6213
      0.6096
      0.7826
      0.9131
      0.5276
      0.6842
      0.8147
      0.5282
      0.5266
      0.7844
      0.7830
      0.7189
      0.8536
      0.7809
      0.7111
      0.6122
   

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

   
      2.1020    6.1055    4.0655    4.1013    3.8402    4.5946
      8.6783    6.4511    7.4015    8.3153    1.0013    6.3736
      4.4873    3.6071    2.5488    2.9565    3.2004    4.7537
      3.3160    2.9827    9.8177    5.9345    8.6074    3.3511
      8.6987    5.0128    0.3703    5.0646    9.6206    1.1100
   
   
      0.0000    6.1055    0.0000    0.0000    0.0000    0.0000
      8.6783    6.4511    7.4015    8.3153    0.0000    6.3736
      0.0000    0.0000    0.0000    0.0000    0.0000    0.0000
      0.0000    0.0000    9.8177    5.9345    8.6074    0.0000
      8.6987    5.0128    0.0000    5.0646    9.6206    0.0000
   
   
      0.0000    6.1055    0.0000    0.0000    0.0000    0.0000
      8.6783    6.4511    7.4015    8.3153    0.0000    6.3736
      0.0000    0.0000    0.0000    0.0000    0.0000    0.0000
      0.0000    0.0000       NaN    5.9345    8.6074    0.0000
      8.6987    5.0128    0.0000    5.0646       NaN    0.0000
   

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

   
      4.5585    6.5000    3.0980    4.5167    8.5709    4.3414
      3.3715    1.1395    6.5000    8.0372    0.8082    2.7389
      2.9746    2.0073    9.4554    8.0746    0.6029    3.7334
      1.4946    6.5000    1.0314    8.3484    4.3321    6.5000
      6.5000    2.4245    6.5000    1.5437    1.1490    6.5000
   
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
   

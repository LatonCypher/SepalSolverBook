Vectors and Matrices
====================

Vectors and Matrices are fundamental to Linear Algebra. SepalSolver provides three array types: ``RowVec``, ``ColVec`` and ``Matrix``. ``RowVec`` and ``ColVec`` are 1D arrays while ``Matrix`` is a 2D array. 

Creating Vectors and Matrices
-----------------------------


.. code-block:: csharp

   // Row vector
   RowVec R = new double[] { 5, 6, 7, 1 };
   Console.WriteLine($"R = {R}");

   // Column vector
   ColVec C = new double[] { 8, 3, 4, 2, 7 };
   Console.WriteLine($"C = {C}");

   // Matrix
   Matrix M = new double[,] 
   {
       {5, -2, 3, 7 },
       {2, 1, -7, 3 },
       {4, 8, 9, 1 },
       {0, 5, -6, -3 }
   };
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R = 
    5   6   7   1 
   
   C = 
    8 
    3 
    4 
    2 
    7 
   
   M = 
    5  -2   3   7 
    2   1  -7   3 
    4   8   9   1 
    0   5  -6  -3 
   


Vectors and Matrices can also be initialized using random
---------------------------------------------------------

.. code-block:: csharp

   // Row vector
   RowVec R = Rand(7);
   Console.WriteLine($"R = {R}");

   // Column vector
   ColVec C = Rand(5);
   Console.WriteLine($"C = {C}");

   // Matrix
   Matrix M = Rand(8, 7);
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R = 
      0.9155    0.4523    0.8726    0.5625    0.1754    0.4310    0.7581
   
   C = 
      0.7374
      0.3510
      0.7153
      0.2542
      0.8729
   
   M = 
      0.2029    0.4861    0.9125    0.7824    0.8573    0.1333    0.4663
      0.6343    0.9761    0.7347    0.4289    0.2877    0.6292    0.6657
      0.7151    0.3121    0.8719    0.6906    0.5791    0.6801    0.9563
      0.9828    0.9882    0.0766    0.5687    0.1973    0.3310    0.6100
      0.4583    0.1958    0.9834    0.7542    0.2171    0.3482    0.2896
      0.4358    0.2613    0.9871    0.4609    0.5606    0.4599    0.2411
      0.1827    0.3150    0.1143    0.8854    0.9059    0.8349    0.8286
      0.5089    0.7234    0.3593    0.4822    0.8626    0.8793    0.4551
   

Vectors can be initialized using Zeros, Ones, Eye etc
-----------------------------------------------------

.. code-block:: csharp

   // Row vector
   RowVec R = Zeros(7);
   Console.WriteLine($"R = {R}");

   // Column vector
   ColVec C = Ones(5);
   Console.WriteLine($"C = {C}");

   // Matrix
   Matrix M = Eye(7, 7);
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R = 
    0   0   0   0   0   0   0 
   
   C = 
    1 
    1 
    1 
    1 
    1 
   
   M = 
    1   0   0   0   0   0   0 
    0   1   0   0   0   0   0 
    0   0   1   0   0   0   0 
    0   0   0   1   0   0   0 
    0   0   0   0   1   0   0 
    0   0   0   0   0   1   0 
    0   0   0   0   0   0   1 
   

Vectors and Matrices can be concatenated
----------------------------------------

.. code-block:: csharp

   RowVec R1 = Rand(4);
   Console.WriteLine($"R1 = {R1}");
   RowVec R2 = Rand(5);
   Console.WriteLine($"R2 = {R2}");

   // Horizontal concatenation
   RowVec R3 = Hcat(R1, R2);
   Console.WriteLine($"R3 = {R3}");

   ColVec C1 = Rand(10);
   Console.WriteLine($"C1 = {C1}");
   ColVec C2 = Rand(10);
   Console.WriteLine($"C2 = {C2}");

   // Horizontal concatenation
   Matrix M = Hcat(C1, C2);
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R1 = 
      0.9630    0.4227    0.5217    0.5209
   
   R2 = 
      0.9081    0.7428    0.4436    0.5856    0.1245
   
   R3 = 
      0.9630    0.4227    0.5217    0.5209    0.9081    0.7428    0.4436    0.5856    0.1245
   
   C1 = 
      0.9729
      0.7605
      0.7858
      0.5336
      0.6529
      0.1849
      0.6421
      0.4584
      0.4658
      0.9261
   
   C2 = 
      0.8475
      0.0595
      0.5041
      0.5058
      0.3590
      0.5340
      0.8075
      0.1461
      0.8508
      0.9223
   
   M = 
      0.9729    0.8475
      0.7605    0.0595
      0.7858    0.5041
      0.5336    0.5058
      0.6529    0.3590
      0.1849    0.5340
      0.6421    0.8075
      0.4584    0.1461
      0.4658    0.8508
      0.9261    0.9223
   


Vertical Concatenation
----------------------

.. code-block:: csharp

   RowVec R1 = Rand(4);
   Console.WriteLine($"R1 = {R1}");
   RowVec R2 = Rand(4);
   Console.WriteLine($"R2 = {R2}");

   // Vertical concatenation
   Matrix M = Vcat(R1, R2);
   Console.WriteLine($"M = {M}");

   ColVec C1 = Rand(10);
   Console.WriteLine($"C1 = {C1}");
   ColVec C2 = Rand(2);
   Console.WriteLine($"C2 = {C2}");

   // Vertical concatenation
   ColVec C3 = Vcat(C1, C2);
   Console.WriteLine($"C3 = {C3}");




Ouput


.. terminal::

   R1 = 
      0.6254    0.9284    0.7159    0.5401
   
   R2 = 
      0.8438    0.3925    0.2040    0.1900
   
   M = 
      0.6254    0.9284    0.7159    0.5401
      0.8438    0.3925    0.2040    0.1900
   
   C1 = 
      0.4698
      0.9205
      0.0621
      0.1406
      0.4131
      0.6494
      0.4601
      0.2070
      0.2143
      0.1806
   
   C2 = 
      0.1551
      0.4472
   
   C3 = 
      0.4698
      0.9205
      0.0621
      0.1406
      0.4131
      0.6494
      0.4601
      0.2070
      0.2143
      0.1806
      0.1551
      0.4472
   

Flipping a Matrix
-----------------
We can flip a Matrix vertically (flipud) or horizontally (fliplr). 


.. code-block:: csharp


   Matrix M = new double[,]
   {
       {5, -2, 3, 7 },
       {2, 1, -7, 3 },
       {4, 8, 9, 1 },
       {0, 5, -6, -3 }
   };
   Console.WriteLine($"M = {M}");
   Console.WriteLine($"Flipud(M) = {Flipud(M)}");
   Console.WriteLine($"Fliplr(M) = {Fliplr(M)}");




Ouput


.. terminal::

   M = 
    5  -2   3   7 
    2   1  -7   3 
    4   8   9   1 
    0   5  -6  -3 
   
   Flipud(M) = 
    0   5  -6  -3 
    4   8   9   1 
    2   1  -7   3 
    5  -2   3   7 
   
   Fliplr(M) = 
    7   3  -2   5 
    3  -7   1   2 
    1   9   8   4 
   -3  -6   5   0 
   

Extract a Triangular Portion of Matrix
--------------------------------------

.. code-block:: csharp

   Matrix M = new double[,]
   {
       {5, -2, 3, 7 },
       {2, 1, -7, 3 },
       {4, 8, 9, 1 },
       {0, 5, -6, -3 }
   };

   Console.WriteLine($"Triu(M) = {Triu(M)}");
   Console.WriteLine($"Tril(M) = {Tril(M)}");





Ouput


.. terminal::

   Triu(M) = 
    5  -2   3   7 
    0   1  -7   3 
    0   0   9   1 
    0   0   0  -3 
   
   Tril(M) = 
    5   0   0   0 
    2   1   0   0 
    4   8   9   0 
    0   5  -6  -3 
   


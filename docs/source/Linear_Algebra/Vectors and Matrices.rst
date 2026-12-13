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
      0.6797    0.4471    0.1526    0.2333    0.2901    0.5430    0.4295
   
   C = 
      0.4891
      0.5940
      0.1012
      0.0381
      0.6623
   
   M = 
      0.9889    0.6198    0.6477    0.5060    0.0883    0.3979    0.2094
      0.1843    0.4162    0.2305    0.2871    0.5632    0.1135    0.3967
      0.4812    0.4834    0.7122    0.4602    0.9992    0.9611    0.3750
      0.6816    0.8487    0.5713    0.4210    0.6345    0.9096    0.0324
      0.7908    0.4466    0.5275    0.7244    0.1521    0.1349    0.7024
      0.7363    0.2499    0.4183    0.8509    0.7326    0.0162    0.5432
      0.9231    0.7746    0.2090    0.3739    0.1393    0.9553    0.8931
      0.5150    0.4422    0.0564    0.8960    0.1441    0.3150    0.8787
   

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
      0.7225    0.9516    0.8684    0.1851
   
   R2 = 
      0.0037    0.3227    0.9461    0.5099    0.4004
   
   R3 = 
      0.7225    0.9516    0.8684    0.1851    0.0037    0.3227    0.9461    0.5099    0.4004
   
   C1 = 
      0.4646
      0.2732
      0.6382
      0.9242
      0.3653
      0.3093
      0.3762
      0.7783
      0.5729
      0.9334
   
   C2 = 
      0.9295
      0.0674
      0.2246
      0.8647
      0.1887
      0.4270
      0.5878
      0.2784
      0.6070
      0.4044
   
   M = 
      0.4646    0.9295
      0.2732    0.0674
      0.6382    0.2246
      0.9242    0.8647
      0.3653    0.1887
      0.3093    0.4270
      0.3762    0.5878
      0.7783    0.2784
      0.5729    0.6070
      0.9334    0.4044
   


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
      0.6084    0.8464    0.3171    0.6785
   
   R2 = 
      0.3410    0.8069    0.7236    0.9780
   
   M = 
      0.6084    0.8464    0.3171    0.6785
      0.3410    0.8069    0.7236    0.9780
   
   C1 = 
      0.8017
      0.8875
      0.4322
      0.4397
      0.9613
      0.9760
      0.6780
      0.8200
      0.7624
      0.9587
   
   C2 = 
      0.3483
      0.7086
   
   C3 = 
      0.8017
      0.8875
      0.4322
      0.4397
      0.9613
      0.9760
      0.6780
      0.8200
      0.7624
      0.9587
      0.3483
      0.7086
   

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
   


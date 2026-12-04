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
      0.4190    0.1155    0.7280    0.9683    0.0012    0.7181    0.7222
   
   C = 
      0.4386
      0.8342
      0.0775
      0.5304
      0.1275
   
   M = 
      0.9069    0.6636    0.0108    0.8790    0.8055    0.8305    0.4235
      0.5047    0.8339    0.4211    0.0633    0.5267    0.9722    0.9766
      0.7498    0.5593    0.3638    0.8576    0.6049    0.4695    0.9477
      0.1086    0.9161    0.8046    0.1282    0.4994    0.3547    0.2351
      0.7807    0.6668    0.2832    0.4566    0.4744    0.6106    0.5888
      0.4552    0.4115    0.2582    0.6663    0.3887    0.8688    0.3212
      0.7876    0.0876    0.7746    0.1811    0.2984    0.7953    0.9369
      0.0801    0.9316    0.7970    0.8765    0.9283    0.7626    0.9975
   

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
   RowVec R3 = Hcart(R1, R2);
   Console.WriteLine($"R3 = {R3}");

   ColVec C1 = Rand(10);
   Console.WriteLine($"C1 = {C1}");
   ColVec C2 = Rand(10);
   Console.WriteLine($"C2 = {C2}");

   // Horizontal concatenation
   Matrix M = Hcart(C1, C2);
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R1 = 
      0.3219    0.0476    0.0933    0.3137
   
   R2 = 
      0.7879    0.7390    0.3898    0.3016    0.6576
   
   R3 = 
      0.3219    0.0476    0.0933    0.3137    0.7879    0.7390    0.3898    0.3016    0.6576
   
   C1 = 
      0.7765
      0.3966
      0.4962
      0.0146
      0.5367
      0.9631
      0.7778
      0.2794
      0.7772
      0.2615
   
   C2 = 
      0.3903
      0.6405
      0.0786
      0.8988
      0.1137
      0.4379
      0.7182
      0.5429
      0.1860
      0.4925
   
   M = 
      0.7765    0.3903
      0.3966    0.6405
      0.4962    0.0786
      0.0146    0.8988
      0.5367    0.1137
      0.9631    0.4379
      0.7778    0.7182
      0.2794    0.5429
      0.7772    0.1860
      0.2615    0.4925
   


Vertical Concatenation
----------------------

.. code-block:: csharp

   RowVec R1 = Rand(4);
   Console.WriteLine($"R1 = {R1}");
   RowVec R2 = Rand(4);
   Console.WriteLine($"R2 = {R2}");

   // Vertical concatenation
   Matrix M = Vcart(R1, R2);
   Console.WriteLine($"M = {M}");

   ColVec C1 = Rand(10);
   Console.WriteLine($"C1 = {C1}");
   ColVec C2 = Rand(2);
   Console.WriteLine($"C2 = {C2}");

   // Vertical concatenation
   ColVec C3 = Vcart(C1, C2);
   Console.WriteLine($"C3 = {C3}");




Ouput


.. terminal::

   R1 = 
      0.4249    0.1153    0.0646    0.9259
   
   R2 = 
      0.2217    0.0597    0.7988    0.8730
   
   M = 
      0.4249    0.1153    0.0646    0.9259
      0.2217    0.0597    0.7988    0.8730
   
   C1 = 
      0.8499
      0.2125
      0.8894
      0.0403
      0.4030
      0.7429
      0.0584
      0.4408
      0.7642
      0.5458
   
   C2 = 
      0.0610
      0.2775
   
   C3 = 
      0.8499
      0.2125
      0.8894
      0.0403
      0.4030
      0.7429
      0.0584
      0.4408
      0.7642
      0.5458
      0.0610
      0.2775
   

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
   


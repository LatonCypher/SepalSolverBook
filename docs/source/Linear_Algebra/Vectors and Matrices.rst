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
      0.8859    0.6004    0.5107    0.1920    0.3956    0.9485    0.4150
   
   C = 
      0.8317
      0.3844
      0.5553
      0.7569
      0.3890
   
   M = 
      0.6514    0.0799    0.8800    0.0136    0.8593    0.8677    0.9448
      0.9231    0.3437    0.8190    0.2400    0.7597    0.0882    0.3827
      0.4156    0.6974    0.9939    0.9155    0.5780    0.3472    0.7505
      0.4478    0.5911    0.8338    0.4710    0.6910    0.6044    0.0186
      0.0131    0.4754    0.0652    0.7422    0.7477    0.8981    0.7167
      0.4179    0.3165    0.1496    0.6939    0.6944    0.7055    0.8862
      0.0704    0.8903    0.4069    0.2535    0.9603    0.3285    0.2083
      0.6662    0.6164    0.9588    0.6025    0.2573    0.5469    0.2773
   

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
      0.9219    0.7216    0.1341    0.8983
   
   R2 = 
      0.8107    0.9590    0.0123    0.9715    0.7287
   
   R3 = 
      0.9219    0.7216    0.1341    0.8983    0.8107    0.9590    0.0123    0.9715    0.7287
   
   C1 = 
      0.3920
      0.2693
      0.7500
      0.3700
      0.5336
      0.5441
      0.9613
      0.0770
      0.9784
      0.6634
   
   C2 = 
      0.5453
      0.8136
      0.9557
      0.2181
      0.0669
      0.0844
      0.0724
      0.6205
      0.6423
      0.6991
   
   M = 
      0.3920    0.5453
      0.2693    0.8136
      0.7500    0.9557
      0.3700    0.2181
      0.5336    0.0669
      0.5441    0.0844
      0.9613    0.0724
      0.0770    0.6205
      0.9784    0.6423
      0.6634    0.6991
   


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
      0.3326    0.9721    0.4317    0.5884
   
   R2 = 
      0.2377    0.7175    0.9480    0.4821
   
   M = 
      0.3326    0.9721    0.4317    0.5884
      0.2377    0.7175    0.9480    0.4821
   
   C1 = 
      0.2345
      0.8426
      0.6223
      0.9742
      0.1792
      0.9017
      0.6843
      0.8742
      0.0235
      0.5832
   
   C2 = 
      0.7201
      0.1339
   
   C3 = 
      0.2345
      0.8426
      0.6223
      0.9742
      0.1792
      0.9017
      0.6843
      0.8742
      0.0235
      0.5832
      0.7201
      0.1339
   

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
   


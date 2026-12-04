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
      0.5955    0.5821    0.9410    0.8555    0.3775    0.5350    0.5293
   
   C = 
      0.0903
      0.4442
      0.1631
      0.6397
      0.2438
   
   M = 
      0.0936    0.0975    0.6503    0.9349    0.7683    0.4399    0.5102
      0.5444    0.4023    0.8440    0.1219    0.0022    0.3771    0.4137
      0.3686    0.5375    0.3336    0.8477    0.7849    0.6256    0.1711
      0.0049    0.3124    0.4814    0.6623    0.7910    0.1033    0.3344
      0.3467    0.6318    0.2033    0.1596    0.2878    0.4469    0.9357
      0.0471    0.7894    0.2320    0.8247    0.0286    0.2496    0.5311
      0.6317    0.5625    0.7412    0.7596    0.4712    0.7457    0.1141
      0.2159    0.8652    0.4492    0.4906    0.8018    0.6125    0.2628
   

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
      0.3619    0.5204    0.5978    0.1732
   
   R2 = 
      0.8154    0.7128    0.2309    0.9685    0.4563
   
   R3 = 
      0.3619    0.5204    0.5978    0.1732    0.8154    0.7128    0.2309    0.9685    0.4563
   
   C1 = 
      0.9407
      0.3678
      0.5924
      0.4138
      0.5921
      0.9165
      0.6569
      0.6859
      0.2735
      0.2863
   
   C2 = 
      0.3268
      0.7198
      0.9615
      0.2554
      0.3512
      0.4291
      0.6820
      0.7911
      0.9404
      0.9612
   
   M = 
      0.9407    0.3268
      0.3678    0.7198
      0.5924    0.9615
      0.4138    0.2554
      0.5921    0.3512
      0.9165    0.4291
      0.6569    0.6820
      0.6859    0.7911
      0.2735    0.9404
      0.2863    0.9612
   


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
      0.2849    0.8004    0.4168    0.8613
   
   R2 = 
      0.3141    0.9941    0.5558    0.0365
   
   M = 
      0.2849    0.8004    0.4168    0.8613
      0.3141    0.9941    0.5558    0.0365
   
   C1 = 
      0.4037
      0.2194
      0.5239
      0.9373
      0.5375
      0.7453
      0.4420
      0.2733
      0.9939
      0.1538
   
   C2 = 
      0.1610
      0.9497
   
   C3 = 
      0.4037
      0.2194
      0.5239
      0.9373
      0.5375
      0.7453
      0.4420
      0.2733
      0.9939
      0.1538
      0.1610
      0.9497
   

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
   


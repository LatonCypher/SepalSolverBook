Vectors and Matrices
********************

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
      0.4741    0.2817    0.1003    0.2982    0.0469    0.4223    0.8422
   
   C = 
      0.4499
      0.2356
      0.8478
      0.4285
      0.6270
   
   M = 
      0.0112    0.6963    0.8374    0.8718    0.5231    0.7718    0.0679
      0.3085    0.4305    0.1669    0.9328    0.5444    0.7057    0.2418
      0.0385    0.7799    0.1692    0.8792    0.9694    0.1580    0.1140
      0.6400    0.4308    0.6396    0.8789    0.0633    0.4391    0.3817
      0.7349    0.9202    0.9575    0.4837    0.4690    0.5693    0.2234
      0.5640    0.7684    0.4696    0.3367    0.6087    0.9248    0.8802
      0.5961    0.5309    0.9037    0.8329    0.5703    0.7844    0.0420
      0.7778    0.4536    0.8476    0.1843    0.4049    0.0429    0.1476
   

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
      0.7131    0.7190    0.2033    0.8969
   
   R2 = 
      0.5935    0.3631    0.7303    0.4572    0.5708
   
   R3 = 
      0.7131    0.7190    0.2033    0.8969    0.5935    0.3631    0.7303    0.4572    0.5708
   
   C1 = 
      0.8094
      0.6545
      0.9189
      0.6597
      0.8513
      0.5388
      0.0273
      0.3983
      0.9460
      0.8386
   
   C2 = 
      0.5177
      0.0067
      0.0379
      0.7032
      0.2462
      0.0020
      0.9204
      0.9425
      0.5733
      0.6466
   
   M = 
      0.8094    0.5177
      0.6545    0.0067
      0.9189    0.0379
      0.6597    0.7032
      0.8513    0.2462
      0.5388    0.0020
      0.0273    0.9204
      0.3983    0.9425
      0.9460    0.5733
      0.8386    0.6466
   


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
      0.3751    0.4753    0.2273    0.4696
   
   R2 = 
      0.2303    0.1245    0.2700    0.9281
   
   M = 
      0.3751    0.4753    0.2273    0.4696
      0.2303    0.1245    0.2700    0.9281
   
   C1 = 
      0.6560
      0.4336
      0.0316
      0.1678
      0.6968
      0.8160
      0.0140
      0.5933
      0.9023
      0.6666
   
   C2 = 
      0.3107
      0.9362
   
   C3 = 
      0.6560
      0.4336
      0.0316
      0.1678
      0.6968
      0.8160
      0.0140
      0.5933
      0.9023
      0.6666
      0.3107
      0.9362
   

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
   


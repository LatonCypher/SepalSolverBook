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
      0.5000    0.8356    0.1088    0.6855    0.9722    0.5277    0.7591
   
   C = 
      0.1492
      0.9538
      0.9783
      0.2313
      0.8179
   
   M = 
      0.2204    0.0506    0.9749    0.1400    0.1141    0.9236    0.6464
      0.1797    0.1928    0.8134    0.5928    0.6913    0.7746    0.5936
      0.2209    0.6538    0.0707    0.4929    0.2876    0.4465    0.8777
      0.4403    0.9900    0.1475    0.6846    0.7811    0.3682    0.7820
      0.3124    0.6936    0.4329    0.3242    0.7687    0.2830    0.5738
      0.2434    0.7642    0.3259    0.5943    0.0492    0.0947    0.2238
      0.5093    0.3796    0.1254    0.9935    0.0324    0.7108    0.9107
      0.6068    0.8690    0.9786    0.5554    0.2790    0.6835    0.3978
   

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
      0.6281    0.1799    0.9531    0.2466
   
   R2 = 
      0.7698    0.5746    0.0642    0.7196    0.6476
   
   R3 = 
      0.6281    0.1799    0.9531    0.2466    0.7698    0.5746    0.0642    0.7196    0.6476
   
   C1 = 
      0.5390
      0.6171
      0.7941
      0.3980
      0.6063
      0.2073
      0.0797
      0.0242
      0.4432
      0.7464
   
   C2 = 
      0.8078
      0.2668
      0.1317
      0.5800
      0.0364
      0.0998
      0.1097
      0.4202
      0.4170
      0.6991
   
   M = 
      0.5390    0.8078
      0.6171    0.2668
      0.7941    0.1317
      0.3980    0.5800
      0.6063    0.0364
      0.2073    0.0998
      0.0797    0.1097
      0.0242    0.4202
      0.4432    0.4170
      0.7464    0.6991
   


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
      0.3730    0.1476    0.0009    0.7575
   
   R2 = 
      0.9070    0.7866    0.9043    0.4370
   
   M = 
      0.3730    0.1476    0.0009    0.7575
      0.9070    0.7866    0.9043    0.4370
   
   C1 = 
      0.7003
      0.4469
      0.9687
      0.3583
      0.3195
      0.2314
      0.0893
      0.9265
      0.1096
      0.4108
   
   C2 = 
      0.5370
      0.6747
   
   C3 = 
      0.7003
      0.4469
      0.9687
      0.3583
      0.3195
      0.2314
      0.0893
      0.9265
      0.1096
      0.4108
      0.5370
      0.6747
   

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
   


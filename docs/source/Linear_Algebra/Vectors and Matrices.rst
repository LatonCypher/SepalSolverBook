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
      0.1029    0.7144    0.4156    0.3574    0.7532    0.5342    0.9855
   
   C = 
      0.1162
      0.0927
      0.9095
      0.8722
      0.7360
   
   M = 
      0.0133    0.9766    0.7068    0.2070    0.0790    0.8991    0.4106
      0.5318    0.7128    0.1954    0.7859    0.8547    0.6545    0.1195
      0.0735    0.0794    0.7877    0.9259    0.9954    0.5853    0.6571
      0.6729    0.8817    0.8917    0.6835    0.6119    0.4743    0.0360
      0.0520    0.8623    0.1627    0.8411    0.5275    0.9675    0.9055
      0.2997    0.9810    0.9464    0.3600    0.4184    0.5868    0.9961
      0.5753    0.6435    0.1338    0.6427    0.1724    0.5912    0.2309
      0.4035    0.5693    0.8791    0.3275    0.2576    0.1669    0.8762
   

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
      0.2589    0.1501    0.8553    0.9259
   
   R2 = 
      0.2770    0.7685    0.0115    0.9765    0.6475
   
   R3 = 
      0.2589    0.1501    0.8553    0.9259    0.2770    0.7685    0.0115    0.9765    0.6475
   
   C1 = 
      0.7344
      0.6473
      0.1887
      0.9443
      0.2036
      0.8136
      0.9898
      0.4211
      0.5282
      0.8465
   
   C2 = 
      0.8389
      0.3241
      0.0244
      0.9280
      0.2564
      0.7190
      0.8041
      0.0642
      0.2208
      0.5199
   
   M = 
      0.7344    0.8389
      0.6473    0.3241
      0.1887    0.0244
      0.9443    0.9280
      0.2036    0.2564
      0.8136    0.7190
      0.9898    0.8041
      0.4211    0.0642
      0.5282    0.2208
      0.8465    0.5199
   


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
      0.6438    0.3162    0.5533    0.0770
   
   R2 = 
      0.9464    0.1353    0.1688    0.1335
   
   M = 
      0.6438    0.3162    0.5533    0.0770
      0.9464    0.1353    0.1688    0.1335
   
   C1 = 
      0.7985
      0.8791
      0.0477
      0.0680
      0.7197
      0.1698
      0.9116
      0.0750
      0.1205
      0.8384
   
   C2 = 
      0.4718
      0.1411
   
   C3 = 
      0.7985
      0.8791
      0.0477
      0.0680
      0.7197
      0.1698
      0.9116
      0.0750
      0.1205
      0.8384
      0.4718
      0.1411
   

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
   


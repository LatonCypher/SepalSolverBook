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
      0.0412    0.0534    0.0523    0.5987    0.2284    0.7378    0.8172
   
   C = 
      0.5876
      0.1461
      0.4147
      0.4128
      0.3387
   
   M = 
      0.6446    0.7220    0.6756    0.2135    0.6279    0.2704    0.3385
      0.1958    0.0624    0.4219    0.1156    0.6158    0.2482    0.6973
      0.6826    0.9697    0.5055    0.0998    0.2733    0.3688    0.5702
      0.2955    0.5536    0.4734    0.7267    0.3118    0.7262    0.5364
      0.6358    0.0878    0.4190    0.2377    0.0497    0.6258    0.0276
      0.4924    0.8216    0.9381    0.9926    0.8203    0.6477    0.9018
      0.8447    0.6585    0.1762    0.8413    0.9825    0.2664    0.4365
      0.2467    0.8782    0.7137    0.5013    0.8792    0.2547    0.9519
   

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
      0.6887    0.5259    0.6940    0.5542
   
   R2 = 
      0.3954    0.6671    0.8636    0.3220    0.3795
   
   R3 = 
      0.6887    0.5259    0.6940    0.5542    0.3954    0.6671    0.8636    0.3220    0.3795
   
   C1 = 
      0.0106
      0.9305
      0.7457
      0.0136
      0.5327
      0.5564
      0.6070
      0.7210
      0.0805
      0.0379
   
   C2 = 
      0.6914
      0.0099
      0.0161
      0.3488
      0.4765
      0.7465
      0.0592
      0.1267
      0.0197
      0.6125
   
   M = 
      0.0106    0.6914
      0.9305    0.0099
      0.7457    0.0161
      0.0136    0.3488
      0.5327    0.4765
      0.5564    0.7465
      0.6070    0.0592
      0.7210    0.1267
      0.0805    0.0197
      0.0379    0.6125
   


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
      0.2126    0.7613    0.0935    0.7821
   
   R2 = 
      0.4614    0.0525    0.8208    0.3795
   
   M = 
      0.2126    0.7613    0.0935    0.7821
      0.4614    0.0525    0.8208    0.3795
   
   C1 = 
      0.4052
      0.0574
      0.0178
      0.8146
      0.4370
      0.5928
      0.3110
      0.2166
      0.8869
      0.2613
   
   C2 = 
      0.6836
      0.4432
   
   C3 = 
      0.4052
      0.0574
      0.0178
      0.8146
      0.4370
      0.5928
      0.3110
      0.2166
      0.8869
      0.2613
      0.6836
      0.4432
   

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
   


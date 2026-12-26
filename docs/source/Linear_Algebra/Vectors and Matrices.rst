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
      0.3229    0.2483    0.2079    0.9353    0.7247    0.1065    0.0011
   
   C = 
      0.9224
      0.1497
      0.5946
      0.8858
      0.2236
   
   M = 
      0.3930    0.8878    0.0756    0.2226    0.3957    0.2603    0.9892
      0.3809    0.6731    0.4657    0.0059    0.7566    0.7454    0.1406
      0.6431    0.4891    0.0860    0.4380    0.1651    0.2013    0.4955
      0.1984    0.9578    0.2770    0.5444    0.6120    0.9395    0.1267
      0.8990    0.4378    0.0190    0.0600    0.6239    0.0383    0.6376
      0.3977    0.9800    0.3476    0.0774    0.1008    0.2776    0.3955
      0.8639    0.5403    0.8399    0.0094    0.6338    0.2464    0.8527
      0.9841    0.8300    0.9855    0.1987    0.3225    0.7923    0.4425
   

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
      0.3178    0.0321    0.7301    0.2496
   
   R2 = 
      0.4302    0.1310    0.5412    0.4582    0.8016
   
   R3 = 
      0.3178    0.0321    0.7301    0.2496    0.4302    0.1310    0.5412    0.4582    0.8016
   
   C1 = 
      0.8018
      0.3717
      0.5114
      0.8590
      0.6643
      0.7758
      0.4976
      0.6973
      0.5333
      0.8053
   
   C2 = 
      0.8055
      0.6774
      0.0481
      0.1181
      0.6711
      0.4772
      0.0284
      0.8734
      0.2646
      0.1714
   
   M = 
      0.8018    0.8055
      0.3717    0.6774
      0.5114    0.0481
      0.8590    0.1181
      0.6643    0.6711
      0.7758    0.4772
      0.4976    0.0284
      0.6973    0.8734
      0.5333    0.2646
      0.8053    0.1714
   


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
      0.4079    0.8831    0.7435    0.8925
   
   R2 = 
      0.0859    0.5742    0.6082    0.4194
   
   M = 
      0.4079    0.8831    0.7435    0.8925
      0.0859    0.5742    0.6082    0.4194
   
   C1 = 
      0.1540
      0.1280
      0.1457
      0.9543
      0.0364
      0.5253
      0.2874
      0.7643
      0.8769
      0.5444
   
   C2 = 
      0.0931
      0.3659
   
   C3 = 
      0.1540
      0.1280
      0.1457
      0.9543
      0.0364
      0.5253
      0.2874
      0.7643
      0.8769
      0.5444
      0.0931
      0.3659
   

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
   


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
      0.3824    0.9797    0.9427    0.5279    0.1037    0.3316    0.1051
   
   C = 
      0.9680
      0.7518
      0.3077
      0.8999
      0.3533
   
   M = 
      0.2329    0.1608    0.0635    0.9824    0.0366    0.3251    0.4059
      0.8034    0.6043    0.1500    0.2531    0.0253    0.5586    0.6620
      0.8995    0.7352    0.3880    0.7756    0.2512    0.5478    0.7000
      0.9044    0.3746    0.4584    0.5255    0.0608    0.8462    0.9231
      0.8657    0.7835    0.1279    0.4500    0.1640    0.6721    0.3005
      0.1987    0.7249    0.5087    0.8877    0.6904    0.1521    0.3415
      0.6018    0.2197    0.7921    0.7685    0.9155    0.0160    0.9860
      0.7891    0.9277    0.1778    0.6664    0.8909    0.6637    0.1657
   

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
      0.1912    0.7355    0.6142    0.2453
   
   R2 = 
      0.9132    0.2930    0.9060    0.0172    0.0630
   
   R3 = 
      0.1912    0.7355    0.6142    0.2453    0.9132    0.2930    0.9060    0.0172    0.0630
   
   C1 = 
      0.2285
      0.5515
      0.4751
      0.5578
      0.0332
      0.6591
      0.5474
      0.3621
      0.4583
      0.9668
   
   C2 = 
      0.2612
      0.6555
      0.3053
      0.6323
      0.7496
      0.2022
      0.2323
      0.1357
      0.7664
      0.0856
   
   M = 
      0.2285    0.2612
      0.5515    0.6555
      0.4751    0.3053
      0.5578    0.6323
      0.0332    0.7496
      0.6591    0.2022
      0.5474    0.2323
      0.3621    0.1357
      0.4583    0.7664
      0.9668    0.0856
   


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
      0.8043    0.6212    0.5730    0.2142
   
   R2 = 
      0.2332    0.6578    0.1513    0.6359
   
   M = 
      0.8043    0.6212    0.5730    0.2142
      0.2332    0.6578    0.1513    0.6359
   
   C1 = 
      0.3274
      0.7117
      0.5862
      0.2885
      0.6430
      0.4006
      0.0848
      0.6103
      0.0049
      0.8236
   
   C2 = 
      0.6889
      0.6309
   
   C3 = 
      0.3274
      0.7117
      0.5862
      0.2885
      0.6430
      0.4006
      0.0848
      0.6103
      0.0049
      0.8236
      0.6889
      0.6309
   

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
   


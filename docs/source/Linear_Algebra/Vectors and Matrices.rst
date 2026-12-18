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
      0.5732    0.2456    0.1391    0.6254    0.8083    0.8401    0.8377
   
   C = 
      0.8196
      0.8174
      0.8214
      0.3754
      0.5200
   
   M = 
      0.7060    0.2793    0.2825    0.3612    0.2484    0.3694    0.1238
      0.2522    0.3053    0.7724    0.7369    0.5989    0.1740    0.4482
      0.0032    0.2400    0.6421    0.2119    0.3627    0.6710    0.7529
      0.3582    0.7118    0.4720    0.0716    0.7213    0.6229    0.1318
      0.4908    0.2810    0.0819    0.7654    0.6892    0.6351    0.2932
      0.5529    0.4710    0.0382    0.7469    0.4384    0.5711    0.1955
      0.6413    0.4810    0.8263    0.0070    0.2754    0.4544    0.9393
      0.3613    0.4621    0.1956    0.6928    0.6951    0.3612    0.7902
   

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
      0.1865    0.2930    0.7325    0.3731
   
   R2 = 
      0.0388    0.1935    0.1939    0.8486    0.7280
   
   R3 = 
      0.1865    0.2930    0.7325    0.3731    0.0388    0.1935    0.1939    0.8486    0.7280
   
   C1 = 
      0.2600
      0.2131
      0.9494
      0.1782
      0.3146
      0.5409
      0.5390
      0.1022
      0.1545
      0.4783
   
   C2 = 
      0.0525
      0.7249
      0.2564
      0.1929
      0.0606
      0.1006
      0.4708
      0.6112
      0.6307
      0.7757
   
   M = 
      0.2600    0.0525
      0.2131    0.7249
      0.9494    0.2564
      0.1782    0.1929
      0.3146    0.0606
      0.5409    0.1006
      0.5390    0.4708
      0.1022    0.6112
      0.1545    0.6307
      0.4783    0.7757
   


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
      0.7802    0.3744    0.8745    0.1951
   
   R2 = 
      0.4445    0.0872    0.8007    0.9739
   
   M = 
      0.7802    0.3744    0.8745    0.1951
      0.4445    0.0872    0.8007    0.9739
   
   C1 = 
      0.7991
      0.2203
      0.0600
      0.2534
      0.8290
      0.6672
      0.0575
      0.3343
      0.9735
      0.4707
   
   C2 = 
      0.4090
      0.8802
   
   C3 = 
      0.7991
      0.2203
      0.0600
      0.2534
      0.8290
      0.6672
      0.0575
      0.3343
      0.9735
      0.4707
      0.4090
      0.8802
   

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
   


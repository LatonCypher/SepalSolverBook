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
      0.7718    0.8478    0.3013    0.5517    0.7702    0.1741    0.7278
   
   C = 
      0.8642
      0.1078
      0.0520
      0.3394
      0.2249
   
   M = 
      0.8001    0.7339    0.9187    0.2996    0.0225    0.6663    0.2423
      0.8325    0.1723    0.1517    0.1631    0.9540    0.9053    0.0108
      0.4552    0.7884    0.9132    0.4951    0.1552    0.9139    0.1305
      0.8381    0.4617    0.2953    0.5863    0.7793    0.1974    0.3160
      0.9300    0.7237    0.2245    0.0056    0.6816    0.0933    0.4601
      0.4330    0.4448    0.5452    0.6281    0.2044    0.3774    0.5726
      0.1632    0.9988    0.8183    0.9161    0.8905    0.0275    0.9412
      0.8182    0.2587    0.2641    0.3207    0.1158    0.4140    0.4891
   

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
      0.8963    0.7985    0.7223    0.6433
   
   R2 = 
      0.2474    0.4780    0.7594    0.8060    0.4880
   
   R3 = 
      0.8963    0.7985    0.7223    0.6433    0.2474    0.4780    0.7594    0.8060    0.4880
   
   C1 = 
      0.3569
      0.9845
      0.4881
      0.8304
      0.2851
      0.0469
      0.6372
      0.8099
      0.1820
      0.6086
   
   C2 = 
      0.3619
      0.9804
      0.3125
      0.8493
      0.5554
      0.2799
      0.0254
      0.5783
      0.3556
      0.0832
   
   M = 
      0.3569    0.3619
      0.9845    0.9804
      0.4881    0.3125
      0.8304    0.8493
      0.2851    0.5554
      0.0469    0.2799
      0.6372    0.0254
      0.8099    0.5783
      0.1820    0.3556
      0.6086    0.0832
   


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
      0.3349    0.0530    0.3968    0.6820
   
   R2 = 
      0.4696    0.6655    0.1524    0.1486
   
   M = 
      0.3349    0.0530    0.3968    0.6820
      0.4696    0.6655    0.1524    0.1486
   
   C1 = 
      0.9780
      0.4283
      0.0725
      0.3095
      0.9606
      0.2814
      0.9793
      0.5772
      0.6393
      0.7767
   
   C2 = 
      0.2343
      0.2647
   
   C3 = 
      0.9780
      0.4283
      0.0725
      0.3095
      0.9606
      0.2814
      0.9793
      0.5772
      0.6393
      0.7767
      0.2343
      0.2647
   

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
   


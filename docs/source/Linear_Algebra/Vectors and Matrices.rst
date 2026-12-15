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
      0.4505    0.8404    0.8540    0.5168    0.1645    0.4280    0.0402
   
   C = 
      0.3111
      0.1696
      0.4055
      0.5952
      0.2324
   
   M = 
      0.9686    0.4615    0.7472    0.5197    0.9593    0.1682    0.4048
      0.5172    0.5337    0.5583    0.4076    0.8892    0.6049    0.8163
      0.0361    0.0259    0.0504    0.9688    0.8651    0.6014    0.9348
      0.2380    0.3923    0.6544    0.6172    0.5929    0.5693    0.6024
      0.1073    0.5278    0.0998    0.1552    0.5642    0.2339    0.7332
      0.4096    0.4721    0.9126    0.9145    0.2639    0.9194    0.4469
      0.4567    0.9370    0.4496    0.8556    0.0032    0.9051    0.1118
      0.5485    0.4847    0.4582    0.4823    0.5372    0.8735    0.8884
   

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
      0.0918    0.6691    0.7693    0.9117
   
   R2 = 
      0.2558    0.5493    0.8066    0.9746    0.1082
   
   R3 = 
      0.0918    0.6691    0.7693    0.9117    0.2558    0.5493    0.8066    0.9746    0.1082
   
   C1 = 
      0.3814
      0.1083
      0.8919
      0.4170
      0.5842
      0.2200
      0.9989
      0.7756
      0.4436
      0.8668
   
   C2 = 
      0.8885
      0.0230
      0.5223
      0.0073
      0.6724
      0.2908
      0.3842
      0.5793
      0.6963
      0.6639
   
   M = 
      0.3814    0.8885
      0.1083    0.0230
      0.8919    0.5223
      0.4170    0.0073
      0.5842    0.6724
      0.2200    0.2908
      0.9989    0.3842
      0.7756    0.5793
      0.4436    0.6963
      0.8668    0.6639
   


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
      0.0766    0.9823    0.7990    0.6281
   
   R2 = 
      0.7421    0.2224    0.0184    0.7396
   
   M = 
      0.0766    0.9823    0.7990    0.6281
      0.7421    0.2224    0.0184    0.7396
   
   C1 = 
      0.3236
      0.0269
      0.0327
      0.4724
      0.2597
      0.7346
      0.3350
      0.6442
      0.4351
      0.9809
   
   C2 = 
      0.5114
      0.2834
   
   C3 = 
      0.3236
      0.0269
      0.0327
      0.4724
      0.2597
      0.7346
      0.3350
      0.6442
      0.4351
      0.9809
      0.5114
      0.2834
   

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
   


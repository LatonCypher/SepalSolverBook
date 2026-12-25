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
      0.9536    0.8458    0.1683    0.6638    0.5316    0.6678    0.7307
   
   C = 
      0.4180
      0.8385
      0.3385
      0.7708
      0.4027
   
   M = 
      0.1442    0.6686    0.8496    0.0084    0.4026    0.3337    0.3676
      0.8993    0.6744    0.7139    0.0994    0.0851    0.4328    0.8375
      0.9146    0.5885    0.5552    0.4135    0.8745    0.6388    0.3053
      0.2889    0.1754    0.5883    0.8832    0.8643    0.5257    0.3735
      0.1350    0.5854    0.4123    0.1622    0.1105    0.5255    0.9100
      0.7924    0.7471    0.9543    0.5459    0.9014    0.5664    0.8092
      0.1568    0.9443    0.7262    0.1174    0.9275    0.6939    0.6660
      0.8705    0.6029    0.3826    0.3416    0.3174    0.0022    0.5690
   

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
      0.2409    0.0409    0.1742    0.3118
   
   R2 = 
      0.2877    0.3550    0.7828    0.4429    0.7323
   
   R3 = 
      0.2409    0.0409    0.1742    0.3118    0.2877    0.3550    0.7828    0.4429    0.7323
   
   C1 = 
      0.2592
      0.0310
      0.6774
      0.3211
      0.2871
      0.5527
      0.4171
      0.9901
      0.6729
      0.1506
   
   C2 = 
      0.6557
      0.0079
      0.9905
      0.1436
      0.8413
      0.5099
      0.1447
      0.6537
      0.9399
      0.9297
   
   M = 
      0.2592    0.6557
      0.0310    0.0079
      0.6774    0.9905
      0.3211    0.1436
      0.2871    0.8413
      0.5527    0.5099
      0.4171    0.1447
      0.9901    0.6537
      0.6729    0.9399
      0.1506    0.9297
   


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
      0.5066    0.1646    0.8121    0.1347
   
   R2 = 
      0.8010    0.2617    0.1836    0.9872
   
   M = 
      0.5066    0.1646    0.8121    0.1347
      0.8010    0.2617    0.1836    0.9872
   
   C1 = 
      0.0552
      0.5897
      0.8752
      0.6318
      0.9232
      0.2588
      0.6005
      0.5994
      0.0085
      0.3910
   
   C2 = 
      0.3344
      0.9160
   
   C3 = 
      0.0552
      0.5897
      0.8752
      0.6318
      0.9232
      0.2588
      0.6005
      0.5994
      0.0085
      0.3910
      0.3344
      0.9160
   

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
   


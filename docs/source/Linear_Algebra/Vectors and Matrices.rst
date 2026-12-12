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
      0.4396    0.3660    0.2067    0.8818    0.1503    0.8815    0.9422
   
   C = 
      0.7502
      0.3164
      0.6152
      0.2805
      0.6327
   
   M = 
      0.4937    0.5180    0.5114    0.6608    0.6931    0.6124    0.4776
      0.5349    0.2460    0.9838    0.1230    0.3257    0.5021    0.2542
      0.7223    0.1470    0.8097    0.2744    0.8811    0.9629    0.7831
      0.1368    0.9514    0.0673    0.0383    0.0770    0.8062    0.9910
      0.6196    0.0116    0.2400    0.7890    0.7107    0.5585    0.3668
      0.0031    0.0869    0.7313    0.3699    0.0432    0.4070    0.9529
      0.8153    0.5195    0.5628    0.3552    0.9647    0.4663    0.0861
      0.9652    0.3360    0.4949    0.6488    0.2123    0.6346    0.3855
   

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
   RowVec R3 = Hcart(R1, R2);
   Console.WriteLine($"R3 = {R3}");

   ColVec C1 = Rand(10);
   Console.WriteLine($"C1 = {C1}");
   ColVec C2 = Rand(10);
   Console.WriteLine($"C2 = {C2}");

   // Horizontal concatenation
   Matrix M = Hcart(C1, C2);
   Console.WriteLine($"M = {M}");




Ouput


.. terminal::

   R1 = 
      0.9011    0.1672    0.2996    0.2484
   
   R2 = 
      0.3222    0.1843    0.8726    0.7488    0.6281
   
   R3 = 
      0.9011    0.1672    0.2996    0.2484    0.3222    0.1843    0.8726    0.7488    0.6281
   
   C1 = 
      0.4009
      0.0052
      0.7832
      0.6082
      0.7576
      0.1102
      0.7084
      0.1480
      0.1654
      0.6042
   
   C2 = 
      0.6763
      0.0069
      0.3207
      0.4950
      0.0889
      0.2325
      0.0087
      0.9709
      0.9290
      0.1863
   
   M = 
      0.4009    0.6763
      0.0052    0.0069
      0.7832    0.3207
      0.6082    0.4950
      0.7576    0.0889
      0.1102    0.2325
      0.7084    0.0087
      0.1480    0.9709
      0.1654    0.9290
      0.6042    0.1863
   


Vertical Concatenation
----------------------

.. code-block:: csharp

   RowVec R1 = Rand(4);
   Console.WriteLine($"R1 = {R1}");
   RowVec R2 = Rand(4);
   Console.WriteLine($"R2 = {R2}");

   // Vertical concatenation
   Matrix M = Vcart(R1, R2);
   Console.WriteLine($"M = {M}");

   ColVec C1 = Rand(10);
   Console.WriteLine($"C1 = {C1}");
   ColVec C2 = Rand(2);
   Console.WriteLine($"C2 = {C2}");

   // Vertical concatenation
   ColVec C3 = Vcart(C1, C2);
   Console.WriteLine($"C3 = {C3}");




Ouput


.. terminal::

   R1 = 
      0.7162    0.8851    0.4431    0.8074
   
   R2 = 
      0.3533    0.5670    0.7834    0.3127
   
   M = 
      0.7162    0.8851    0.4431    0.8074
      0.3533    0.5670    0.7834    0.3127
   
   C1 = 
      0.6971
      0.1789
      0.4581
      0.3169
      0.1281
      0.3222
      0.5590
      0.3766
      0.3903
      0.0324
   
   C2 = 
      0.1995
      0.2969
   
   C3 = 
      0.6971
      0.1789
      0.4581
      0.3169
      0.1281
      0.3222
      0.5590
      0.3766
      0.3903
      0.0324
      0.1995
      0.2969
   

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
   


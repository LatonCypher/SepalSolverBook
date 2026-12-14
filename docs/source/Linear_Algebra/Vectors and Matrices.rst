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
      0.2013    0.9195    0.4694    0.4771    0.5315    0.8422    0.4528
   
   C = 
      0.0670
      0.2896
      0.7974
      0.8578
      0.0659
   
   M = 
      0.0611    0.6764    0.6633    0.1077    0.6525    0.3737    0.9565
      0.8473    0.7499    0.9795    0.1137    0.1629    0.9419    0.0296
      0.7000    0.4205    0.9549    0.7786    0.9484    0.4460    0.6197
      0.2960    0.0943    0.1551    0.6581    0.3689    0.7206    0.6302
      0.0612    0.8293    0.1342    0.9105    0.9334    0.1103    0.0006
      0.9523    0.0632    0.7568    0.2931    0.3709    0.9394    0.9313
      0.6798    0.1712    0.9929    0.3398    0.9699    0.5618    0.9255
      0.1170    0.7253    0.9314    0.5821    0.0213    0.6678    0.5162
   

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
      0.0691    0.0326    0.8032    0.1660
   
   R2 = 
      0.0234    0.7200    0.9862    0.2056    0.4139
   
   R3 = 
      0.0691    0.0326    0.8032    0.1660    0.0234    0.7200    0.9862    0.2056    0.4139
   
   C1 = 
      0.2594
      0.1011
      0.5692
      0.6680
      0.7449
      0.6526
      0.1555
      0.8714
      0.9249
      0.8429
   
   C2 = 
      0.9826
      0.9531
      0.1118
      0.2794
      0.0009
      0.2851
      0.3949
      0.9897
      0.0940
      0.6782
   
   M = 
      0.2594    0.9826
      0.1011    0.9531
      0.5692    0.1118
      0.6680    0.2794
      0.7449    0.0009
      0.6526    0.2851
      0.1555    0.3949
      0.8714    0.9897
      0.9249    0.0940
      0.8429    0.6782
   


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
      0.8424    0.9631    0.0620    0.0942
   
   R2 = 
      0.9167    0.9125    0.7174    0.0111
   
   M = 
      0.8424    0.9631    0.0620    0.0942
      0.9167    0.9125    0.7174    0.0111
   
   C1 = 
      0.8199
      0.4975
      0.6508
      0.0766
      0.3149
      0.7944
      0.4028
      0.4559
      0.2201
      0.8560
   
   C2 = 
      0.3037
      0.8815
   
   C3 = 
      0.8199
      0.4975
      0.6508
      0.0766
      0.3149
      0.7944
      0.4028
      0.4559
      0.2201
      0.8560
      0.3037
      0.8815
   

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
   


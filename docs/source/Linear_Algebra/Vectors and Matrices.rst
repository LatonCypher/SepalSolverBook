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
      0.2304    0.6114    0.8918    0.0980    0.4392    0.1374    0.7739
   
   C = 
      0.5317
      0.4076
      0.9809
      0.1389
      0.8554
   
   M = 
      0.7826    0.5878    0.5859    0.2949    0.6189    0.3406    0.5914
      0.4663    0.1378    0.0375    0.0085    0.5988    0.6184    0.4585
      0.2705    0.6569    0.4223    0.6490    0.3147    0.9274    0.7831
      0.8666    0.0525    0.5046    0.2267    0.1831    0.1035    0.8121
      0.7727    0.5627    0.3236    0.2930    0.5405    0.4255    0.6730
      0.8920    0.4366    0.4776    0.9997    0.7316    0.8668    0.5632
      0.1326    0.1023    0.7969    0.2361    0.8832    0.2028    0.1261
      0.4269    0.2165    0.2557    0.7120    0.0502    0.0820    0.7958
   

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
      0.2560    0.7900    0.7047    0.1278
   
   R2 = 
      0.2858    0.7979    0.9418    0.4281    0.4737
   
   R3 = 
      0.2560    0.7900    0.7047    0.1278    0.2858    0.7979    0.9418    0.4281    0.4737
   
   C1 = 
      0.0251
      0.6434
      0.8666
      0.7924
      0.1900
      0.7728
      0.6419
      0.4097
      0.9806
      0.8605
   
   C2 = 
      0.0595
      0.4504
      0.8870
      0.7833
      0.8848
      0.7603
      0.5783
      0.0675
      0.1121
      0.6667
   
   M = 
      0.0251    0.0595
      0.6434    0.4504
      0.8666    0.8870
      0.7924    0.7833
      0.1900    0.8848
      0.7728    0.7603
      0.6419    0.5783
      0.4097    0.0675
      0.9806    0.1121
      0.8605    0.6667
   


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
      0.0209    0.8699    0.1355    0.8924
   
   R2 = 
      0.9348    0.8364    0.1732    0.8902
   
   M = 
      0.0209    0.8699    0.1355    0.8924
      0.9348    0.8364    0.1732    0.8902
   
   C1 = 
      0.2614
      0.1749
      0.6984
      0.5837
      0.0260
      0.6506
      0.3494
      0.4650
      0.8558
      0.5679
   
   C2 = 
      0.0313
      0.0071
   
   C3 = 
      0.2614
      0.1749
      0.6984
      0.5837
      0.0260
      0.6506
      0.3494
      0.4650
      0.8558
      0.5679
      0.0313
      0.0071
   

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
   


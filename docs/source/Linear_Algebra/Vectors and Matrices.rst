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
      0.1224    0.2880    0.8147    0.5327    0.6304    0.7701    0.5014
   
   C = 
      0.4567
      0.5026
      0.5050
      0.4684
      0.5812
   
   M = 
      0.5600    0.4595    0.6170    0.4122    0.7598    0.2494    0.4553
      0.3871    0.2902    0.9368    0.8622    0.4047    0.9460    0.2940
      0.3703    0.2805    0.4461    0.4385    0.4473    0.4179    0.6823
      0.4324    0.2080    0.8855    0.2333    0.5766    0.9666    0.1788
      0.0837    0.4323    0.0257    0.5715    0.5634    0.2065    0.6702
      0.7709    0.6147    0.8261    0.4195    0.4109    0.2709    0.4812
      0.9506    0.8935    0.4035    0.5753    0.7643    0.8444    0.6861
      0.1983    0.5624    0.4185    0.8560    0.4427    0.3745    0.3825
   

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
      0.4084    0.4633    0.1330    0.2402
   
   R2 = 
      0.3121    0.8991    0.6972    0.3722    0.8020
   
   R3 = 
      0.4084    0.4633    0.1330    0.2402    0.3121    0.8991    0.6972    0.3722    0.8020
   
   C1 = 
      0.2448
      0.5266
      0.3478
      0.9726
      0.9135
      0.5799
      0.8742
      0.7520
      0.6945
      0.5220
   
   C2 = 
      0.3744
      0.9706
      0.9249
      0.3789
      0.9417
      0.6902
      0.5111
      0.1621
      0.9797
      0.5607
   
   M = 
      0.2448    0.3744
      0.5266    0.9706
      0.3478    0.9249
      0.9726    0.3789
      0.9135    0.9417
      0.5799    0.6902
      0.8742    0.5111
      0.7520    0.1621
      0.6945    0.9797
      0.5220    0.5607
   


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
      0.5633    0.7650    0.9076    0.8444
   
   R2 = 
      0.8470    0.7249    0.3494    0.5263
   
   M = 
      0.5633    0.7650    0.9076    0.8444
      0.8470    0.7249    0.3494    0.5263
   
   C1 = 
      0.2410
      0.4756
      0.4507
      0.4683
      0.7713
      0.6048
      0.3489
      0.5065
      0.6716
      0.2626
   
   C2 = 
      0.9106
      0.2712
   
   C3 = 
      0.2410
      0.4756
      0.4507
      0.4683
      0.7713
      0.6048
      0.3489
      0.5065
      0.6716
      0.2626
      0.9106
      0.2712
   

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
   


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
      0.1891    0.1303    0.1626    0.2207    0.5824    0.4865    0.9280
   
   C = 
      0.6583
      0.3454
      0.3758
      0.8144
      0.9915
   
   M = 
      0.1007    0.2672    0.0344    0.1272    0.6622    0.1639    0.9602
      0.8150    0.4418    0.2522    0.8287    0.2078    0.0276    0.3647
      0.3456    0.3030    0.3516    0.5796    0.4803    0.9293    0.5145
      0.4759    0.0057    0.1741    0.4731    0.0916    0.7061    0.5532
      0.2884    0.7092    0.5764    0.7033    0.9006    0.9814    0.6366
      0.0281    0.7463    0.9648    0.1509    0.8915    0.4208    0.5181
      0.5053    0.0944    0.9191    0.1274    0.2163    0.3485    0.8842
      0.1454    0.7489    0.1183    0.9538    0.8205    0.8079    0.9077
   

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
      0.0982    0.6373    0.1566    0.3891
   
   R2 = 
      0.2426    0.7294    0.5497    0.1812    0.3303
   
   R3 = 
      0.0982    0.6373    0.1566    0.3891    0.2426    0.7294    0.5497    0.1812    0.3303
   
   C1 = 
      0.2468
      0.1698
      0.2161
      0.6597
      0.7099
      0.2360
      0.6474
      0.5883
      0.8324
      0.3992
   
   C2 = 
      0.6611
      0.3612
      0.6560
      0.7859
      0.8324
      0.0642
      0.8821
      0.2470
      0.5690
      0.2905
   
   M = 
      0.2468    0.6611
      0.1698    0.3612
      0.2161    0.6560
      0.6597    0.7859
      0.7099    0.8324
      0.2360    0.0642
      0.6474    0.8821
      0.5883    0.2470
      0.8324    0.5690
      0.3992    0.2905
   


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
      0.1098    0.1597    0.0396    0.3681
   
   R2 = 
      0.2150    0.6521    0.2181    0.8597
   
   M = 
      0.1098    0.1597    0.0396    0.3681
      0.2150    0.6521    0.2181    0.8597
   
   C1 = 
      0.6969
      0.5201
      0.7136
      0.6287
      0.0729
      0.7740
      0.0054
      0.7400
      0.0443
      0.0578
   
   C2 = 
      0.1665
      0.8216
   
   C3 = 
      0.6969
      0.5201
      0.7136
      0.6287
      0.0729
      0.7740
      0.0054
      0.7400
      0.0443
      0.0578
      0.1665
      0.8216
   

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
   


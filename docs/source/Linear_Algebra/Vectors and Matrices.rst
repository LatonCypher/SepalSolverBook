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
      0.1534    0.9976    0.5360    0.2458    0.5955    0.8587    0.2155
   
   C = 
      0.7241
      0.9504
      0.3991
      0.9779
      0.1481
   
   M = 
      0.7008    0.6519    0.9713    0.9008    0.2491    0.7996    0.6604
      0.7011    0.7558    0.2998    0.5389    0.0602    0.0885    0.7201
      0.5647    0.1939    0.0417    0.6968    0.8316    0.5313    0.1950
      0.1942    0.0042    0.3398    0.7845    0.5397    0.0576    0.4265
      0.7745    0.2811    0.8540    0.4398    0.0018    0.8097    0.4544
      0.1245    0.9517    0.4619    0.0876    0.8317    0.9192    0.9937
      0.9268    0.4959    0.4340    0.6732    0.6656    0.7256    0.6142
      0.4315    0.6697    0.3571    0.8501    0.6862    0.2194    0.9692
   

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
      0.2989    0.3612    0.8416    0.3596
   
   R2 = 
      0.9307    0.8671    0.9956    0.4923    0.4858
   
   R3 = 
      0.2989    0.3612    0.8416    0.3596    0.9307    0.8671    0.9956    0.4923    0.4858
   
   C1 = 
      0.0596
      0.4266
      0.7102
      0.1779
      0.6993
      0.5610
      0.1456
      0.0045
      0.4846
      0.1460
   
   C2 = 
      0.0267
      0.9741
      0.0993
      0.7631
      0.8409
      0.3965
      0.7993
      0.2490
      0.8055
      0.8880
   
   M = 
      0.0596    0.0267
      0.4266    0.9741
      0.7102    0.0993
      0.1779    0.7631
      0.6993    0.8409
      0.5610    0.3965
      0.1456    0.7993
      0.0045    0.2490
      0.4846    0.8055
      0.1460    0.8880
   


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
      0.4460    0.6002    0.3290    0.4763
   
   R2 = 
      0.0260    0.2381    0.8822    0.6716
   
   M = 
      0.4460    0.6002    0.3290    0.4763
      0.0260    0.2381    0.8822    0.6716
   
   C1 = 
      0.0496
      0.6802
      0.8106
      0.9028
      0.6859
      0.1939
      0.0542
      0.7543
      0.3877
      0.1735
   
   C2 = 
      0.1363
      0.3444
   
   C3 = 
      0.0496
      0.6802
      0.8106
      0.9028
      0.6859
      0.1939
      0.0542
      0.7543
      0.3877
      0.1735
      0.1363
      0.3444
   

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
   


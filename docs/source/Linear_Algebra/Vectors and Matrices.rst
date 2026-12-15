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
      0.1003    0.0798    0.6194    0.1634    0.7941    0.5334    0.5586
   
   C = 
      0.2740
      0.7628
      0.0041
      0.6047
      0.6069
   
   M = 
      0.4737    0.4459    0.5295    0.4434    0.1495    0.3959    0.9151
      0.2320    0.8651    0.7049    0.6949    0.1791    0.4626    0.3306
      0.9571    0.5044    0.9515    0.3824    0.8090    0.0578    0.7735
      0.7507    0.8958    0.6264    0.9383    0.1895    0.9352    0.8707
      0.1107    0.6279    0.6127    0.8424    0.1759    0.2141    0.3176
      0.6057    0.5428    0.4991    0.6933    0.6626    0.4368    0.1490
      0.2059    0.4227    0.3955    0.8128    0.9648    0.6970    0.5662
      0.9236    0.9551    0.4674    0.7039    0.7781    0.1774    0.2404
   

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
      0.7244    0.4847    0.3673    0.7667
   
   R2 = 
      0.2552    0.7824    0.9004    0.4285    0.7917
   
   R3 = 
      0.7244    0.4847    0.3673    0.7667    0.2552    0.7824    0.9004    0.4285    0.7917
   
   C1 = 
      0.3607
      0.8509
      0.9456
      0.1318
      0.1187
      0.9377
      0.6842
      0.4919
      0.1195
      0.4933
   
   C2 = 
      0.9998
      0.1177
      0.0201
      0.6334
      0.1753
      0.3476
      0.3423
      0.6641
      0.1384
      0.6519
   
   M = 
      0.3607    0.9998
      0.8509    0.1177
      0.9456    0.0201
      0.1318    0.6334
      0.1187    0.1753
      0.9377    0.3476
      0.6842    0.3423
      0.4919    0.6641
      0.1195    0.1384
      0.4933    0.6519
   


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
      0.1066    0.5526    0.4155    0.3597
   
   R2 = 
      0.5157    0.7435    0.9707    0.3538
   
   M = 
      0.1066    0.5526    0.4155    0.3597
      0.5157    0.7435    0.9707    0.3538
   
   C1 = 
      0.7427
      0.4915
      0.2770
      0.0763
      0.3604
      0.4969
      0.7045
      0.8805
      0.1388
      0.9136
   
   C2 = 
      0.9021
      0.1097
   
   C3 = 
      0.7427
      0.4915
      0.2770
      0.0763
      0.3604
      0.4969
      0.7045
      0.8805
      0.1388
      0.9136
      0.9021
      0.1097
   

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
   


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
      0.0085    0.3401    0.8342    0.2127    0.1399    0.9842    0.8413
   
   C = 
      0.1717
      0.0131
      0.7452
      0.8625
      0.4260
   
   M = 
      0.4910    0.4167    0.9386    0.4207    0.9549    0.7831    0.9981
      0.8390    0.9033    0.4611    0.6205    0.1764    0.3822    0.7924
      0.0132    0.3980    0.9652    0.3518    0.9428    0.8091    0.1508
      0.3731    0.3940    0.9067    0.5973    0.8542    0.5409    0.6211
      0.4445    0.5919    0.5141    0.4858    0.1231    0.4148    0.4378
      0.3026    0.4957    0.3364    0.1943    0.7410    0.1033    0.1191
      0.4932    0.8227    0.2876    0.2732    0.1396    0.6506    0.9158
      0.6875    0.1172    0.5482    0.5156    0.2440    0.3656    0.6588
   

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
      0.1303    0.3779    0.2437    0.7748
   
   R2 = 
      0.2348    0.5480    0.9292    0.0749    0.7984
   
   R3 = 
      0.1303    0.3779    0.2437    0.7748    0.2348    0.5480    0.9292    0.0749    0.7984
   
   C1 = 
      0.3975
      0.2618
      0.5190
      0.4808
      0.6830
      0.0528
      0.3199
      0.8906
      0.4644
      0.4537
   
   C2 = 
      0.5619
      0.4509
      0.7011
      0.4872
      0.7111
      0.0221
      0.9915
      0.2747
      0.0535
      0.5064
   
   M = 
      0.3975    0.5619
      0.2618    0.4509
      0.5190    0.7011
      0.4808    0.4872
      0.6830    0.7111
      0.0528    0.0221
      0.3199    0.9915
      0.8906    0.2747
      0.4644    0.0535
      0.4537    0.5064
   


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
      0.6854    0.0920    0.1539    0.6150
   
   R2 = 
      0.5531    0.7800    0.3745    0.3139
   
   M = 
      0.6854    0.0920    0.1539    0.6150
      0.5531    0.7800    0.3745    0.3139
   
   C1 = 
      0.6952
      0.1964
      0.8678
      0.2385
      0.9169
      0.1267
      0.9429
      0.5217
      0.4866
      0.9602
   
   C2 = 
      0.6761
      0.8731
   
   C3 = 
      0.6952
      0.1964
      0.8678
      0.2385
      0.9169
      0.1267
      0.9429
      0.5217
      0.4866
      0.9602
      0.6761
      0.8731
   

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
   


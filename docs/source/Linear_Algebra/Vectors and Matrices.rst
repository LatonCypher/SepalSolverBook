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
      0.7643    0.6027    0.1514    0.9268    0.1114    0.7294    0.7182
   
   C = 
      0.6498
      0.2660
      0.7113
      0.9379
      0.9773
   
   M = 
      0.2402    0.2867    0.1653    0.6594    0.4319    0.3537    0.1340
      0.6066    0.7299    0.3637    0.3654    0.3030    0.9737    0.3068
      0.5463    0.8983    0.1999    0.4320    0.8545    0.6156    0.4985
      0.4881    0.2024    0.8675    0.4385    0.3030    0.4048    0.9340
      0.6378    0.3312    0.5704    0.8083    0.2890    0.5377    0.9601
      0.7260    0.6934    0.7103    0.9420    0.5205    0.1733    0.4029
      0.2751    0.9112    0.6048    0.9091    0.1620    0.9225    0.2641
      0.5448    0.9330    0.8736    0.0311    0.8180    0.5790    0.6523
   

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
      0.1706    0.5102    0.6973    0.0249
   
   R2 = 
      0.8537    0.0483    0.6509    0.3207    0.2439
   
   R3 = 
      0.1706    0.5102    0.6973    0.0249    0.8537    0.0483    0.6509    0.3207    0.2439
   
   C1 = 
      0.8478
      0.4799
      0.0290
      0.4301
      0.7711
      0.8139
      0.1516
      0.9233
      0.5560
      0.2118
   
   C2 = 
      0.2274
      0.6911
      0.3359
      0.8316
      0.1989
      0.4978
      0.8367
      0.1817
      0.4858
      0.6526
   
   M = 
      0.8478    0.2274
      0.4799    0.6911
      0.0290    0.3359
      0.4301    0.8316
      0.7711    0.1989
      0.8139    0.4978
      0.1516    0.8367
      0.9233    0.1817
      0.5560    0.4858
      0.2118    0.6526
   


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
      0.1460    0.3207    0.7579    0.2858
   
   R2 = 
      0.7490    0.1982    0.1415    0.1021
   
   M = 
      0.1460    0.3207    0.7579    0.2858
      0.7490    0.1982    0.1415    0.1021
   
   C1 = 
      0.9027
      0.1150
      0.4738
      0.9446
      0.8796
      0.6288
      0.3843
      0.1846
      0.6784
      0.3090
   
   C2 = 
      0.8763
      0.1077
   
   C3 = 
      0.9027
      0.1150
      0.4738
      0.9446
      0.8796
      0.6288
      0.3843
      0.1846
      0.6784
      0.3090
      0.8763
      0.1077
   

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
   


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
      0.4579    0.7499    0.3037    0.2166    0.2652    0.7336    0.1379
   
   C = 
      0.3667
      0.0081
      0.8310
      0.8943
      0.9684
   
   M = 
      0.3292    0.4922    0.0942    0.8212    0.2848    0.0187    0.9632
      0.9877    0.7589    0.6646    0.7806    0.0273    0.4581    0.3934
      0.8424    0.0507    0.5311    0.1557    0.4143    0.8836    0.9078
      0.3106    0.7087    0.8014    0.1430    0.0115    0.5113    0.2687
      0.8978    0.3309    0.4505    0.6090    0.7677    0.8542    0.3250
      0.8661    0.1292    0.8873    0.7512    0.3515    0.5548    0.8104
      0.2558    0.8232    0.0294    0.4777    0.0333    0.6063    0.9945
      0.5346    0.3007    0.7057    0.2086    0.9081    0.4014    0.7055
   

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
      0.5183    0.9280    0.3559    0.4117
   
   R2 = 
      0.3135    0.1274    0.5226    0.8076    0.8563
   
   R3 = 
      0.5183    0.9280    0.3559    0.4117    0.3135    0.1274    0.5226    0.8076    0.8563
   
   C1 = 
      0.8528
      0.4445
      0.7087
      0.8999
      0.1640
      0.8467
      0.1311
      0.4702
      0.2030
      0.3199
   
   C2 = 
      0.1337
      0.3329
      0.4897
      0.3686
      0.1735
      0.9799
      0.4632
      0.5955
      0.7395
      0.5638
   
   M = 
      0.8528    0.1337
      0.4445    0.3329
      0.7087    0.4897
      0.8999    0.3686
      0.1640    0.1735
      0.8467    0.9799
      0.1311    0.4632
      0.4702    0.5955
      0.2030    0.7395
      0.3199    0.5638
   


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
      0.9808    0.3326    0.0747    0.0320
   
   R2 = 
      0.6855    0.6394    0.4408    0.3735
   
   M = 
      0.9808    0.3326    0.0747    0.0320
      0.6855    0.6394    0.4408    0.3735
   
   C1 = 
      0.3957
      0.1765
      0.8545
      0.5865
      0.8436
      0.0306
      0.9032
      0.0795
      0.4194
      0.1240
   
   C2 = 
      0.9019
      0.9716
   
   C3 = 
      0.3957
      0.1765
      0.8545
      0.5865
      0.8436
      0.0306
      0.9032
      0.0795
      0.4194
      0.1240
      0.9019
      0.9716
   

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
   


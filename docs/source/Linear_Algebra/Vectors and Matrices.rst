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
      0.3513    0.9009    0.8497    0.1217    0.2492    0.9924    0.6844
   
   C = 
      0.5038
      0.7448
      0.4985
      0.8787
      0.4742
   
   M = 
      0.8106    0.8317    0.0492    0.6618    0.4254    0.0247    0.2300
      0.3631    0.3847    0.1839    0.8006    0.5243    0.7893    0.6114
      0.7075    0.5753    0.0631    0.6960    0.0227    0.2392    0.4898
      0.9579    0.3286    0.6300    0.0304    0.7796    0.6743    0.7340
      0.8859    0.3287    0.6804    0.9120    0.3442    0.6688    0.4743
      0.1858    0.7237    0.2717    0.2030    0.0878    0.5329    0.5765
      0.1588    0.0121    0.7252    0.6717    0.9366    0.3579    0.9014
      0.9388    0.2226    0.6379    0.8448    0.3789    0.4237    0.9174
   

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
      0.9864    0.0633    0.7604    0.0053
   
   R2 = 
      0.4414    0.9527    0.5010    0.4374    0.3517
   
   R3 = 
      0.9864    0.0633    0.7604    0.0053    0.4414    0.9527    0.5010    0.4374    0.3517
   
   C1 = 
      0.8555
      0.3132
      0.2663
      0.8440
      0.6421
      0.6633
      0.0789
      0.7297
      0.9027
      0.0036
   
   C2 = 
      0.2853
      0.7449
      0.2180
      0.1694
      0.4150
      0.3258
      0.4121
      0.1832
      0.9569
      0.9752
   
   M = 
      0.8555    0.2853
      0.3132    0.7449
      0.2663    0.2180
      0.8440    0.1694
      0.6421    0.4150
      0.6633    0.3258
      0.0789    0.4121
      0.7297    0.1832
      0.9027    0.9569
      0.0036    0.9752
   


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
      0.8048    0.8052    0.6291    0.5621
   
   R2 = 
      0.0874    0.4527    0.7673    0.8529
   
   M = 
      0.8048    0.8052    0.6291    0.5621
      0.0874    0.4527    0.7673    0.8529
   
   C1 = 
      0.0308
      0.2767
      0.0565
      0.8385
      0.2178
      0.2286
      0.1430
      0.2893
      0.4528
      0.1168
   
   C2 = 
      0.1423
      0.4530
   
   C3 = 
      0.0308
      0.2767
      0.0565
      0.8385
      0.2178
      0.2286
      0.1430
      0.2893
      0.4528
      0.1168
      0.1423
      0.4530
   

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
   


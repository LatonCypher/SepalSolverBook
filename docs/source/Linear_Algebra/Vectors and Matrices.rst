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
      0.7806    0.6263    0.2746    0.5688    0.5315    0.0759    0.3596
   
   C = 
      0.3296
      0.3126
      0.2760
      0.9089
      0.6519
   
   M = 
      0.1308    0.6368    0.4886    0.0732    0.8019    0.5841    0.2620
      0.2511    0.6297    0.9487    0.5786    0.0442    0.7994    0.6543
      0.0763    0.4032    0.2217    0.0316    0.8817    0.6009    0.6480
      0.9213    0.9623    0.4087    0.5656    0.8773    0.2744    0.8666
      0.0641    0.8540    0.0191    0.7865    0.6178    0.0561    0.6826
      0.2923    0.2812    0.0848    0.8461    0.9660    0.4542    0.5768
      0.3453    0.7940    0.8902    0.1086    0.0893    0.8262    0.7806
      0.3901    0.1838    0.9444    0.7824    0.1081    0.6768    0.1898
   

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
      0.2475    0.9044    0.4271    0.1151
   
   R2 = 
      0.2730    0.2359    0.2828    0.1805    0.6658
   
   R3 = 
      0.2475    0.9044    0.4271    0.1151    0.2730    0.2359    0.2828    0.1805    0.6658
   
   C1 = 
      0.5756
      0.5520
      0.4903
      0.8698
      0.4996
      0.4254
      0.9752
      0.8763
      0.6346
      0.7538
   
   C2 = 
      0.1945
      0.1654
      0.4508
      0.2063
      0.0050
      0.0830
      0.5980
      0.0773
      0.4267
      0.5820
   
   M = 
      0.5756    0.1945
      0.5520    0.1654
      0.4903    0.4508
      0.8698    0.2063
      0.4996    0.0050
      0.4254    0.0830
      0.9752    0.5980
      0.8763    0.0773
      0.6346    0.4267
      0.7538    0.5820
   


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
      0.5749    0.3380    0.9996    0.8782
   
   R2 = 
      0.2474    0.2660    0.0480    0.4218
   
   M = 
      0.5749    0.3380    0.9996    0.8782
      0.2474    0.2660    0.0480    0.4218
   
   C1 = 
      0.3339
      0.4150
      0.8732
      0.0220
      0.7177
      0.8973
      0.8387
      0.2856
      0.4429
      0.2146
   
   C2 = 
      0.6146
      0.0745
   
   C3 = 
      0.3339
      0.4150
      0.8732
      0.0220
      0.7177
      0.8973
      0.8387
      0.2856
      0.4429
      0.2146
      0.6146
      0.0745
   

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
   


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
      0.0912    0.8222    0.6132    0.2888    0.8982    0.0531    0.5414
   
   C = 
      0.6815
      0.9295
      0.3091
      0.7656
      0.9182
   
   M = 
      0.5463    0.3444    0.5982    0.4099    0.2642    0.5859    0.6091
      0.2714    0.1946    0.7060    0.5364    0.7781    0.8829    0.8361
      0.4562    0.4573    0.7072    0.0427    0.1915    0.5812    0.4476
      0.6454    0.9330    0.9435    0.5607    0.8465    0.5877    0.2118
      0.8456    0.2783    0.6085    0.3528    0.0518    0.3956    0.0850
      0.8464    0.6844    0.5410    0.7805    0.9532    0.3661    0.0398
      0.4978    0.3626    0.0235    0.9759    0.8014    0.7462    0.0529
      0.4548    0.0046    0.8968    0.8622    0.6957    0.2094    0.1881
   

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
      0.1682    0.4101    0.6522    0.3941
   
   R2 = 
      0.8766    0.5606    0.0992    0.2183    0.4995
   
   R3 = 
      0.1682    0.4101    0.6522    0.3941    0.8766    0.5606    0.0992    0.2183    0.4995
   
   C1 = 
      0.8172
      0.9992
      0.1459
      0.0273
      0.5374
      0.2257
      0.0159
      0.9009
      0.5959
      0.0303
   
   C2 = 
      0.0703
      0.1160
      0.8876
      0.4549
      0.0532
      0.4952
      0.7498
      0.1473
      0.7687
      0.2024
   
   M = 
      0.8172    0.0703
      0.9992    0.1160
      0.1459    0.8876
      0.0273    0.4549
      0.5374    0.0532
      0.2257    0.4952
      0.0159    0.7498
      0.9009    0.1473
      0.5959    0.7687
      0.0303    0.2024
   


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
      0.2584    0.7376    0.2958    0.0661
   
   R2 = 
      0.3375    0.0495    0.5136    0.1038
   
   M = 
      0.2584    0.7376    0.2958    0.0661
      0.3375    0.0495    0.5136    0.1038
   
   C1 = 
      0.3954
      0.7869
      0.3590
      0.9113
      0.6174
      0.3067
      0.9799
      0.2751
      0.0155
      0.8883
   
   C2 = 
      0.7341
      0.4142
   
   C3 = 
      0.3954
      0.7869
      0.3590
      0.9113
      0.6174
      0.3067
      0.9799
      0.2751
      0.0155
      0.8883
      0.7341
      0.4142
   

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
   


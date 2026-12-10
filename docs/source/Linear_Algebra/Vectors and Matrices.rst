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
      0.0271    0.9251    0.3004    0.7962    0.7699    0.7663    0.8261
   
   C = 
      0.5381
      0.0952
      0.9115
      0.9837
      0.5394
   
   M = 
      0.3478    0.6546    0.9013    0.8266    0.6825    0.6313    0.6462
      0.1945    0.7669    0.8763    0.3087    0.4489    0.0536    0.3075
      0.5929    0.9509    0.0158    0.0741    0.8424    0.9738    0.1464
      0.5017    0.1991    0.5334    0.7747    0.8696    0.1859    0.8812
      0.8374    0.9187    0.3650    0.2284    0.5772    0.4069    0.6162
      0.3372    0.9389    0.2075    0.3090    0.5103    0.1744    0.0130
      0.7024    0.6551    0.0627    0.4273    0.9974    0.3564    0.8168
      0.1336    0.0450    0.6221    0.9677    0.6489    0.4362    0.9867
   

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
      0.3237    0.8465    0.4146    0.1443
   
   R2 = 
      0.2382    0.1443    0.3707    0.2083    0.2416
   
   R3 = 
      0.3237    0.8465    0.4146    0.1443    0.2382    0.1443    0.3707    0.2083    0.2416
   
   C1 = 
      0.3358
      0.7160
      0.6072
      0.5047
      0.4026
      0.6638
      0.5351
      0.9339
      0.4446
      0.2047
   
   C2 = 
      0.7371
      0.8331
      0.6227
      0.0912
      0.7232
      0.5194
      0.3439
      0.7682
      0.6225
      0.2905
   
   M = 
      0.3358    0.7371
      0.7160    0.8331
      0.6072    0.6227
      0.5047    0.0912
      0.4026    0.7232
      0.6638    0.5194
      0.5351    0.3439
      0.9339    0.7682
      0.4446    0.6225
      0.2047    0.2905
   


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
      0.1755    0.0057    0.0735    0.7238
   
   R2 = 
      0.0391    0.0126    0.0556    0.7963
   
   M = 
      0.1755    0.0057    0.0735    0.7238
      0.0391    0.0126    0.0556    0.7963
   
   C1 = 
      0.8115
      0.7444
      0.8925
      0.3682
      0.3981
      0.7721
      0.1643
      0.5513
      0.4558
      0.9544
   
   C2 = 
      0.6877
      0.1050
   
   C3 = 
      0.8115
      0.7444
      0.8925
      0.3682
      0.3981
      0.7721
      0.1643
      0.5513
      0.4558
      0.9544
      0.6877
      0.1050
   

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
   


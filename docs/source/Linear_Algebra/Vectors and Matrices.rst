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
      0.3756    0.9074    0.7314    0.3824    0.7561    0.2313    0.1315
   
   C = 
      0.2787
      0.3818
      0.8432
      0.0563
      0.7043
   
   M = 
      0.6385    0.7559    0.2481    0.4908    0.7282    0.4847    0.0445
      0.3286    0.2202    0.8874    0.5799    0.4257    0.9017    0.9630
      0.8490    0.4113    0.5833    0.0806    0.5724    0.6411    0.6064
      0.2443    0.3797    0.8712    0.8617    0.9661    0.2444    0.8434
      0.1887    0.0016    0.5504    0.7750    0.0621    0.4254    0.1197
      0.6196    0.6913    0.9918    0.1502    0.3301    0.7620    0.1528
      0.0144    0.3889    0.4869    0.9052    0.4123    0.2141    0.9455
      0.1712    0.1001    0.9114    0.4699    0.6465    0.4406    0.1585
   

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
      0.1386    0.1944    0.9177    0.3077
   
   R2 = 
      0.6207    0.8904    0.3184    0.9150    0.4657
   
   R3 = 
      0.1386    0.1944    0.9177    0.3077    0.6207    0.8904    0.3184    0.9150    0.4657
   
   C1 = 
      0.5388
      0.4425
      0.4349
      0.2985
      0.0187
      0.2592
      0.8455
      0.0594
      0.7461
      0.3137
   
   C2 = 
      0.8633
      0.2126
      0.5684
      0.5732
      0.2754
      0.4640
      0.2059
      0.1769
      0.6314
      0.7343
   
   M = 
      0.5388    0.8633
      0.4425    0.2126
      0.4349    0.5684
      0.2985    0.5732
      0.0187    0.2754
      0.2592    0.4640
      0.8455    0.2059
      0.0594    0.1769
      0.7461    0.6314
      0.3137    0.7343
   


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
      0.4445    0.5246    0.1207    0.3767
   
   R2 = 
      0.4026    0.0399    0.0499    0.4732
   
   M = 
      0.4445    0.5246    0.1207    0.3767
      0.4026    0.0399    0.0499    0.4732
   
   C1 = 
      0.3657
      0.1897
      0.9397
      0.6266
      0.9971
      0.2857
      0.8443
      0.7562
      0.0168
      0.8091
   
   C2 = 
      0.6734
      0.4197
   
   C3 = 
      0.3657
      0.1897
      0.9397
      0.6266
      0.9971
      0.2857
      0.8443
      0.7562
      0.0168
      0.8091
      0.6734
      0.4197
   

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
   


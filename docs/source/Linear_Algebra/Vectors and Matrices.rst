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
      0.9340    0.6845    0.8657    0.7488    0.7157    0.6507    0.6895
   
   C = 
      0.7589
      0.6695
      0.0159
      0.4702
      0.7555
   
   M = 
      0.2036    0.1191    0.1932    0.4060    0.9739    0.3926    0.4587
      0.5179    0.4652    0.9380    0.7560    0.3426    0.1972    0.1661
      0.2673    0.5626    0.2015    0.7245    0.0727    0.5148    0.2316
      0.2343    0.5708    0.7804    0.8688    0.1429    0.0363    0.0194
      0.4586    0.6328    0.4515    0.6194    0.4913    0.6917    0.0622
      0.9939    0.0620    0.5830    0.0844    0.0572    0.9703    0.4540
      0.9531    0.2901    0.2499    0.6849    0.1038    0.4350    0.9429
      0.0387    0.2740    0.1319    0.8207    0.3171    0.4726    0.1338
   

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
      0.7102    0.1279    0.8302    0.3218
   
   R2 = 
      0.9931    0.8376    0.7030    0.9363    0.7190
   
   R3 = 
      0.7102    0.1279    0.8302    0.3218    0.9931    0.8376    0.7030    0.9363    0.7190
   
   C1 = 
      0.2725
      0.4629
      0.6693
      0.7017
      0.6197
      0.0234
      0.0494
      0.9201
      0.1760
      0.6504
   
   C2 = 
      0.7232
      0.1392
      0.6695
      0.0444
      0.7239
      0.2788
      0.3694
      0.6792
      0.0693
      0.8285
   
   M = 
      0.2725    0.7232
      0.4629    0.1392
      0.6693    0.6695
      0.7017    0.0444
      0.6197    0.7239
      0.0234    0.2788
      0.0494    0.3694
      0.9201    0.6792
      0.1760    0.0693
      0.6504    0.8285
   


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
      0.2451    0.3281    0.9548    0.0363
   
   R2 = 
      0.5903    0.4743    0.3675    0.3182
   
   M = 
      0.2451    0.3281    0.9548    0.0363
      0.5903    0.4743    0.3675    0.3182
   
   C1 = 
      0.1298
      0.6509
      0.6129
      0.3364
      0.6811
      0.1430
      0.4555
      0.8273
      0.5037
      0.2807
   
   C2 = 
      0.6711
      0.9841
   
   C3 = 
      0.1298
      0.6509
      0.6129
      0.3364
      0.6811
      0.1430
      0.4555
      0.8273
      0.5037
      0.2807
      0.6711
      0.9841
   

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
   


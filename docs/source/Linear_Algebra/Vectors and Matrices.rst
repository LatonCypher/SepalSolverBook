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
      0.5130    0.0764    0.0122    0.7899    0.5744    0.6969    0.8612
   
   C = 
      0.9153
      0.3709
      0.6225
      0.9409
      0.1088
   
   M = 
      0.7773    0.3252    0.6026    0.8686    0.3389    0.8242    0.2626
      0.3008    0.1486    0.4952    0.7342    0.7200    0.9111    0.7990
      0.7480    0.6504    0.2243    0.4425    0.3089    0.9434    0.5832
      0.8680    0.6182    0.5293    0.7207    0.6903    0.7531    0.9927
      0.6210    0.1549    0.9548    0.4947    0.0149    0.8350    0.0362
      0.6627    0.4627    0.0096    0.6883    0.1402    0.3316    0.8355
      0.0073    0.5272    0.6161    0.0456    0.9848    0.3042    0.0777
      0.1058    0.9673    0.0316    0.6314    0.4282    0.6347    0.1628
   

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
      0.2345    0.2371    0.6362    0.1572
   
   R2 = 
      0.3682    0.2404    0.4945    0.2405    0.3485
   
   R3 = 
      0.2345    0.2371    0.6362    0.1572    0.3682    0.2404    0.4945    0.2405    0.3485
   
   C1 = 
      0.9594
      0.8728
      0.0644
      0.2162
      0.6720
      0.4113
      0.7527
      0.9632
      0.2064
      0.9927
   
   C2 = 
      0.8527
      0.7041
      0.3677
      0.5968
      0.0442
      0.6174
      0.1275
      0.9090
      0.4520
      0.7079
   
   M = 
      0.9594    0.8527
      0.8728    0.7041
      0.0644    0.3677
      0.2162    0.5968
      0.6720    0.0442
      0.4113    0.6174
      0.7527    0.1275
      0.9632    0.9090
      0.2064    0.4520
      0.9927    0.7079
   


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
      0.3285    0.7909    0.0217    0.3286
   
   R2 = 
      0.5810    0.7154    0.7830    0.8851
   
   M = 
      0.3285    0.7909    0.0217    0.3286
      0.5810    0.7154    0.7830    0.8851
   
   C1 = 
      0.7741
      0.7229
      0.7199
      0.7216
      0.0507
      0.2048
      0.8284
      0.9739
      0.5197
      0.1353
   
   C2 = 
      0.2261
      0.3059
   
   C3 = 
      0.7741
      0.7229
      0.7199
      0.7216
      0.0507
      0.2048
      0.8284
      0.9739
      0.5197
      0.1353
      0.2261
      0.3059
   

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
   


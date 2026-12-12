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
      0.9307    0.7639    0.1815    0.8240    0.8110    0.3300    0.7093
   
   C = 
      0.0245
      0.2981
      0.4232
      0.6286
      0.7461
   
   M = 
      0.8339    0.5369    0.7431    0.7597    0.8601    0.4795    0.2403
      0.7460    0.4389    0.3065    0.1198    0.7085    0.1547    0.3516
      0.3491    0.6645    0.2172    0.5874    0.6027    0.4817    0.8074
      0.2919    0.7038    0.4006    0.1692    0.7933    0.7781    0.8725
      0.6787    0.4907    0.8798    0.2728    0.6697    0.9756    0.8215
      0.3678    0.1084    0.8255    0.8239    0.9326    0.7008    0.7924
      0.7261    0.1434    0.3993    0.9355    0.4999    0.9487    0.0886
      0.7124    0.6317    0.1373    0.0707    0.0224    0.6769    0.8055
   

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
      0.0052    0.9306    0.5453    0.7920
   
   R2 = 
      0.2183    0.2784    0.9102    0.0212    0.9479
   
   R3 = 
      0.0052    0.9306    0.5453    0.7920    0.2183    0.2784    0.9102    0.0212    0.9479
   
   C1 = 
      0.0819
      0.7697
      0.0155
      0.2551
      0.5803
      0.2660
      0.4320
      0.6019
      0.6940
      0.8281
   
   C2 = 
      0.7131
      0.9211
      0.8643
      0.5197
      0.0620
      0.0818
      0.8980
      0.8503
      0.7503
      0.0932
   
   M = 
      0.0819    0.7131
      0.7697    0.9211
      0.0155    0.8643
      0.2551    0.5197
      0.5803    0.0620
      0.2660    0.0818
      0.4320    0.8980
      0.6019    0.8503
      0.6940    0.7503
      0.8281    0.0932
   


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
      0.2384    0.3166    0.2867    0.0166
   
   R2 = 
      0.3830    0.2502    0.0425    0.9424
   
   M = 
      0.2384    0.3166    0.2867    0.0166
      0.3830    0.2502    0.0425    0.9424
   
   C1 = 
      0.5949
      0.5601
      0.7985
      0.0033
      0.5536
      0.9427
      0.6741
      0.0982
      0.7101
      0.7076
   
   C2 = 
      0.4086
      0.2892
   
   C3 = 
      0.5949
      0.5601
      0.7985
      0.0033
      0.5536
      0.9427
      0.6741
      0.0982
      0.7101
      0.7076
      0.4086
      0.2892
   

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
   


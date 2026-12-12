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
      0.5058    0.3294    0.7675    0.2381    0.8114    0.0362    0.5417
   
   C = 
      0.2267
      0.7235
      0.6645
      0.3598
      0.3801
   
   M = 
      0.6252    0.8099    0.9576    0.6328    0.0347    0.5689    0.4696
      0.2375    0.9072    0.1601    0.0736    0.7000    0.2788    0.0925
      0.9716    0.8221    0.4485    0.1774    0.1157    0.2764    0.7204
      0.9504    0.7771    0.1757    0.5866    0.7413    0.9740    0.4821
      0.0908    0.3329    0.7845    0.6578    0.3473    0.9414    0.0546
      0.3106    0.5254    0.2909    0.3159    0.0391    0.4161    0.4281
      0.7619    0.9336    0.2350    0.5813    0.6024    0.3939    0.5409
      0.0262    0.3897    0.1381    0.6188    0.4175    0.6794    0.7800
   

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
      0.1418    0.4941    0.8964    0.4569
   
   R2 = 
      0.6088    0.6591    0.9804    0.7569    0.8115
   
   R3 = 
      0.1418    0.4941    0.8964    0.4569    0.6088    0.6591    0.9804    0.7569    0.8115
   
   C1 = 
      0.7174
      0.6641
      0.6964
      0.2761
      0.4499
      0.7926
      0.8538
      0.7633
      0.4145
      0.3920
   
   C2 = 
      0.4589
      0.7387
      0.5918
      0.9110
      0.2575
      0.6140
      0.6881
      0.8010
      0.0996
      0.7681
   
   M = 
      0.7174    0.4589
      0.6641    0.7387
      0.6964    0.5918
      0.2761    0.9110
      0.4499    0.2575
      0.7926    0.6140
      0.8538    0.6881
      0.7633    0.8010
      0.4145    0.0996
      0.3920    0.7681
   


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
      0.5365    0.0455    0.9783    0.8707
   
   R2 = 
      0.9775    0.3704    0.5436    0.2167
   
   M = 
      0.5365    0.0455    0.9783    0.8707
      0.9775    0.3704    0.5436    0.2167
   
   C1 = 
      0.3717
      0.1151
      0.8450
      0.0762
      0.4102
      0.5337
      0.8501
      0.2658
      0.2930
      0.3845
   
   C2 = 
      0.1528
      0.5468
   
   C3 = 
      0.3717
      0.1151
      0.8450
      0.0762
      0.4102
      0.5337
      0.8501
      0.2658
      0.2930
      0.3845
      0.1528
      0.5468
   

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
   


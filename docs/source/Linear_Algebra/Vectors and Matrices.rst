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
      0.7460    0.4262    0.8005    0.8953    0.8746    0.7951    0.0115
   
   C = 
      0.2545
      0.3258
      0.8355
      0.5663
      0.5193
   
   M = 
      0.2349    0.3608    0.7320    0.7084    0.9897    0.6163    0.8116
      0.4549    0.2584    0.8938    0.7291    0.9461    0.1350    0.2871
      0.1983    0.5747    0.7031    0.9909    0.5531    0.3184    0.6117
      0.2837    0.0993    0.8559    0.4252    0.6559    0.3598    0.2244
      0.6708    0.5715    0.7713    0.9765    0.7305    0.4874    0.7365
      0.4869    0.6159    0.4954    0.7747    0.7285    0.4436    0.8241
      0.4207    0.9830    0.0704    0.7264    0.6116    0.3166    0.5676
      0.0946    0.7574    0.9473    0.3387    0.8796    0.7715    0.3964
   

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
      0.5531    0.1346    0.5229    0.5477
   
   R2 = 
      0.3054    0.6191    0.0436    0.8992    0.1015
   
   R3 = 
      0.5531    0.1346    0.5229    0.5477    0.3054    0.6191    0.0436    0.8992    0.1015
   
   C1 = 
      0.8416
      0.8527
      0.4140
      0.6561
      0.1048
      0.5893
      0.5024
      0.6921
      0.1748
      0.2234
   
   C2 = 
      0.6009
      0.3744
      0.8743
      0.1667
      0.9076
      0.7043
      0.8637
      0.6257
      0.6337
      0.2941
   
   M = 
      0.8416    0.6009
      0.8527    0.3744
      0.4140    0.8743
      0.6561    0.1667
      0.1048    0.9076
      0.5893    0.7043
      0.5024    0.8637
      0.6921    0.6257
      0.1748    0.6337
      0.2234    0.2941
   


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
      0.2195    0.8944    0.8501    0.7448
   
   R2 = 
      0.1415    0.8147    0.5780    0.2602
   
   M = 
      0.2195    0.8944    0.8501    0.7448
      0.1415    0.8147    0.5780    0.2602
   
   C1 = 
      0.4671
      0.8523
      0.6511
      0.0067
      0.0418
      0.4456
      0.5921
      0.3824
      0.9871
      0.1903
   
   C2 = 
      0.0360
      0.3505
   
   C3 = 
      0.4671
      0.8523
      0.6511
      0.0067
      0.0418
      0.4456
      0.5921
      0.3824
      0.9871
      0.1903
      0.0360
      0.3505
   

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
   


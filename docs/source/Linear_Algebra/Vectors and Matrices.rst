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
      0.3126    0.1310    0.3517    0.6701    0.4272    0.6273    0.2491
   
   C = 
      0.8641
      0.8392
      0.6172
      0.7889
      0.4624
   
   M = 
      0.7411    0.3798    0.6784    0.8050    0.6756    0.2519    0.4663
      0.1093    0.2435    0.1719    0.7369    0.2927    0.7549    0.2232
      0.4261    0.8550    0.3338    0.5095    0.6956    0.4223    0.3729
      0.6877    0.9402    0.5008    0.3990    0.7689    0.6934    0.6602
      0.2429    0.7344    0.0909    0.8360    0.8170    0.9028    0.8374
      0.6842    0.9154    0.5763    0.3100    0.5471    0.1718    0.3557
      0.0728    0.3981    0.6131    0.3664    0.0269    0.6493    0.3860
      0.7113    0.3060    0.6339    0.6088    0.5495    0.0513    0.0605
   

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
      0.6443    0.6561    0.6690    0.1879
   
   R2 = 
      0.6182    0.3398    0.1037    0.3823    0.7952
   
   R3 = 
      0.6443    0.6561    0.6690    0.1879    0.6182    0.3398    0.1037    0.3823    0.7952
   
   C1 = 
      0.9719
      0.4339
      0.6631
      0.5003
      0.0379
      0.2563
      0.2459
      0.4687
      0.4763
      0.8889
   
   C2 = 
      0.9714
      0.4212
      0.6115
      0.9096
      0.4528
      0.7311
      0.9387
      0.0523
      0.8411
      0.9842
   
   M = 
      0.9719    0.9714
      0.4339    0.4212
      0.6631    0.6115
      0.5003    0.9096
      0.0379    0.4528
      0.2563    0.7311
      0.2459    0.9387
      0.4687    0.0523
      0.4763    0.8411
      0.8889    0.9842
   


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
      0.8763    0.5998    0.8442    0.4435
   
   R2 = 
      0.9592    0.7155    0.6382    0.6901
   
   M = 
      0.8763    0.5998    0.8442    0.4435
      0.9592    0.7155    0.6382    0.6901
   
   C1 = 
      0.5169
      0.1163
      0.9952
      0.7215
      0.0738
      0.5678
      0.6537
      0.2696
      0.4911
      0.3031
   
   C2 = 
      0.6597
      0.6732
   
   C3 = 
      0.5169
      0.1163
      0.9952
      0.7215
      0.0738
      0.5678
      0.6537
      0.2696
      0.4911
      0.3031
      0.6597
      0.6732
   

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
   


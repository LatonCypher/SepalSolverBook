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
      0.3102    0.4548    0.6977    0.1434    0.5683    0.0032    0.5993
   
   C = 
      0.4588
      0.9098
      0.3043
      0.8635
      0.3339
   
   M = 
      0.2508    0.1302    0.8784    0.9843    0.6944    0.3202    0.6696
      0.5975    0.6620    0.2111    0.1788    0.6410    0.7880    0.7866
      0.9581    0.7082    0.9739    0.7850    0.6214    0.2191    0.8269
      0.9327    0.3593    0.3683    0.3816    0.4369    0.8584    0.2440
      0.1508    0.0361    0.7933    0.2950    0.5665    0.2918    0.8020
      0.1771    0.0228    0.8160    0.5691    0.4718    0.3576    0.5766
      0.2212    0.4552    0.3725    0.5470    0.6615    0.0182    0.8302
      0.1964    0.6261    0.3367    0.0476    0.2269    0.1882    0.0313
   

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
      0.2499    0.5423    0.3920    0.0218
   
   R2 = 
      0.2226    0.8683    0.0528    0.3338    0.0539
   
   R3 = 
      0.2499    0.5423    0.3920    0.0218    0.2226    0.8683    0.0528    0.3338    0.0539
   
   C1 = 
      0.4327
      0.4233
      0.5154
      0.1375
      0.2887
      0.9415
      0.3971
      0.1982
      0.2535
      0.1877
   
   C2 = 
      0.0359
      0.2244
      0.4596
      0.6739
      0.3518
      0.5419
      0.4748
      0.9717
      0.6710
      0.9357
   
   M = 
      0.4327    0.0359
      0.4233    0.2244
      0.5154    0.4596
      0.1375    0.6739
      0.2887    0.3518
      0.9415    0.5419
      0.3971    0.4748
      0.1982    0.9717
      0.2535    0.6710
      0.1877    0.9357
   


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
      0.3485    0.0700    0.4329    0.7916
   
   R2 = 
      0.3346    0.2875    0.4419    0.7120
   
   M = 
      0.3485    0.0700    0.4329    0.7916
      0.3346    0.2875    0.4419    0.7120
   
   C1 = 
      0.1048
      0.8785
      0.0456
      0.1697
      0.2837
      0.2201
      0.4594
      0.6625
      0.0734
      0.4108
   
   C2 = 
      0.8786
      0.1053
   
   C3 = 
      0.1048
      0.8785
      0.0456
      0.1697
      0.2837
      0.2201
      0.4594
      0.6625
      0.0734
      0.4108
      0.8786
      0.1053
   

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
   


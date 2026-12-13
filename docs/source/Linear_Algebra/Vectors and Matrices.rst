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
      0.8309    0.5869    0.3406    0.5343    0.1138    0.6975    0.5636
   
   C = 
      0.7268
      0.9490
      0.5898
      0.5536
      0.7452
   
   M = 
      0.5790    0.8667    0.6564    0.4858    0.4675    0.8635    0.1281
      0.2894    0.0157    0.2787    0.0845    0.1225    0.9286    0.2979
      0.4929    0.3428    0.9185    0.0157    0.8534    0.8187    0.8808
      0.9646    0.7413    0.6149    0.6838    0.2247    0.6565    0.5786
      0.5293    0.3365    0.8144    0.0107    0.2313    0.3235    0.7289
      0.6292    0.4277    0.9823    0.2201    0.9895    0.4207    0.4233
      0.4940    0.8919    0.0093    0.9383    0.1733    0.9092    0.2906
      0.3537    0.2226    0.5505    0.4391    0.4272    0.3729    0.1328
   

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
      0.7823    0.6599    0.6193    0.6449
   
   R2 = 
      0.4392    0.0084    0.5904    0.3716    0.4258
   
   R3 = 
      0.7823    0.6599    0.6193    0.6449    0.4392    0.0084    0.5904    0.3716    0.4258
   
   C1 = 
      0.5784
      0.5837
      0.9335
      0.8026
      0.2683
      0.3309
      0.6847
      0.3521
      0.5748
      0.0568
   
   C2 = 
      0.4756
      0.3388
      0.5684
      0.6790
      0.1217
      0.0575
      0.6658
      0.6728
      0.5380
      0.3748
   
   M = 
      0.5784    0.4756
      0.5837    0.3388
      0.9335    0.5684
      0.8026    0.6790
      0.2683    0.1217
      0.3309    0.0575
      0.6847    0.6658
      0.3521    0.6728
      0.5748    0.5380
      0.0568    0.3748
   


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
      0.9659    0.8653    0.1564    0.6260
   
   R2 = 
      0.9100    0.4023    0.0792    0.0670
   
   M = 
      0.9659    0.8653    0.1564    0.6260
      0.9100    0.4023    0.0792    0.0670
   
   C1 = 
      0.2080
      0.6885
      0.8579
      0.0810
      0.7203
      0.4649
      0.6166
      0.8741
      0.7857
      0.3896
   
   C2 = 
      0.0998
      0.5011
   
   C3 = 
      0.2080
      0.6885
      0.8579
      0.0810
      0.7203
      0.4649
      0.6166
      0.8741
      0.7857
      0.3896
      0.0998
      0.5011
   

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
   

